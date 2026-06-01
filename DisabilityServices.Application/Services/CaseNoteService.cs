using AutoMapper;
using DisabilityServices.Application.DTOs;
using DisabilityServices.Application.Interfaces;
using DisabilityServices.Core.Entities;
using DisabilityServices.Core.Enums;
using DisabilityServices.Core.Exceptions;
using DisabilityServices.Core.Interfaces.Services;
using DisabilityServices.Core.Models.Common;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace DisabilityServices.Application.Services
{
    public class CaseNoteService : ICaseNoteService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<CaseNoteService> _logger;
        private readonly IAuditService _auditService;
        private readonly ICurrentUserService _currentUserService;

        public CaseNoteService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<CaseNoteService> logger,
            IAuditService auditService,
            ICurrentUserService currentUserService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
            _auditService = auditService;
            _currentUserService = currentUserService;
        }

        public async Task<PagedResult<CaseNoteDto>> SearchCaseNotesAsync(CaseNoteSearchDto searchDto)
        {
            var query = _unitOfWork.CaseNotes.AsQueryable()
                .Include(cn => cn.Case)
                .Include(cn => cn.Author)
                .Include(cn => cn.AssignedTo)
                .Include(cn => cn.ApprovedBy)
                .Include(cn => cn.RelatedPerson)
                .Include(cn => cn.CaseNoteDocuments)
                .Include(cn => cn.Comments)
                    .ThenInclude(c => c.Author)
                .AsQueryable();

            // Apply filters
            if (!string.IsNullOrWhiteSpace(searchDto.SearchTerm))
            {
                var searchTerm = searchDto.SearchTerm.ToLower();
                query = query.Where(cn =>
                    cn.Title.ToLower().Contains(searchTerm) ||
                    cn.Content.ToLower().Contains(searchTerm) ||
                    cn.Tags.ToLower().Contains(searchTerm));
            }

            if (searchDto.CaseId.HasValue)
                query = query.Where(cn => cn.CaseId == searchDto.CaseId.Value);

            if (searchDto.AuthorId.HasValue)
                query = query.Where(cn => cn.AuthorId == searchDto.AuthorId.Value);

            if (searchDto.AssignedToId.HasValue)
                query = query.Where(cn => cn.AssignedToId == searchDto.AssignedToId.Value);

            if (!string.IsNullOrWhiteSpace(searchDto.NoteType))
                query = query.Where(cn => cn.NoteType == searchDto.NoteType);

            if (!string.IsNullOrWhiteSpace(searchDto.Priority))
                query = query.Where(cn => cn.Priority == searchDto.Priority);

            if (searchDto.IsConfidential.HasValue)
                query = query.Where(cn => cn.IsConfidential == searchDto.IsConfidential.Value);

            if (searchDto.RequiresApproval.HasValue)
                query = query.Where(cn => cn.RequiresApproval == searchDto.RequiresApproval.Value);

            if (searchDto.IsApproved.HasValue)
                query = query.Where(cn => cn.IsApproved == searchDto.IsApproved.Value);

            if (searchDto.HasFollowUp == true)
                query = query.Where(cn => cn.FollowUpDate.HasValue);

            if (searchDto.IsFollowUpOverdue == true)
            {
                var today = DateTime.UtcNow.Date;
                query = query.Where(cn =>
                    cn.FollowUpDate.HasValue &&
                    cn.FollowUpDate.Value.Date < today &&
                    !cn.IsFollowUpComplete);
            }

            if (searchDto.CreatedDateFrom.HasValue)
                query = query.Where(cn => cn.CreatedAt >= searchDto.CreatedDateFrom.Value);

            if (searchDto.CreatedDateTo.HasValue)
                query = query.Where(cn => cn.CreatedAt <= searchDto.CreatedDateTo.Value);

            if (searchDto.Tags?.Any() == true)
            {
                foreach (var tag in searchDto.Tags)
                {
                    query = query.Where(cn => cn.Tags.Contains(tag));
                }
            }

            var totalCount = await query.CountAsync();

            var caseNotes = await query
                .OrderByDescending(cn => cn.CreatedAt)
                .Skip((searchDto.Page - 1) * searchDto.PageSize)
                .Take(searchDto.PageSize)
                .ToListAsync();

            var caseNoteDtos = _mapper.Map<List<CaseNoteDto>>(caseNotes);

            return new PagedResult<CaseNoteDto>
            {
                Items = caseNoteDtos,
                TotalCount = totalCount,
                Page = searchDto.Page,
                PageSize = searchDto.PageSize
            };
        }

        public async Task<CaseNoteDto?> GetCaseNoteByIdAsync(Guid id)
        {
            var caseNote = await _unitOfWork.CaseNotes.AsQueryable()
                .Include(cn => cn.Case)
                .Include(cn => cn.Author)
                .Include(cn => cn.AssignedTo)
                .Include(cn => cn.ApprovedBy)
                .Include(cn => cn.RelatedPerson)
                .Include(cn => cn.CaseNoteDocuments)
                    .ThenInclude(d => d.UploadedBy)
                .Include(cn => cn.Comments)
                    .ThenInclude(c => c.Author)
                .Include(cn => cn.Comments)
                    .ThenInclude(c => c.Replies)
                        .ThenInclude(r => r.Author)
                .FirstOrDefaultAsync(cn => cn.Id == id);

            if (caseNote == null)
                return null;

            await _auditService.LogAsync(
                AuditAction.Read.ToString(),
                "CaseNote",
                id,
                $"Case note '{caseNote.Title}' accessed",
                _currentUserService.UserId);

            return _mapper.Map<CaseNoteDto>(caseNote);
        }

        public async Task<CaseNoteDto> CreateCaseNoteAsync(CreateCaseNoteDto createDto, Guid userId)
        {
            // Validate case exists and user has access
            var caseEntity = await _unitOfWork.Cases.GetByIdAsync(createDto.CaseId);
            if (caseEntity == null)
                throw new NotFoundException($"Case with ID {createDto.CaseId} not found");

            var caseNote = _mapper.Map<CaseNote>(createDto);
            caseNote.Id = Guid.NewGuid();
            caseNote.AuthorId = userId;
            caseNote.IsApproved = !createDto.RequiresApproval; // Auto-approve if no approval required
            caseNote.CreatedAt = DateTime.UtcNow;
            caseNote.UpdatedAt = DateTime.UtcNow;
            caseNote.CreatedById = userId;
            caseNote.UpdatedById = userId;

            await _unitOfWork.CaseNotes.AddAsync(caseNote);
            await _unitOfWork.SaveChangesAsync();

            await _auditService.LogAsync(
                AuditAction.Create.ToString(),
                "CaseNote",
                caseNote.Id,
                $"Case note '{caseNote.Title}' created for case {caseEntity.CaseNumber}",
                userId);

            _logger.LogInformation(
                "Case note {CaseNoteId} created for case {CaseId} by user {UserId}",
                caseNote.Id, createDto.CaseId, userId);

            return await GetCaseNoteByIdAsync(caseNote.Id) ??
                throw new InvalidOperationException("Failed to retrieve created case note");
        }

        public async Task<CaseNoteDto> UpdateCaseNoteAsync(Guid id, UpdateCaseNoteDto updateDto, Guid userId)
        {
            var caseNote = await _unitOfWork.CaseNotes.GetByIdAsync(id);
            if (caseNote == null)
                throw new NotFoundException($"Case note with ID {id} not found");

            // Check if user can edit (author or admin)
            if (caseNote.AuthorId != userId && !await IsUserAdminAsync(userId))
                throw new UnauthorizedException("You can only edit your own case notes");

            var originalTitle = caseNote.Title;

            _mapper.Map(updateDto, caseNote);
            caseNote.UpdatedAt = DateTime.UtcNow;
            caseNote.UpdatedById = userId;

            await _unitOfWork.SaveChangesAsync();

            await _auditService.LogAsync(
                AuditAction.Update.ToString(),
                "CaseNote",
                id,
                $"Case note '{originalTitle}' updated",
                userId);

            return await GetCaseNoteByIdAsync(id) ??
                throw new InvalidOperationException("Failed to retrieve updated case note");
        }

        public async Task<bool> DeleteCaseNoteAsync(Guid id, Guid userId)
        {
            var caseNote = await _unitOfWork.CaseNotes.GetByIdAsync(id);
            if (caseNote == null)
                return false;

            // Check if user can delete (author or admin)
            if (caseNote.AuthorId != userId && !await IsUserAdminAsync(userId))
                throw new UnauthorizedException("You can only delete your own case notes");

            await _unitOfWork.CaseNotes.DeleteAsync(id);
            await _unitOfWork.SaveChangesAsync();

            await _auditService.LogAsync(
                AuditAction.Delete.ToString(),
                "CaseNote",
                id,
                $"Case note '{caseNote.Title}' deleted",
                userId);

            return true;
        }

        public async Task<List<CaseNoteDto>> GetCaseNotesByCaseAsync(Guid caseId)
        {
            var caseNotes = await _unitOfWork.CaseNotes.AsQueryable()
                .Include(cn => cn.Author)
                .Include(cn => cn.AssignedTo)
                .Include(cn => cn.ApprovedBy)
                .Include(cn => cn.CaseNoteDocuments)
                .Include(cn => cn.Comments)
                .Where(cn => cn.CaseId == caseId)
                .OrderByDescending(cn => cn.CreatedAt)
                .ToListAsync();

            return _mapper.Map<List<CaseNoteDto>>(caseNotes);
        }

        public async Task<bool> ApproveCaseNoteAsync(Guid id, Guid approverId)
        {
            var caseNote = await _unitOfWork.CaseNotes.GetByIdAsync(id);
            if (caseNote == null)
                return false;

            if (!caseNote.RequiresApproval)
                throw new BusinessException("Case note does not require approval");

            if (caseNote.IsApproved)
                throw new BusinessException("Case note is already approved");

            caseNote.IsApproved = true;
            caseNote.ApprovedById = approverId;
            caseNote.ApprovedDate = DateTime.UtcNow;
            caseNote.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.SaveChangesAsync();

            await _auditService.LogAsync(
                AuditAction.Update.ToString(),
                "CaseNote",
                id,
                $"Case note '{caseNote.Title}' approved",
                approverId);

            return true;
        }

        public async Task<bool> RejectCaseNoteAsync(Guid id, Guid approverId, string reason)
        {
            var caseNote = await _unitOfWork.CaseNotes.GetByIdAsync(id);
            if (caseNote == null)
                return false;

            if (!caseNote.RequiresApproval)
                throw new BusinessException("Case note does not require approval");

            if (caseNote.IsApproved)
                throw new BusinessException("Approved case notes cannot be rejected");

            var trimmedReason = string.IsNullOrWhiteSpace(reason)
                ? "No reason provided"
                : reason.Trim();

            // Add rejection note to content
            caseNote.Content += $"\n\n[REJECTED: {trimmedReason} - {DateTime.UtcNow:yyyy-MM-dd HH:mm}]";
            caseNote.RequiresApproval = false;
            caseNote.IsApproved = false;
            caseNote.ApprovedById = approverId;
            caseNote.ApprovedDate = DateTime.UtcNow;
            caseNote.ApprovalNotes = trimmedReason;
            caseNote.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.SaveChangesAsync();

            await _auditService.LogAsync(
                AuditAction.Update.ToString(),
                "CaseNote",
                id,
                $"Case note '{caseNote.Title}' rejected: {trimmedReason}",
                approverId);

            return true;
        }

        public async Task<List<CaseNoteDto>> GetPendingApprovalsAsync(Guid? approverId = null)
        {
            var query = _unitOfWork.CaseNotes.AsQueryable()
                .Include(cn => cn.Case)
                .Include(cn => cn.Author)
                .Where(cn => cn.RequiresApproval && !cn.IsApproved);

            var caseNotes = await query
                .OrderBy(cn => cn.CreatedAt)
                .ToListAsync();

            return _mapper.Map<List<CaseNoteDto>>(caseNotes);
        }

        public async Task<List<CaseNoteDto>> GetOverdueFollowUpsAsync(Guid? assignedToId = null)
        {
            var today = DateTime.UtcNow.Date;

            var query = _unitOfWork.CaseNotes.AsQueryable()
                .Include(cn => cn.Case)
                .Include(cn => cn.Author)
                .Include(cn => cn.AssignedTo)
                .Where(cn => cn.FollowUpDate.HasValue &&
                           cn.FollowUpDate.Value.Date < today &&
                           !cn.IsFollowUpComplete);

            if (assignedToId.HasValue)
                query = query.Where(cn => cn.AssignedToId == assignedToId.Value);

            var caseNotes = await query
                .OrderBy(cn => cn.FollowUpDate)
                .ToListAsync();

            return _mapper.Map<List<CaseNoteDto>>(caseNotes);
        }

        public async Task<bool> CompleteFollowUpAsync(Guid id, Guid userId)
        {
            var caseNote = await _unitOfWork.CaseNotes.GetByIdAsync(id);
            if (caseNote == null)
                return false;

            if (!caseNote.FollowUpDate.HasValue)
                throw new BusinessException("Case note does not have a follow-up date");

            caseNote.IsFollowUpComplete = true;
            caseNote.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.SaveChangesAsync();

            await _auditService.LogAsync(
                AuditAction.Update.ToString(),
                "CaseNote",
                id,
                $"Follow-up completed for case note '{caseNote.Title}'",
                userId);

            return true;
        }

        // Comment methods
        public async Task<CaseNoteCommentDto> AddCommentAsync(Guid caseNoteId, CreateCaseNoteCommentDto createDto, Guid userId)
        {
            var caseNote = await _unitOfWork.CaseNotes.GetByIdAsync(caseNoteId);
            if (caseNote == null)
                throw new NotFoundException($"Case note with ID {caseNoteId} not found");

            var comment = _mapper.Map<CaseNoteComment>(createDto);
            comment.Id = Guid.NewGuid();
            comment.CaseNoteId = caseNoteId;
            comment.AuthorId = userId;
            comment.CreatedAt = DateTime.UtcNow;
            comment.CreatedById = userId;

            await _unitOfWork.CaseNoteComments.AddAsync(comment);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<CaseNoteCommentDto>(comment);
        }

        public async Task<CaseNoteCommentDto> UpdateCommentAsync(Guid commentId, UpdateCaseNoteCommentDto updateDto, Guid userId)
        {
            var comment = await _unitOfWork.CaseNoteComments.GetByIdAsync(commentId);
            if (comment == null)
                throw new NotFoundException($"Comment with ID {commentId} not found");

            if (comment.AuthorId != userId)
                throw new UnauthorizedException("You can only edit your own comments");

            _mapper.Map(updateDto, comment);
            comment.IsEdited = true;
            comment.EditedDate = DateTime.UtcNow;

            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<CaseNoteCommentDto>(comment);
        }

        public async Task<bool> DeleteCommentAsync(Guid commentId, Guid userId)
        {
            var comment = await _unitOfWork.CaseNoteComments.GetByIdAsync(commentId);
            if (comment == null)
                return false;

            if (comment.AuthorId != userId && !await IsUserAdminAsync(userId))
                throw new UnauthorizedException("You can only delete your own comments");

            await _unitOfWork.CaseNoteComments.DeleteAsync(commentId);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        private async Task<bool> IsUserAdminAsync(Guid userId)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            return user?.Role == UserRole.Admin ||
                user?.Role == UserRole.SuperAdmin ||
                user?.Role == UserRole.OrganizationAdmin;
        }
    }
}
