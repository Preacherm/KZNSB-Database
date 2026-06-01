using DisabilityServices.Core.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DisabilityServices.Core.Entities
{
    public class ServiceReferral : BaseEntity
    {
        [Required]
        public Guid PersonId { get; set; }
        public virtual Person Person { get; set; } = null!;

        [Required]
        public Guid ServiceId { get; set; }
        public virtual Service Service { get; set; } = null!;

        [Required]
        public Guid CaseId { get; set; }
        public virtual Case Case { get; set; } = null!;

        [Required]
        public Guid ReferredById { get; set; }
        public virtual ApplicationUser ReferredBy { get; set; } = null!;

        [Required]
        public DateTime ReferralDate { get; set; }

        [MaxLength(50)]
        public string Status { get; set; } = "Pending";

        [MaxLength(50)]
        public string Priority { get; set; } = "Medium";

        [MaxLength(1000)]
        public string? ReferralReason { get; set; }

        [MaxLength(1000)]
        public string? Notes { get; set; }

        public DateTime? ExpectedServiceDate { get; set; }

        public DateTime? ActualServiceDate { get; set; }

        public DateTime? CompletedDate { get; set; }

        [MaxLength(1000)]
        public string? Outcome { get; set; }

        [MaxLength(500)]
        public string? RejectionReason { get; set; }

        public bool RequiresFollowUp { get; set; }

        public DateTime? FollowUpDate { get; set; }

        [MaxLength(1000)]
        public string? FollowUpNotes { get; set; }

        public bool ConsentProvided { get; set; }

        public DateTime? ConsentDate { get; set; }

        [MaxLength(100)]
        public string? ReferralNumber { get; set; }
        [Required]
        public string Urgency { get; set; } = "Normal";

        public Guid? ReferringUserId { get; set; }
        public virtual ApplicationUser? ReferringUser { get; set; }

        public Guid? ReferringOrganizationId { get; set; }
        public virtual Organization? ReferringOrganization { get; set; }

        public Guid? ReceivingOrganizationId { get; set; }
        public virtual Organization? ReceivingOrganization { get; set; }
    }
}
