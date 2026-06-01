using DisabilityServices.Core.Enums;
using System;
using System.ComponentModel.DataAnnotations;

namespace DisabilityServices.Core.Entities
{
    public class Visit : BaseEntity
    {
        [Required]
        public Guid PersonId { get; set; }
        public virtual Person Person { get; set; } = null!;

        [Required]
        public Guid CaseId { get; set; }
        public virtual Case Case { get; set; } = null!;

        public Guid? ServiceId { get; set; }
        public virtual Service? Service { get; set; }

        public Guid? ServiceTypeId { get; set; }
        public virtual ServiceType? ServiceType { get; set; }

        public Guid? ServiceReferralId { get; set; }
        public virtual ServiceReferral? ServiceReferral { get; set; }

        [Required]
        public DateTime VisitDate { get; set; } = DateTime.UtcNow;

        public VisitStatus Status { get; set; } = VisitStatus.InProgress;

        [MaxLength(500)]
        public string? Location { get; set; }

        [MaxLength(2000)]
        public string? AssessmentNotes { get; set; }

        [MaxLength(2000)]
        public string? Results { get; set; }

        public NextAction NextAction { get; set; } = NextAction.None;

        [MaxLength(1000)]
        public string? ReferralNotes { get; set; }

        public DateTime? FollowUpDate { get; set; }

        public DateTime? CompletedDate { get; set; }
    }
}
