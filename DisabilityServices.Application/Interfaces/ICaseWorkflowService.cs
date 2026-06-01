using DisabilityServices.Application.DTOs;

namespace DisabilityServices.Application.Interfaces
{
    public interface ICaseWorkflowService
    {
        Task<CaseActivityDto> AddCaseActionAsync(Guid caseId, CreateCaseActionDto request, Guid currentUserId, CancellationToken cancellationToken = default);
        Task<InternalCaseReferralDto> CreateInternalReferralAsync(Guid caseId, CreateInternalCaseReferralDto request, Guid currentUserId, CancellationToken cancellationToken = default);
        Task<InternalCaseReferralDto?> UpdateInternalReferralStatusAsync(Guid referralId, UpdateInternalReferralStatusDto request, Guid currentUserId, CancellationToken cancellationToken = default);
        Task<InternalCaseReferralDto?> CompleteInternalReferralAsync(Guid referralId, CompleteInternalCaseReferralDto request, Guid currentUserId, CancellationToken cancellationToken = default);
        Task<IEnumerable<InternalCaseReferralDto>> GetMyInternalReferralsAsync(Guid currentUserId, CancellationToken cancellationToken = default);
        Task<IEnumerable<InternalCaseReferralDto>> GetCaseInternalReferralsAsync(Guid caseId, CancellationToken cancellationToken = default);
        Task<IEnumerable<CaseParticipantDto>> GetCaseParticipantsAsync(Guid caseId, CancellationToken cancellationToken = default);
        Task<IEnumerable<UserNotificationDto>> GetNotificationsAsync(Guid currentUserId, bool unreadOnly = false, CancellationToken cancellationToken = default);
        Task<bool> MarkNotificationReadAsync(Guid notificationId, Guid currentUserId, CancellationToken cancellationToken = default);
    }
}
