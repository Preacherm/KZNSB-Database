using DisabilityServices.Application.DTOs;
using DisabilityServices.Application.Interfaces;
using DisabilityServices.Core.Entities;
using DisabilityServices.Core.Enums;
using DisabilityServices.Core.Exceptions;
using DisabilityServices.Core.Models.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace DisabilityServices.Application.Services
{
    public class CaseActivityService : ICaseActivityService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<CaseActivityService> _logger;

        public CaseActivityService(
            IUnitOfWork unitOfWork,
            ILogger<CaseActivityService> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<PagedResult<CaseActivityDto>> SearchCaseActivitiesAsync(CaseActivitySearchDto searchDto)
        {
            var query = BuildBaseQuery();

            if (!string.IsNullOrWhiteSpace(searchDto.SearchTerm))
            {
                var term = searchDto.SearchTerm.Trim().ToLower();
                query = query.Where(activity =>
                    activity.Title.ToLower().Contains(term) ||
                    (activity.Description != null && activity.Description.ToLower().Contains(term)) ||
                    (activity.Outcome != null && activity.Outcome.ToLower().Contains(term)));
            }

            if (searchDto.CaseId.HasValue)
                query = query.Where(activity => activity.CaseId == searchDto.CaseId.Value);

            if (searchDto.ActivityType.HasValue)
                query = query.Where(activity => activity.ActivityType == searchDto.ActivityType.Value.ToString());

            if (searchDto.Status.HasValue)
                query = query.Where(activity => activity.Status == searchDto.Status.Value.ToString());

            if (searchDto.Priority.HasValue)
                query = query.Where(activity => activity.Priority == searchDto.Priority.Value.ToString());

            if (searchDto.PerformedById.HasValue)
                query = query.Where(activity => activity.PerformedById == searchDto.PerformedById.Value);

            if (searchDto.AssignedToId.HasValue)
                query = query.Where(activity => activity.AssignedToId == searchDto.AssignedToId.Value);

            if (searchDto.ActivityDateFrom.HasValue)
                query = query.Where(activity => activity.ActivityDate >= searchDto.ActivityDateFrom.Value);

            if (searchDto.ActivityDateTo.HasValue)
                query = query.Where(activity => activity.ActivityDate <= searchDto.ActivityDateTo.Value);

            if (searchDto.IsCompleted.HasValue)
            {
                query = searchDto.IsCompleted.Value
                    ? query.Where(activity => activity.CompletedDate.HasValue || activity.Status == ActivityStatus.Completed.ToString())
                    : query.Where(activity => !activity.CompletedDate.HasValue && activity.Status != ActivityStatus.Completed.ToString());
            }

            if (searchDto.IsOverdue == true)
            {
                var now = DateTime.UtcNow;
                query = query.Where(activity =>
                    activity.DueDate.HasValue &&
                    activity.DueDate.Value < now &&
                    activity.Status != ActivityStatus.Completed.ToString());
            }

            var totalCount = await query.CountAsync();
            var activities = await query
                .OrderByDescending(activity => activity.ActivityDate)
                .Skip((searchDto.Page - 1) * searchDto.PageSize)
                .Take(searchDto.PageSize)
                .ToListAsync();

            return new PagedResult<CaseActivityDto>
            {
                Items = activities.Select(MapToDto).ToList(),
                TotalCount = totalCount,
                Page = searchDto.Page,
                PageSize = searchDto.PageSize
            };
        }

        public async Task<CaseActivityDto?> GetCaseActivityByIdAsync(Guid id)
        {
            var activity = await BuildBaseQuery()
                .FirstOrDefaultAsync(activity => activity.Id == id);

            return activity == null ? null : MapToDto(activity);
        }

        public async Task<CaseActivityDto> CreateCaseActivityAsync(CreateCaseActivityDto createDto, Guid userId)
        {
            var caseEntity = await _unitOfWork.Cases.GetByIdAsync(createDto.CaseId)
                ?? throw new NotFoundException($"Case with ID {createDto.CaseId} not found");

            var activity = new CaseActivity
            {
                CaseId = createDto.CaseId,
                ActivityType = createDto.ActivityType.ToString(),
                Title = createDto.Title.Trim(),
                Description = createDto.Description?.Trim(),
                ActivityDate = createDto.ActivityDate == default ? DateTime.UtcNow : createDto.ActivityDate,
                DueDate = createDto.DueDate,
                Status = ActivityStatus.Planned.ToString(),
                Priority = createDto.Priority.ToString(),
                PerformedById = userId,
                AssignedToId = createDto.AssignedToId,
                Location = createDto.Location?.Trim(),
                EstimatedDurationMinutes = createDto.DurationMinutes ?? 60,
                RelatedPersonId = createDto.RelatedPersonId ?? caseEntity.PersonId,
                RelatedServiceReferralId = createDto.RelatedServiceReferralId,
                RelatedAssessmentId = createDto.RelatedAssessmentId,
                RelatedCaseNoteId = createDto.RelatedCaseNoteId,
                CreatedById = userId,
                UpdatedById = userId
            };

            await _unitOfWork.CaseActivities.AddAsync(activity);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Case activity {ActivityId} created for case {CaseId}", activity.Id, createDto.CaseId);

            return await GetCaseActivityByIdAsync(activity.Id)
                ?? throw new InvalidOperationException("Failed to retrieve created case activity");
        }

        public async Task<CaseActivityDto> UpdateCaseActivityAsync(Guid id, UpdateCaseActivityDto updateDto, Guid userId)
        {
            var activity = await _unitOfWork.CaseActivities.GetByIdAsync(id)
                ?? throw new NotFoundException($"Case activity with ID {id} not found");

            activity.ActivityType = updateDto.ActivityType.ToString();
            activity.Title = updateDto.Title.Trim();
            activity.Description = updateDto.Description?.Trim();
            activity.ActivityDate = updateDto.ActivityDate;
            activity.DueDate = updateDto.DueDate;
            activity.CompletedDate = updateDto.CompletedDate;
            activity.Status = updateDto.Status.ToString();
            activity.Priority = updateDto.Priority.ToString();
            activity.AssignedToId = updateDto.AssignedToId;
            activity.Outcome = updateDto.Outcome?.Trim();
            activity.Location = updateDto.Location?.Trim();
            activity.ActualDurationMinutes = updateDto.DurationMinutes;
            activity.UpdatedAt = DateTime.UtcNow;
            activity.UpdatedById = userId;

            await _unitOfWork.SaveChangesAsync();

            return await GetCaseActivityByIdAsync(id)
                ?? throw new InvalidOperationException("Failed to retrieve updated case activity");
        }

        public async Task<bool> DeleteCaseActivityAsync(Guid id, Guid userId)
        {
            var activity = await _unitOfWork.CaseActivities.GetByIdAsync(id);
            if (activity == null) return false;

            activity.IsDeleted = true;
            activity.IsActive = false;
            activity.UpdatedAt = DateTime.UtcNow;
            activity.UpdatedById = userId;

            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<List<CaseActivityDto>> GetActivitiesByCaseAsync(Guid caseId)
        {
            var activities = await BuildBaseQuery()
                .Where(activity => activity.CaseId == caseId)
                .OrderByDescending(activity => activity.ActivityDate)
                .ToListAsync();

            return activities.Select(MapToDto).ToList();
        }

        public async Task<List<CaseActivityDto>> GetUpcomingActivitiesAsync(Guid? assignedToId = null)
        {
            var now = DateTime.UtcNow;
            var query = BuildBaseQuery()
                .Where(activity =>
                    activity.ActivityDate >= now &&
                    activity.Status != ActivityStatus.Completed.ToString() &&
                    activity.Status != ActivityStatus.Cancelled.ToString());

            if (assignedToId.HasValue)
                query = query.Where(activity => activity.AssignedToId == assignedToId.Value);

            var activities = await query
                .OrderBy(activity => activity.ActivityDate)
                .Take(50)
                .ToListAsync();

            return activities.Select(MapToDto).ToList();
        }

        public async Task<List<CaseActivityDto>> GetOverdueActivitiesAsync(Guid? assignedToId = null)
        {
            var now = DateTime.UtcNow;
            var query = BuildBaseQuery()
                .Where(activity =>
                    activity.DueDate.HasValue &&
                    activity.DueDate.Value < now &&
                    activity.Status != ActivityStatus.Completed.ToString() &&
                    activity.Status != ActivityStatus.Cancelled.ToString());

            if (assignedToId.HasValue)
                query = query.Where(activity => activity.AssignedToId == assignedToId.Value);

            var activities = await query
                .OrderBy(activity => activity.DueDate)
                .Take(50)
                .ToListAsync();

            return activities.Select(MapToDto).ToList();
        }

        public async Task<bool> CompleteActivityAsync(Guid id, string outcome, Guid userId)
        {
            var activity = await _unitOfWork.CaseActivities.GetByIdAsync(id);
            if (activity == null) return false;

            activity.Status = ActivityStatus.Completed.ToString();
            activity.CompletedDate = DateTime.UtcNow;
            activity.Outcome = outcome?.Trim();
            activity.UpdatedAt = DateTime.UtcNow;
            activity.UpdatedById = userId;

            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<CaseDocumentationSummaryDto> GetDocumentationSummaryAsync(Guid caseId)
        {
            var activities = await BuildBaseQuery()
                .Where(activity => activity.CaseId == caseId)
                .OrderByDescending(activity => activity.ActivityDate)
                .ToListAsync();

            var recentNotes = await _unitOfWork.CaseNotes.AsQueryable()
                .Include(note => note.Author)
                .Where(note => note.CaseId == caseId && !note.IsDeleted)
                .OrderByDescending(note => note.CreatedAt)
                .Take(5)
                .Select(note => new CaseNoteDto
                {
                    Id = note.Id,
                    CaseId = note.CaseId,
                    Title = note.Title,
                    AuthorId = note.AuthorId ?? Guid.Empty,
                    Author = note.Author == null ? null : new UserSummaryDto
                    {
                        Id = note.Author.Id,
                        FirstName = note.Author.FirstName,
                        LastName = note.Author.LastName,
                        Email = note.Author.Email ?? string.Empty,
                        Role = note.Author.Role.ToString()
                    },
                    CreatedAt = note.CreatedAt,
                    IsApproved = note.IsApproved
                })
                .ToListAsync();

            return new CaseDocumentationSummaryDto
            {
                TotalNotes = await _unitOfWork.CaseNotes.AsQueryable().CountAsync(note => note.CaseId == caseId && !note.IsDeleted),
                TotalDocuments = await _unitOfWork.CaseDocuments.AsQueryable().CountAsync(document => document.CaseId == caseId && !document.IsDeleted),
                TotalActivities = activities.Count,
                PendingApprovals = await _unitOfWork.CaseNotes.AsQueryable().CountAsync(note => note.CaseId == caseId && note.RequiresApproval && !note.IsApproved && !note.IsDeleted),
                OverdueActivities = activities.Count(activity => activity.DueDate.HasValue && activity.DueDate.Value < DateTime.UtcNow && activity.Status != ActivityStatus.Completed.ToString()),
                ActivitiesByType = activities
                    .GroupBy(activity => ParseEnum(activity.ActivityType, ActivityType.Administrative))
                    .ToDictionary(group => group.Key, group => group.Count()),
                UpcomingActivities = activities
                    .Where(activity => activity.ActivityDate >= DateTime.UtcNow && activity.Status != ActivityStatus.Completed.ToString())
                    .Take(5)
                    .Select(MapToDto)
                    .ToList(),
                RecentNotes = recentNotes
            };
        }

        private IQueryable<CaseActivity> BuildBaseQuery()
        {
            return _unitOfWork.CaseActivities.AsQueryable()
                .Include(activity => activity.Case)
                .Include(activity => activity.PerformedBy)
                .Include(activity => activity.AssignedTo)
                .Include(activity => activity.RelatedPerson)
                .Where(activity => !activity.IsDeleted);
        }

        private static CaseActivityDto MapToDto(CaseActivity activity)
        {
            return new CaseActivityDto
            {
                Id = activity.Id,
                CaseId = activity.CaseId,
                CaseNumber = activity.Case?.CaseNumber ?? string.Empty,
                ActivityType = ParseEnum(activity.ActivityType, ActivityType.Administrative),
                Title = activity.Title,
                Description = activity.Description ?? string.Empty,
                PerformedByName = activity.PerformedBy != null
                    ? $"{activity.PerformedBy.FirstName} {activity.PerformedBy.LastName}".Trim()
                    : string.Empty,
                ActivityDate = activity.ActivityDate,
                DueDate = activity.DueDate,
                CompletedDate = activity.CompletedDate,
                Status = ParseEnum(activity.Status, ActivityStatus.Planned),
                Priority = ParseEnum(activity.Priority, ActivityPriority.Normal),
                AssignedToName = activity.AssignedTo != null
                    ? $"{activity.AssignedTo.FirstName} {activity.AssignedTo.LastName}".Trim()
                    : string.Empty,
                Outcome = activity.Outcome ?? string.Empty,
                Location = activity.Location ?? string.Empty,
                DurationMinutes = activity.ActualDurationMinutes ?? activity.EstimatedDurationMinutes,
                RelatedPersonName = activity.RelatedPerson != null
                    ? $"{activity.RelatedPerson.FirstName} {activity.RelatedPerson.LastName}".Trim()
                    : string.Empty,
                Tags = activity.Notes ?? string.Empty,
                CreatedAt = activity.CreatedAt
            };
        }

        private static TEnum ParseEnum<TEnum>(string? value, TEnum fallback)
            where TEnum : struct, Enum
        {
            if (string.IsNullOrWhiteSpace(value))
                return fallback;

            if (Enum.TryParse<TEnum>(value, true, out var parsed))
                return parsed;

            return int.TryParse(value, out var numeric) && Enum.IsDefined(typeof(TEnum), numeric)
                ? (TEnum)Enum.ToObject(typeof(TEnum), numeric)
                : fallback;
        }
    }
}
