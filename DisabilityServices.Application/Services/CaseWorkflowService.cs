using DisabilityServices.Application.DTOs;
using DisabilityServices.Application.Interfaces;
using DisabilityServices.Core.Entities;
using DisabilityServices.Core.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace DisabilityServices.Application.Services
{
    public class CaseWorkflowService : ICaseWorkflowService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<CaseWorkflowService> _logger;

        public CaseWorkflowService(
            IUnitOfWork unitOfWork,
            UserManager<ApplicationUser> userManager,
            ILogger<CaseWorkflowService> logger)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
            _logger = logger;
        }

        public async Task<CaseActivityDto> AddCaseActionAsync(
            Guid caseId,
            CreateCaseActionDto request,
            Guid currentUserId,
            CancellationToken cancellationToken = default)
        {
            var caseEntity = await GetCaseOrThrowAsync(caseId, cancellationToken);

            var activity = new CaseActivity
            {
                CaseId = caseId,
                ActivityType = request.ActivityType.ToString(),
                Title = request.Title.Trim(),
                Description = request.Description.Trim(),
                Outcome = request.Outcome?.Trim(),
                ActivityDate = request.ActivityDate ?? DateTime.UtcNow,
                CompletedDate = DateTime.UtcNow,
                Status = ActivityStatus.Completed.ToString(),
                Priority = ActivityPriority.Normal.ToString(),
                PerformedById = currentUserId,
                RelatedPersonId = caseEntity.PersonId,
                CreatedById = currentUserId,
                UpdatedById = currentUserId
            };

            await _unitOfWork.CaseActivities.AddAsync(activity, cancellationToken);
            await EnsureParticipantAsync(caseId, currentUserId, CaseParticipantRole.Collaborator, "Added case action", cancellationToken);

            var participantUserIds = await _unitOfWork.CaseParticipants.AsQueryable()
                .Where(p => p.CaseId == caseId && p.UserId != currentUserId && !p.LeftAt.HasValue)
                .Select(p => p.UserId)
                .Distinct()
                .ToListAsync(cancellationToken);

            foreach (var participantUserId in participantUserIds)
            {
                await _unitOfWork.UserNotifications.AddAsync(new UserNotification
                {
                    UserId = participantUserId,
                    Type = NotificationType.CaseActionAdded,
                    Title = $"Case updated: {request.Title.Trim()}",
                    Message = $"A new action was recorded on case {caseEntity.CaseNumber}.",
                    CaseId = caseId,
                    CreatedById = currentUserId,
                    UpdatedById = currentUserId
                }, cancellationToken);
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Case action {ActivityId} added to case {CaseId} by {UserId}", activity.Id, caseId, currentUserId);

            return await MapActivityAsync(activity.Id, cancellationToken);
        }

        public async Task<InternalCaseReferralDto> CreateInternalReferralAsync(
            Guid caseId,
            CreateInternalCaseReferralDto request,
            Guid currentUserId,
            CancellationToken cancellationToken = default)
        {
            var caseEntity = await GetCaseOrThrowAsync(caseId, cancellationToken);
            var targetUser = await _userManager.FindByIdAsync(request.ToUserId.ToString())
                ?? throw new ArgumentException("Target user not found", nameof(request.ToUserId));

            await ReopenCaseIfClosedAsync(
                caseEntity,
                currentUserId,
                "Case reopened from internal referral",
                "Closed client journey reopened because a new internal referral was created.",
                ActivityType.Referral,
                cancellationToken);

            var referral = new InternalCaseReferral
            {
                CaseId = caseId,
                PersonId = caseEntity.PersonId,
                FromUserId = currentUserId,
                ToUserId = request.ToUserId,
                ServiceArea = request.ServiceArea.Trim(),
                Instructions = request.Instructions.Trim(),
                DueDate = request.DueDate,
                ParentReferralId = request.ParentReferralId,
                Status = InternalReferralStatus.Pending,
                CreatedById = currentUserId,
                UpdatedById = currentUserId
            };

            await _unitOfWork.InternalCaseReferrals.AddAsync(referral, cancellationToken);
            await EnsureParticipantAsync(caseId, currentUserId, CaseParticipantRole.Collaborator, "Created internal referral", cancellationToken);
            await EnsureParticipantAsync(caseId, request.ToUserId, CaseParticipantRole.ReferredWorker, request.ServiceArea, cancellationToken);
            await AddCaseActivityAsync(
                caseEntity,
                $"Internal referral created: {request.ServiceArea}",
                request.Instructions,
                ActivityType.Referral,
                currentUserId,
                null,
                cancellationToken);

            await _unitOfWork.UserNotifications.AddAsync(new UserNotification
            {
                UserId = request.ToUserId,
                Type = NotificationType.InternalReferralAssigned,
                Title = $"New referral: {request.ServiceArea}",
                Message = $"You have been asked to assist with case {caseEntity.CaseNumber}.",
                CaseId = caseId,
                InternalReferralId = referral.Id,
                CreatedById = currentUserId,
                UpdatedById = currentUserId
            }, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation(
                "Internal referral {ReferralId} created for case {CaseId} from {FromUserId} to {ToUserId}",
                referral.Id, caseId, currentUserId, request.ToUserId);

            return await MapReferralAsync(referral.Id, cancellationToken);
        }

        public async Task<InternalCaseReferralDto?> UpdateInternalReferralStatusAsync(
            Guid referralId,
            UpdateInternalReferralStatusDto request,
            Guid currentUserId,
            CancellationToken cancellationToken = default)
        {
            var referral = await _unitOfWork.InternalCaseReferrals.AsQueryable()
                .FirstOrDefaultAsync(r => r.Id == referralId, cancellationToken);

            if (referral == null)
                return null;

            EnsureCanWorkReferral(referral, currentUserId);

            referral.Status = request.Status;
            referral.UpdatedById = currentUserId;
            if (request.Status == InternalReferralStatus.Completed)
                referral.CompletedAt = DateTime.UtcNow;

            await _unitOfWork.InternalCaseReferrals.UpdateAsync(referral, cancellationToken);
            var caseEntity = await GetCaseOrThrowAsync(referral.CaseId, cancellationToken);
            await AddCaseActivityAsync(
                caseEntity,
                $"Internal referral updated: {referral.ServiceArea}",
                $"Referral status changed to {request.Status}.",
                request.Status == InternalReferralStatus.Completed ? ActivityType.ServiceDelivery : ActivityType.Referral,
                currentUserId,
                null,
                cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return await MapReferralAsync(referralId, cancellationToken);
        }

        public async Task<InternalCaseReferralDto?> CompleteInternalReferralAsync(
            Guid referralId,
            CompleteInternalCaseReferralDto request,
            Guid currentUserId,
            CancellationToken cancellationToken = default)
        {
            var referral = await _unitOfWork.InternalCaseReferrals.AsQueryable()
                .Include(r => r.Case)
                .FirstOrDefaultAsync(r => r.Id == referralId, cancellationToken);

            if (referral == null)
                return null;

            EnsureCanWorkReferral(referral, currentUserId);

            referral.Status = InternalReferralStatus.Completed;
            referral.CompletedAt = DateTime.UtcNow;
            referral.CompletionNotes = request.CompletionNotes.Trim();
            referral.UpdatedById = currentUserId;

            await AddCaseActivityAsync(
                referral.Case,
                $"{referral.ServiceArea} completed",
                referral.CompletionNotes,
                ActivityType.ServiceDelivery,
                currentUserId,
                referral.PersonId,
                cancellationToken);

            await _unitOfWork.UserNotifications.AddAsync(new UserNotification
            {
                UserId = referral.FromUserId,
                Type = NotificationType.InternalReferralCompleted,
                Title = $"Referral completed: {referral.ServiceArea}",
                Message = $"The internal referral for case {referral.Case.CaseNumber} has been completed.",
                CaseId = referral.CaseId,
                InternalReferralId = referral.Id,
                CreatedById = currentUserId,
                UpdatedById = currentUserId
            }, cancellationToken);

            await _unitOfWork.InternalCaseReferrals.UpdateAsync(referral, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return await MapReferralAsync(referralId, cancellationToken);
        }

        public async Task<IEnumerable<InternalCaseReferralDto>> GetMyInternalReferralsAsync(
            Guid currentUserId,
            CancellationToken cancellationToken = default)
        {
            var ids = await _unitOfWork.InternalCaseReferrals.AsQueryable()
                .Where(r => r.ToUserId == currentUserId || r.FromUserId == currentUserId)
                .OrderByDescending(r => r.CreatedAt)
                .Select(r => r.Id)
                .ToListAsync(cancellationToken);

            var result = new List<InternalCaseReferralDto>();
            foreach (var id in ids)
                result.Add(await MapReferralAsync(id, cancellationToken));

            return result;
        }

        public async Task<IEnumerable<InternalCaseReferralDto>> GetCaseInternalReferralsAsync(
            Guid caseId,
            CancellationToken cancellationToken = default)
        {
            var ids = await _unitOfWork.InternalCaseReferrals.AsQueryable()
                .Where(r => r.CaseId == caseId)
                .OrderByDescending(r => r.CreatedAt)
                .Select(r => r.Id)
                .ToListAsync(cancellationToken);

            var result = new List<InternalCaseReferralDto>();
            foreach (var id in ids)
                result.Add(await MapReferralAsync(id, cancellationToken));

            return result;
        }

        public async Task<IEnumerable<CaseParticipantDto>> GetCaseParticipantsAsync(
            Guid caseId,
            CancellationToken cancellationToken = default)
        {
            return await _unitOfWork.CaseParticipants.AsQueryable()
                .Where(p => p.CaseId == caseId)
                .Include(p => p.User)
                .OrderBy(p => p.JoinedAt)
                .Select(p => new CaseParticipantDto
                {
                    Id = p.Id,
                    CaseId = p.CaseId,
                    UserId = p.UserId,
                    UserName = p.User.FirstName + " " + p.User.LastName,
                    UserEmail = p.User.Email ?? string.Empty,
                    Role = p.Role,
                    Notes = p.Notes,
                    JoinedAt = p.JoinedAt,
                    LeftAt = p.LeftAt
                })
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<UserNotificationDto>> GetNotificationsAsync(
            Guid currentUserId,
            bool unreadOnly = false,
            CancellationToken cancellationToken = default)
        {
            var query = _unitOfWork.UserNotifications.AsQueryable()
                .Where(n => n.UserId == currentUserId);

            if (unreadOnly)
                query = query.Where(n => !n.IsRead);

            return await query
                .OrderByDescending(n => n.CreatedAt)
                .Take(100)
                .Select(n => new UserNotificationDto
                {
                    Id = n.Id,
                    Type = n.Type,
                    Title = n.Title,
                    Message = n.Message,
                    CaseId = n.CaseId,
                    InternalReferralId = n.InternalReferralId,
                    IsRead = n.IsRead,
                    CreatedAt = n.CreatedAt,
                    ReadAt = n.ReadAt
                })
                .ToListAsync(cancellationToken);
        }

        public async Task<bool> MarkNotificationReadAsync(
            Guid notificationId,
            Guid currentUserId,
            CancellationToken cancellationToken = default)
        {
            var notification = await _unitOfWork.UserNotifications.AsQueryable()
                .FirstOrDefaultAsync(n => n.Id == notificationId && n.UserId == currentUserId, cancellationToken);

            if (notification == null)
                return false;

            notification.IsRead = true;
            notification.ReadAt = DateTime.UtcNow;
            notification.UpdatedById = currentUserId;

            await _unitOfWork.UserNotifications.UpdateAsync(notification, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return true;
        }

        private async Task<Case> GetCaseOrThrowAsync(Guid caseId, CancellationToken cancellationToken)
        {
            return await _unitOfWork.Cases.AsQueryable()
                .Include(c => c.Person)
                .FirstOrDefaultAsync(c => c.Id == caseId, cancellationToken)
                ?? throw new ArgumentException("Case not found", nameof(caseId));
        }

        private async Task EnsureParticipantAsync(
            Guid caseId,
            Guid userId,
            CaseParticipantRole role,
            string? notes,
            CancellationToken cancellationToken)
        {
            var participant = await _unitOfWork.CaseParticipants.AsQueryable()
                .FirstOrDefaultAsync(p => p.CaseId == caseId && p.UserId == userId, cancellationToken);

            if (participant != null)
            {
                if (participant.LeftAt.HasValue)
                    participant.LeftAt = null;

                if ((int)role < (int)participant.Role)
                    participant.Role = role;

                await _unitOfWork.CaseParticipants.UpdateAsync(participant, cancellationToken);
                return;
            }

            await _unitOfWork.CaseParticipants.AddAsync(new CaseParticipant
            {
                CaseId = caseId,
                UserId = userId,
                Role = role,
                Notes = notes,
                CreatedById = userId,
                UpdatedById = userId
            }, cancellationToken);
        }

        private async Task ReopenCaseIfClosedAsync(
            Case caseEntity,
            Guid currentUserId,
            string title,
            string description,
            ActivityType activityType,
            CancellationToken cancellationToken)
        {
            if (caseEntity.Status != CaseStatus.Closed)
                return;

            caseEntity.Status = CaseStatus.Open;
            caseEntity.ClosedDate = null;
            caseEntity.UpdatedById = currentUserId;
            caseEntity.UpdatedAt = DateTime.UtcNow;

            await AddCaseActivityAsync(
                caseEntity,
                title,
                description,
                activityType,
                currentUserId,
                null,
                cancellationToken);
        }

        private async Task AddCaseActivityAsync(
            Case caseEntity,
            string title,
            string description,
            ActivityType activityType,
            Guid performedById,
            Guid? relatedPersonId,
            CancellationToken cancellationToken)
        {
            await _unitOfWork.CaseActivities.AddAsync(new CaseActivity
            {
                CaseId = caseEntity.Id,
                ActivityType = activityType.ToString(),
                Title = title,
                Description = description,
                Outcome = activityType == ActivityType.ServiceDelivery ? description : string.Empty,
                ActivityDate = DateTime.UtcNow,
                CompletedDate = DateTime.UtcNow,
                Status = ActivityStatus.Completed.ToString(),
                Priority = ActivityPriority.Normal.ToString(),
                PerformedById = performedById,
                RelatedPersonId = relatedPersonId ?? caseEntity.PersonId,
                CreatedById = performedById,
                UpdatedById = performedById
            }, cancellationToken);
        }

        private static void EnsureCanWorkReferral(InternalCaseReferral referral, Guid currentUserId)
        {
            if (referral.ToUserId != currentUserId && referral.FromUserId != currentUserId)
                throw new UnauthorizedAccessException("You can only update referrals that you sent or received.");
        }

        private async Task<CaseActivityDto> MapActivityAsync(Guid activityId, CancellationToken cancellationToken)
        {
            var activity = await _unitOfWork.CaseActivities.AsQueryable()
                .Include(a => a.Case)
                .Include(a => a.PerformedBy)
                .Include(a => a.AssignedTo)
                .Include(a => a.RelatedPerson)
                .FirstAsync(a => a.Id == activityId, cancellationToken);

            return new CaseActivityDto
            {
                Id = activity.Id,
                CaseId = activity.CaseId,
                CaseNumber = activity.Case.CaseNumber,
                ActivityType = Enum.TryParse<ActivityType>(activity.ActivityType, out var type) ? type : ActivityType.Administrative,
                Title = activity.Title,
                Description = activity.Description ?? string.Empty,
                PerformedByName = activity.PerformedBy.FirstName + " " + activity.PerformedBy.LastName,
                ActivityDate = activity.ActivityDate,
                DueDate = activity.DueDate,
                CompletedDate = activity.CompletedDate,
                Status = Enum.TryParse<ActivityStatus>(activity.Status, out var status) ? status : ActivityStatus.Planned,
                Priority = Enum.TryParse<ActivityPriority>(activity.Priority, out var priority) ? priority : ActivityPriority.Normal,
                AssignedToName = activity.AssignedTo == null ? string.Empty : activity.AssignedTo.FirstName + " " + activity.AssignedTo.LastName,
                Outcome = activity.Outcome ?? string.Empty,
                Location = activity.Location ?? string.Empty,
                DurationMinutes = activity.ActualDurationMinutes ?? activity.EstimatedDurationMinutes,
                RelatedPersonName = activity.RelatedPerson == null ? string.Empty : activity.RelatedPerson.FirstName + " " + activity.RelatedPerson.LastName,
                CreatedAt = activity.CreatedAt
            };
        }

        private async Task<InternalCaseReferralDto> MapReferralAsync(Guid referralId, CancellationToken cancellationToken)
        {
            var referral = await _unitOfWork.InternalCaseReferrals.AsQueryable()
                .Include(r => r.Case)
                .Include(r => r.Person)
                .Include(r => r.FromUser)
                .Include(r => r.ToUser)
                .FirstAsync(r => r.Id == referralId, cancellationToken);

            return new InternalCaseReferralDto
            {
                Id = referral.Id,
                CaseId = referral.CaseId,
                CaseNumber = referral.Case.CaseNumber,
                PersonId = referral.PersonId,
                PersonFullName = referral.Person.FirstName + " " + referral.Person.LastName,
                FromUserId = referral.FromUserId,
                FromUserName = referral.FromUser.FirstName + " " + referral.FromUser.LastName,
                ToUserId = referral.ToUserId,
                ToUserName = referral.ToUser.FirstName + " " + referral.ToUser.LastName,
                ServiceArea = referral.ServiceArea,
                Instructions = referral.Instructions,
                Status = referral.Status,
                ReferredAt = referral.ReferredAt,
                DueDate = referral.DueDate,
                CompletedAt = referral.CompletedAt,
                CompletionNotes = referral.CompletionNotes,
                ParentReferralId = referral.ParentReferralId
            };
        }
    }
}
