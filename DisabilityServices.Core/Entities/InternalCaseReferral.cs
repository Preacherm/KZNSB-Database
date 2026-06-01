using DisabilityServices.Core.Enums;
using System.ComponentModel.DataAnnotations;

namespace DisabilityServices.Core.Entities
{
    public class InternalCaseReferral : BaseEntity
    {
        public Guid CaseId { get; set; }
        public virtual Case Case { get; set; } = null!;

        public Guid PersonId { get; set; }
        public virtual Person Person { get; set; } = null!;

        public Guid FromUserId { get; set; }
        public virtual ApplicationUser FromUser { get; set; } = null!;

        public Guid ToUserId { get; set; }
        public virtual ApplicationUser ToUser { get; set; } = null!;

        [Required]
        [MaxLength(150)]
        public string ServiceArea { get; set; } = string.Empty;

        [Required]
        [MaxLength(1000)]
        public string Instructions { get; set; } = string.Empty;

        public InternalReferralStatus Status { get; set; } = InternalReferralStatus.Pending;
        public DateTime ReferredAt { get; set; } = DateTime.UtcNow;
        public DateTime? DueDate { get; set; }
        public DateTime? CompletedAt { get; set; }

        [MaxLength(1000)]
        public string? CompletionNotes { get; set; }

        public Guid? ParentReferralId { get; set; }
        public virtual InternalCaseReferral? ParentReferral { get; set; }
        public virtual ICollection<InternalCaseReferral> FollowOnReferrals { get; set; } = new List<InternalCaseReferral>();
    }
}
