using DisabilityServices.Core.Enums;
using System.ComponentModel.DataAnnotations;

namespace DisabilityServices.Core.Entities
{
    public class UserNotification : BaseEntity
    {
        public Guid UserId { get; set; }
        public virtual ApplicationUser User { get; set; } = null!;

        public NotificationType Type { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [MaxLength(1000)]
        public string Message { get; set; } = string.Empty;

        public Guid? CaseId { get; set; }
        public virtual Case? Case { get; set; }

        public Guid? InternalReferralId { get; set; }
        public virtual InternalCaseReferral? InternalReferral { get; set; }

        public bool IsRead { get; set; }
        public DateTime? ReadAt { get; set; }
    }
}
