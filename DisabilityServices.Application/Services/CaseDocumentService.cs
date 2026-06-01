using AutoMapper;
using DisabilityServices.Application.DTOs;
using DisabilityServices.Application.Interfaces;
using DisabilityServices.Core.Entities;
using DisabilityServices.Core.Exceptions;
using DisabilityServices.Core.Interfaces;
using DisabilityServices.Core.Interfaces.Services;
using DisabilityServices.Core.Models;
using DisabilityServices.Core.Models.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace DisabilityServices.Application.Services
{
    public class CaseDocumentService : ICaseDocumentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<CaseDocumentService> _logger;
        private readonly IAuditService _auditService;
        private readonly ICurrentUserService _currentUserService;
        private readonly IFileStorageService _fileStorageService;

        public CaseDocumentService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<CaseDocumentService> logger,
            IAuditService auditService,
            ICurrentUserService currentUserService,
            IFileStorageService fileStorageService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
            _auditService = auditService;
            _currentUserService = currentUserService;
            _fileStorageService = fileStorageService;
        }

        public async Task<PagedResult<CaseDocumentDto>> SearchCaseDocumentsAsync(CaseDocumentSearchDto searchDto)
        {
            var query = _unitOfWork.CaseDocuments.AsQueryable()
                .Include(cd => cd.Case)
                .Include(cd => cd.UploadedBy)
                .Include(cd => cd.ApprovedBy)
                .Include(cd => cd.RelatedPerson)
                .AsQueryable();

            // Apply filters
            if (!string.IsNullOrWhiteSpace(searchDto.SearchTerm))
            {
                var searchTerm = searchDto.SearchTerm.ToLower();
                query = query.Where(cd =>
                    cd.DocumentName.ToLower().Contains(searchTerm) ||
                    cd.Description.ToLower().Contains(searchTerm) ||
                    cd.Tags.ToLower().Contains(searchTerm));
            }

            if (searchDto.CaseId.HasValue)
                query = query.Where(cd => cd.CaseId == searchDto.CaseId.Value);

            if (!string.IsNullOrWhiteSpace(searchDto.DocumentType.ToString()))
                query = query.Where(cd => cd.DocumentType == searchDto.DocumentType);

            if (!string.IsNullOrWhiteSpace(searchDto.Category.ToString()))
                query = query.Where(cd => cd.Category == searchDto.Category);

            if (searchDto.IsConfidential.HasValue)
                query = query.Where(cd => cd.IsConfidential == searchDto.IsConfidential.Value);

            if (searchDto.RequiresApproval.HasValue)
                query = query.Where(cd => cd.RequiresApproval == searchDto.RequiresApproval.Value);

            if (searchDto.IsApproved.HasValue)
                query = query.Where(cd => cd.IsApproved == searchDto.IsApproved.Value);

            if (searchDto.IsExpired == true)
            {
                var today = DateTime.UtcNow.Date;
                query = query.Where(cd => cd.ExpiryDate.HasValue && cd.ExpiryDate.Value.Date < today);
            }

            if (searchDto.UploadedDateFrom.HasValue)
                query = query.Where(cd => cd.CreatedAt >= searchDto.UploadedDateFrom.Value);

            if (searchDto.UploadedDateTo.HasValue)
                query = query.Where(cd => cd.CreatedAt <= searchDto.UploadedDateTo.Value);

            if (searchDto.Tags?.Any() == true)
            {
                foreach (var tag in searchDto.Tags)
                {
                    query = query.Where(cd => cd.Tags.Contains(tag));
                }
            }

            var totalCount = await query.CountAsync();

            var documents = await query
                .OrderByDescending(cd => cd.CreatedAt)
                .Skip((searchDto.Page - 1) * searchDto.PageSize)
                .Take(searchDto.PageSize)
                .ToListAsync();

            var documentDtos = _mapper.Map<List<CaseDocumentDto>>(documents);

            return new PagedResult<CaseDocumentDto>
            {
                Items = documentDtos,
                TotalCount = totalCount,
                Page = searchDto.Page,
                PageSize = searchDto.PageSize
            };
        }

        public async Task<CaseDocumentDto?> GetCaseDocumentByIdAsync(Guid id)
        {
            var document = await _unitOfWork.CaseDocuments.AsQueryable()
                .Include(cd => cd.Case)
                .Include(cd => cd.UploadedBy)
                .Include(cd => cd.ApprovedBy)
                .Include(cd => cd.RelatedPerson)
                .Include(cd => cd.RelatedAssessment)
                .Include(cd => cd.RelatedServiceReferral)
                .FirstOrDefaultAsync(cd => cd.Id == id);

            if (document == null)
                return null;

            await _auditService.LogAsync(
                Core.Enums.AuditAction.Read.ToString(),
                "CaseDocument",
                id,
                $"Case document '{document.DocumentName}' accessed",
                _currentUserService.UserId);

            return _mapper.Map<CaseDocumentDto>(document);
        }

        public async Task<CaseDocumentDto> CreateCaseDocumentAsync(CreateCaseDocumentDto createDto, Guid userId)
        {
            // Validate case exists
            var caseEntity = await _unitOfWork.Cases.GetByIdAsync(createDto.CaseId);
            if (caseEntity == null)
                throw new NotFoundException($"Case with ID {createDto.CaseId} not found");

            var document = _mapper.Map<CaseDocument>(createDto);
            document.Id = Guid.NewGuid();
            document.UploadedById = userId;
            document.IsApproved = !createDto.RequiresApproval; // Auto-approve if no approval required
            document.CreatedAt = DateTime.UtcNow;
            document.UpdatedAt = DateTime.UtcNow;
            document.CreatedById = userId;
            document.UpdatedById = userId;

            await _unitOfWork.CaseDocuments.AddAsync(document);
            await _unitOfWork.SaveChangesAsync();

            await _auditService.LogAsync(
                action: "Create",  // Convert enum to string
                tableName: "CaseDocument",
                recordId: document.Id,
                userId: userId,
                personId: caseEntity.PersonId, // Use PersonId from the case
                oldValues: null, // No old values for creation
                newValues: new
                {
                    DocumentName = document.DocumentName,
                    CaseId = document.CaseId,
                    CaseNumber = caseEntity.CaseNumber,
                    DocumentType = document.DocumentType.ToString(),
                    IsConfidential = document.IsConfidential,
                    RequiresApproval = document.RequiresApproval
                },
                ipAddress: null,
                userAgent: null);

            return await GetCaseDocumentByIdAsync(document.Id) ??
                throw new InvalidOperationException("Failed to retrieve created document");
        }

        public async Task<CaseDocumentDto> UpdateCaseDocumentAsync(Guid id, UpdateCaseDocumentDto updateDto, Guid userId)
        {
            var document = await _unitOfWork.CaseDocuments.GetByIdAsync(id);
            if (document == null)
                throw new NotFoundException($"Case document with ID {id} not found");

            // Capture old values before mapping for audit
            var oldValues = new
            {
                document.DocumentName,
                document.Description,
                document.Tags,
                document.Category,
                document.IsConfidential,
                document.RequiresApproval,
                document.ExpiryDate
            };

            _mapper.Map(updateDto, document);
            document.UpdatedAt = DateTime.UtcNow;
            document.UpdatedById = userId;

            await _unitOfWork.SaveChangesAsync();

            await _auditService.LogAsync(
                action: "Update",  // Convert enum to string
                tableName: "CaseDocument",
                recordId: id,
                userId: userId,
                personId: document.RelatedPersonId,
                oldValues: oldValues, // Capture what changed
                newValues: $"Case document '{document.DocumentName}' updated",
                ipAddress: null,
                userAgent: null);

            return await GetCaseDocumentByIdAsync(id) ??
                throw new InvalidOperationException("Failed to retrieve updated document");
        }

        public async Task<bool> DeleteCaseDocumentAsync(Guid id, Guid userId)
        {
            var document = await _unitOfWork.CaseDocuments.GetByIdAsync(id);
            if (document == null)
                return false;

            var documentName = document.DocumentName;
            var filePath = document.FilePath;
            var relatedPersonId = document.RelatedPersonId; // Capture before deletion

            // Capture the full document state for audit (before deletion)
            var oldValues = new
            {
                document.DocumentName,
                document.FilePath,
                document.DocumentType,
                document.Category,
                document.CaseId,
                document.IsConfidential,
                document.CreatedAt
            };

            // Delete from database
            await _unitOfWork.CaseDocuments.DeleteAsync(id);
            await _unitOfWork.SaveChangesAsync();

            // Delete physical file
            if (!string.IsNullOrEmpty(filePath))
            {
                await _fileStorageService.DeleteFileAsync(filePath);
            }

            await _auditService.LogAsync(
                action: "Delete",  // Convert enum to string
                tableName: "CaseDocument",
                recordId: id,
                userId: userId,
                personId: relatedPersonId, // Use captured value since document is deleted
                oldValues: oldValues, // Capture document state before deletion
                newValues: $"Case document '{documentName}' deleted",
                ipAddress: null,
                userAgent: null);

            return true;
        }

        public async Task<List<CaseDocumentDto>> GetDocumentsByCaseAsync(Guid caseId)
        {
            var documents = await _unitOfWork.CaseDocuments.AsQueryable()
                .Include(cd => cd.UploadedBy)
                .Include(cd => cd.ApprovedBy)
                .Include(cd => cd.RelatedPerson)
                .Where(cd => cd.CaseId == caseId)
                .OrderByDescending(cd => cd.CreatedAt)
                .ToListAsync();

            return _mapper.Map<List<CaseDocumentDto>>(documents);
        }

        public async Task<bool> ApproveCaseDocumentAsync(Guid id, Guid approverId)
        {
            var document = await _unitOfWork.CaseDocuments.GetByIdAsync(id);
            if (document == null)
                return false;

            if (!document.RequiresApproval)
                throw new BusinessException("Document does not require approval");

            if (document.IsApproved)
                throw new BusinessException("Document is already approved");

            // Capture old values for audit
            var oldValues = new
            {
                IsApproved = document.IsApproved,
                ApprovedById = document.ApprovedById,
                ApprovedDate = document.ApprovedDate
            };

            document.IsApproved = true;
            document.ApprovedById = approverId;
            document.ApprovedDate = DateTime.UtcNow;
            document.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.SaveChangesAsync();

            await _auditService.LogAsync(
                action: "Update",  // Convert enum to string
                tableName: "CaseDocument",
                recordId: id,
                userId: approverId,
                personId: document.RelatedPersonId,
                oldValues: oldValues, // Capture what changed
                newValues: $"Case document '{document.DocumentName}' approved",
                ipAddress: null,
                userAgent: null);

            return true;
        }

        public async Task<bool> RejectCaseDocumentAsync(Guid id, Guid approverId, string reason)
        {
            var document = await _unitOfWork.CaseDocuments.GetByIdAsync(id);
            if (document == null)
                return false;

            var oldDescription = document.Description; // Capture old value for audit

            // Add rejection note to description
            document.Description += $"\n\n[REJECTED: {reason} - {DateTime.UtcNow:yyyy-MM-dd HH:mm}]";
            document.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.SaveChangesAsync();

            await _auditService.LogAsync(
                action: "Update",  // Convert enum to string
                tableName: "CaseDocument",
                recordId: id,
                userId: approverId,
                personId: document.RelatedPersonId,
                oldValues: new { Description = oldDescription }, // Capture what changed
                newValues: $"Case document '{document.DocumentName}' rejected: {reason}",
                ipAddress: null,
                userAgent: null);

            return true;
        }

        public async Task<List<CaseDocumentDto>> GetPendingApprovalsAsync()
        {
            var documents = await _unitOfWork.CaseDocuments.AsQueryable()
                .Include(cd => cd.Case)
                .Include(cd => cd.UploadedBy)
                .Where(cd => cd.RequiresApproval && !cd.IsApproved)
                .OrderBy(cd => cd.CreatedAt)
                .ToListAsync();

            return _mapper.Map<List<CaseDocumentDto>>(documents);
        }

        public async Task<List<CaseDocumentDto>> GetExpiringDocumentsAsync(int daysAhead = 30)
        {
            var expiryDate = DateTime.UtcNow.AddDays(daysAhead);

            var documents = await _unitOfWork.CaseDocuments.AsQueryable()
                .Include(cd => cd.Case)
                .Include(cd => cd.UploadedBy)
                .Where(cd => cd.ExpiryDate.HasValue && cd.ExpiryDate.Value <= expiryDate)
                .OrderBy(cd => cd.ExpiryDate)
                .ToListAsync();

            return _mapper.Map<List<CaseDocumentDto>>(documents);
        }

        public async Task<Stream> DownloadDocumentAsync(Guid id)
        {
            var document = await _unitOfWork.CaseDocuments.GetByIdAsync(id);
            if (document == null)
                throw new NotFoundException($"Document with ID {id} not found");

            var stream = await _fileStorageService.DownloadFileAsync(document.FilePath);
            if (stream == null)
                throw new NotFoundException("Document file not found");

            await _auditService.LogAsync(
                action: "Read", // Convert enum to string
                tableName: "CaseDocument",
                recordId: id,
                userId: _currentUserService.UserId,
                personId: document.RelatedPersonId,
                oldValues: null,
                newValues: $"Case document '{document.DocumentName}' downloaded",
                ipAddress: null,
                userAgent: null);

            return stream;
        }

        public async Task<bool> UploadDocumentFileAsync(Guid id, Stream fileStream, string fileName, string contentType)
        {
            var document = await _unitOfWork.CaseDocuments.GetByIdAsync(id);
            if (document == null)
                return false;

            var filePath = await _fileStorageService.UploadFileAsync(fileStream, fileName, contentType, "case-documents");

            document.FilePath = filePath;
            document.FileSizeBytes = fileStream.Length;
            document.ContentType = contentType;
            document.FileType = Path.GetExtension(fileName);
            document.IsUploaded = true;
            document.UploadedDate = DateTime.UtcNow;
            document.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.SaveChangesAsync();

            await _auditService.LogAsync(
                action: "Update",  // Convert enum to string
                tableName: "CaseDocument",
                recordId: id,
                userId: _currentUserService.UserId,
                personId: document.RelatedPersonId,
                oldValues: null,
                newValues: $"File uploaded for case document '{document.DocumentName}'",
                ipAddress: null,
                userAgent: null);

            return true;
        }
    }
}
