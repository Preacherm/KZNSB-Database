using AutoMapper;
using DisabilityServices.Application.DTOs;
using DisabilityServices.Application.Interfaces;
using DisabilityServices.Core.Entities;
using DisabilityServices.Core.Enums;
using DisabilityServices.Core.Exceptions;
using DisabilityServices.Core.Interfaces;
using DisabilityServices.Core.Interfaces.Services;
using DisabilityServices.Core.Models;
using DisabilityServices.Core.Models.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace DisabilityServices.Application.Services
{
    public class FileManagementService : IFileManagementService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFileStorageService _fileStorageService;
        private readonly IMapper _mapper;
        private readonly ILogger<FileManagementService> _logger;
        private readonly IAuditService _auditService;
        private readonly ICurrentUserService _currentUserService;

        public FileManagementService(
            IUnitOfWork unitOfWork,
            IFileStorageService fileStorageService,
            IMapper mapper,
            ILogger<FileManagementService> logger,
            IAuditService auditService,
            ICurrentUserService currentUserService)
        {
            _unitOfWork = unitOfWork;
            _fileStorageService = fileStorageService;
            _mapper = mapper;
            _logger = logger;
            _auditService = auditService;
            _currentUserService = currentUserService;
        }

        public async Task<FileInfoDto> UploadFileAsync(Stream fileStream, FileUploadDto uploadDto, Guid userId)
        {
            // Validate file
            var validation = await ValidateFileAsync(fileStream, uploadDto.FileName, uploadDto.ContentType);
            if (!validation.IsValid)
                throw new InvalidOperationException($"File validation failed: {string.Join(", ", validation.Errors)}");

            try
            {
                // Upload to storage
                var folder = uploadDto.Folder ?? "general";
                var filePath = await _fileStorageService.UploadFileAsync(fileStream, uploadDto.FileName, uploadDto.ContentType, folder);

                // Create database record based on association
                if (uploadDto.CaseNoteId.HasValue)
                {
                    var document = new CaseNoteDocument
                    {
                        Id = Guid.NewGuid(),
                        CaseNoteId = uploadDto.CaseNoteId.Value,
                        DocumentName = uploadDto.FileName,
                        FileType = Path.GetExtension(uploadDto.FileName), // Fixed: Use FileType instead of DocumentType
                        Description = uploadDto.Description ?? string.Empty,
                        FilePath = filePath,
                        FileSize = uploadDto.FileSize, // Fixed: Use FileSize instead of FileSizeBytes
                        ContentType = uploadDto.ContentType,
                        IsUploaded = true, // Fixed: Set IsUploaded
                        UploadedDate = DateTime.UtcNow, // Fixed: Set UploadedDate
                        UploadedById = userId,
                        CreatedAt = DateTime.UtcNow,
                        CreatedById = userId,
                        UpdatedAt = DateTime.UtcNow,
                        UpdatedById = userId
                    };

                    await _unitOfWork.CaseNoteDocuments.AddAsync(document);
                    await _unitOfWork.SaveChangesAsync();

                    await _auditService.LogAsync("Create", "CaseNoteDocument", document.Id, // Fixed: Use string instead of enum
                        $"Document '{uploadDto.FileName}' uploaded for case note", userId);

                    return new FileInfoDto
                    {
                        Id = document.Id,
                        FileName = document.DocumentName,
                        FilePath = document.FilePath,
                        ContentType = document.ContentType,
                        FileSize = document.FileSize, // Fixed: Use FileSize
                        Description = document.Description,
                        IsConfidential = false, // Default value since CaseNoteDocument doesn't have this property
                        UploadedByName = "Current User", // Would need to load user
                        UploadedDate = document.CreatedAt,
                        DownloadUrl = await _fileStorageService.GetFileUrlAsync(filePath),
                        CanDelete = true,
                        CanDownload = true
                    };
                }
                else if (uploadDto.CaseId.HasValue)
                {
                    var document = new CaseDocument
                    {
                        Id = Guid.NewGuid(),
                        CaseId = uploadDto.CaseId.Value,
                        DocumentName = uploadDto.FileName,
                        DocumentType = GetDocumentTypeFromExtension(Path.GetExtension(uploadDto.FileName)),
                        Category = DocumentCategory.Administrative,
                        Description = uploadDto.Description ?? string.Empty,
                        FilePath = filePath,
                        FileSizeBytes = uploadDto.FileSize,
                        ContentType = uploadDto.ContentType,
                        IsConfidential = uploadDto.IsConfidential,
                        RequiresApproval = validation.RequiresApproval,
                        IsApproved = !validation.RequiresApproval,
                        UploadedById = userId,
                        Tags = uploadDto.Tags ?? string.Empty,
                        Version = "1.0",
                        CreatedAt = DateTime.UtcNow,
                        CreatedById = userId,
                        UpdatedAt = DateTime.UtcNow,
                        UpdatedById = userId
                    };

                    await _unitOfWork.CaseDocuments.AddAsync(document);
                    await _unitOfWork.SaveChangesAsync();

                    await _auditService.LogAsync("Create", "CaseDocument", document.Id, // Fixed: Use string instead of enum
                        $"Document '{uploadDto.FileName}' uploaded for case", userId);

                    return new FileInfoDto
                    {
                        Id = document.Id,
                        FileName = document.DocumentName,
                        FilePath = document.FilePath,
                        ContentType = document.ContentType,
                        FileSize = document.FileSizeBytes,
                        Description = document.Description,
                        IsConfidential = document.IsConfidential,
                        Tags = document.Tags,
                        UploadedByName = "Current User",
                        UploadedDate = document.CreatedAt,
                        DownloadUrl = await _fileStorageService.GetFileUrlAsync(filePath),
                        CanDelete = true,
                        CanDownload = true
                    };
                }
                else if (uploadDto.AssessmentId.HasValue)
                {
                    var document = new AssessmentDocument
                    {
                        Id = Guid.NewGuid(),
                        AssessmentId = uploadDto.AssessmentId.Value,
                        DocumentName = uploadDto.FileName,
                        DocumentType = Path.GetExtension(uploadDto.FileName),
                        Description = uploadDto.Description ?? string.Empty,
                        FilePath = filePath,
                        FileSizeBytes = uploadDto.FileSize,
                        ContentType = uploadDto.ContentType,
                        IsRequired = false,
                        IsUploaded = true,
                        UploadedDate = DateTime.UtcNow,
                        CreatedAt = DateTime.UtcNow,
                        CreatedById = userId,
                        UpdatedAt = DateTime.UtcNow,
                        UpdatedById = userId
                    };

                    await _unitOfWork.AssessmentDocuments.AddAsync(document);
                    await _unitOfWork.SaveChangesAsync();

                    await _auditService.LogAsync("Create", "AssessmentDocument", document.Id, // Fixed: Use string instead of enum
                        $"Document '{uploadDto.FileName}' uploaded for assessment", userId);

                    return new FileInfoDto
                    {
                        Id = document.Id,
                        FileName = document.DocumentName,
                        FilePath = document.FilePath,
                        ContentType = document.ContentType,
                        FileSize = document.FileSizeBytes,
                        Description = document.Description,
                        IsConfidential = false,
                        UploadedByName = "Current User",
                        UploadedDate = document.UploadedDate ?? DateTime.UtcNow,
                        DownloadUrl = await _fileStorageService.GetFileUrlAsync(filePath),
                        CanDelete = true,
                        CanDownload = true
                    };
                }

                throw new InvalidOperationException("File must be associated with a case, case note, or assessment");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading file: {FileName}", uploadDto.FileName);
                throw;
            }
        }

        public async Task<FileDownloadDto?> DownloadFileAsync(Guid fileId)
        {
            // Try to find the file in different document tables
            var caseDocument = await _unitOfWork.CaseDocuments.GetByIdAsync(fileId);
            if (caseDocument != null)
            {
                var stream = await _fileStorageService.DownloadFileAsync(caseDocument.FilePath);
                if (stream != null)
                {
                    await _auditService.LogAsync("Read", "CaseDocument", fileId, // Fixed: Use string instead of enum
                        $"Document '{caseDocument.DocumentName}' downloaded", _currentUserService.UserId);

                    return new FileDownloadDto
                    {
                        FileName = caseDocument.DocumentName,
                        ContentType = caseDocument.ContentType,
                        FileSize = caseDocument.FileSizeBytes,
                        FileStream = stream
                    };
                }
            }

            var caseNoteDocument = await _unitOfWork.CaseNoteDocuments.GetByIdAsync(fileId);
            if (caseNoteDocument != null)
            {
                var stream = await _fileStorageService.DownloadFileAsync(caseNoteDocument.FilePath);
                if (stream != null)
                {
                    await _auditService.LogAsync("Read", "CaseNoteDocument", fileId, // Fixed: Use string instead of enum
                        $"Document '{caseNoteDocument.DocumentName}' downloaded", _currentUserService.UserId);

                    return new FileDownloadDto
                    {
                        FileName = caseNoteDocument.DocumentName,
                        ContentType = caseNoteDocument.ContentType,
                        FileSize = caseNoteDocument.FileSize, // Fixed: Use FileSize instead of FileSizeBytes
                        FileStream = stream
                    };
                }
            }

            var assessmentDocument = await _unitOfWork.AssessmentDocuments.GetByIdAsync(fileId);
            if (assessmentDocument != null)
            {
                var stream = await _fileStorageService.DownloadFileAsync(assessmentDocument.FilePath);
                if (stream != null)
                {
                    await _auditService.LogAsync("Read", "AssessmentDocument", fileId, // Fixed: Use string instead of enum
                        $"Document '{assessmentDocument.DocumentName}' downloaded", _currentUserService.UserId);

                    return new FileDownloadDto
                    {
                        FileName = assessmentDocument.DocumentName,
                        ContentType = assessmentDocument.ContentType,
                        FileSize = assessmentDocument.FileSizeBytes,
                        FileStream = stream
                    };
                }
            }

            return null;
        }

        public async Task<FileValidationResultDto> ValidateFileAsync(Stream fileStream, string fileName, string contentType)
        {
            var result = new FileValidationResultDto
            {
                FileSize = fileStream.Length,
                DetectedContentType = contentType
            };

            var allowedExtensions = new[] { ".pdf", ".doc", ".docx", ".jpg", ".jpeg", ".png", ".gif", ".xlsx", ".xls", ".txt" };
            var maxFileSize = 10485760; // 10MB

            // Validate file type
            if (!_fileStorageService.IsValidFileType(fileName, allowedExtensions))
            {
                result.Errors.Add($"File type not allowed: {Path.GetExtension(fileName)}");
            }

            // Validate file size
            if (!_fileStorageService.IsValidFileSize(fileStream.Length, maxFileSize))
            {
                result.Errors.Add($"File size exceeds maximum allowed size: {maxFileSize / 1024 / 1024}MB");
            }

            // Check for suspicious content (basic check)
            var extension = Path.GetExtension(fileName).ToLowerInvariant();
            if (extension == ".exe" || extension == ".bat" || extension == ".cmd" || extension == ".scr")
            {
                result.Errors.Add("Executable files are not allowed");
            }

            // Determine if approval is required
            var sensitiveExtensions = new[] { ".pdf", ".doc", ".docx" };
            result.RequiresApproval = sensitiveExtensions.Contains(extension) && fileStream.Length > 1048576; // 1MB

            result.IsValid = !result.Errors.Any();

            return result;
        }

        private DocumentType GetDocumentTypeFromExtension(string extension)
        {
            return extension.ToLowerInvariant() switch
            {
                ".pdf" => DocumentType.Form,
                ".doc" or ".docx" => DocumentType.Letter,
                ".jpg" or ".jpeg" or ".png" or ".gif" => DocumentType.Photo,
                ".xlsx" or ".xls" => DocumentType.Form,
                _ => DocumentType.Other
            };
        }

        // Implement other interface methods...
        public Task<bool> DeleteFileAsync(Guid fileId, Guid userId)
        {
            throw new NotImplementedException();
        }

        public Task<PagedResult<FileInfoDto>> SearchFilesAsync(FileSearchDto searchDto)
        {
            throw new NotImplementedException();
        }

        public Task<FileInfoDto?> GetFileInfoAsync(Guid fileId)
        {
            throw new NotImplementedException();
        }

        public Task<List<FileInfoDto>> GetFilesByCaseAsync(Guid caseId)
        {
            throw new NotImplementedException();
        }

        public Task<List<FileInfoDto>> GetFilesByPersonAsync(Guid personId)
        {
            throw new NotImplementedException();
        }

        public Task<bool> BulkFileOperationAsync(BulkFileOperationDto operationDto, Guid userId)
        {
            throw new NotImplementedException();
        }

        public Task<FileStorageStatsDto> GetStorageStatsAsync()
        {
            throw new NotImplementedException();
        }

        public Task<bool> ArchiveFilesAsync(DateTime beforeDate, Guid userId)
        {
            throw new NotImplementedException();
        }

        public Task<List<FileInfoDto>> GetOrphanedFilesAsync()
        {
            throw new NotImplementedException();
        }

        public Task<bool> CleanupOrphanedFilesAsync(Guid userId)
        {
            throw new NotImplementedException();
        }
    }
}