using DisabilityServices.Core.Enums;
using System.ComponentModel.DataAnnotations;

namespace DisabilityServices.Application.DTOs
{
    public class CaseParticipantDto
    {
        public Guid Id { get; set; }
        public Guid CaseId { get; set; }
        public Guid UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string UserEmail { get; set; } = string.Empty;
        public CaseParticipantRole Role { get; set; }
        public string? Notes { get; set; }
        public DateTime JoinedAt { get; set; }
        public DateTime? LeftAt { get; set; }
    }

    public class InternalCaseReferralDto
    {
        public Guid Id { get; set; }
        public Guid CaseId { get; set; }
        public string CaseNumber { get; set; } = string.Empty;
        public Guid PersonId { get; set; }
        public string PersonFullName { get; set; } = string.Empty;
        public Guid FromUserId { get; set; }
        public string FromUserName { get; set; } = string.Empty;
        public Guid ToUserId { get; set; }
        public string ToUserName { get; set; } = string.Empty;
        public string ServiceArea { get; set; } = string.Empty;
        public string Instructions { get; set; } = string.Empty;
        public InternalReferralStatus Status { get; set; }
        public DateTime ReferredAt { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime? CompletedAt { get; set; }
        public string? CompletionNotes { get; set; }
        public Guid? ParentReferralId { get; set; }
    }

    public class UserNotificationDto
    {
        public Guid Id { get; set; }
        public NotificationType Type { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public Guid? CaseId { get; set; }
        public Guid? InternalReferralId { get; set; }
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ReadAt { get; set; }
    }

    public class CreateCaseActionDto
    {
        [Required]
        public ActivityType ActivityType { get; set; } = ActivityType.ServiceDelivery;

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [MaxLength(1000)]
        public string Description { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Outcome { get; set; }

        public DateTime? ActivityDate { get; set; }
    }

    public class CreateInternalCaseReferralDto
    {
        [Required]
        public Guid ToUserId { get; set; }

        [Required]
        [MaxLength(150)]
        public string ServiceArea { get; set; } = string.Empty;

        [Required]
        [MaxLength(1000)]
        public string Instructions { get; set; } = string.Empty;

        public DateTime? DueDate { get; set; }
        public Guid? ParentReferralId { get; set; }
    }

    public class CompleteInternalCaseReferralDto
    {
        [Required]
        [MaxLength(1000)]
        public string CompletionNotes { get; set; } = string.Empty;

        public bool AddCaseAction { get; set; } = true;
    }

    public class UpdateInternalReferralStatusDto
    {
        [Required]
        public InternalReferralStatus Status { get; set; }
    }
}
