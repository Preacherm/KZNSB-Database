using DisabilityServices.Core.Enums;
using System;
using System.ComponentModel.DataAnnotations;

namespace DisabilityServices.Core.Entities
{
    public class CaseActivity : BaseEntity
    {
        [Required]
        public Guid CaseId { get; set; }
        public virtual Case Case { get; set; } = null!;

        [Required]
        [MaxLength(100)]
        public string ActivityType { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Description { get; set; } = string.Empty;

        [Required]
        public DateTime ActivityDate { get; set; }

        public DateTime? DueDate { get; set; }
        public DateTime? CompletedDate { get; set; }

        [MaxLength(50)]
        public string Status { get; set; } = "Scheduled";

        [MaxLength(1000)]
        public string? Notes { get; set; } = string.Empty;

        [MaxLength(200)]
        public string? Location { get; set; } = string.Empty;

        public int EstimatedDurationMinutes { get; set; } = 60;
        public int? ActualDurationMinutes { get; set; }
        public bool IsUrgent { get; set; }

        [MaxLength(500)]
        public string? Outcome { get; set; } = string.Empty;

        // Assignment and performance tracking
        [Required]
        public Guid PerformedById { get; set; }
        public virtual ApplicationUser PerformedBy { get; set; } = null!;

        public Guid? AssignedToId { get; set; }
        public virtual ApplicationUser? AssignedTo { get; set; }

        // Cross-references to related entities
        public Guid? RelatedPersonId { get; set; }
        public virtual Person? RelatedPerson { get; set; }

        public Guid? RelatedServiceReferralId { get; set; }
        public virtual ServiceReferral? RelatedServiceReferral { get; set; }

        public Guid? RelatedAssessmentId { get; set; }
        public virtual Assessment? RelatedAssessment { get; set; }

        public Guid? RelatedCaseNoteId { get; set; }
        public virtual CaseNote? RelatedCaseNote { get; set; }

        // Additional fields for enhanced activity management
        [MaxLength(50)]
        public string Priority { get; set; } = "Medium";

        public bool RequiresApproval { get; set; } = false;
        public DateTime? ApprovedDate { get; set; }
        public Guid? ApprovedById { get; set; }
        public virtual ApplicationUser? ApprovedBy { get; set; }

        // Alias properties for backward compatibility
        public string Subject => Title;
        public DateTime ScheduledDate => ActivityDate;
    }
}