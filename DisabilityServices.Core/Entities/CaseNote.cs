using DisabilityServices.Core.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DisabilityServices.Core.Entities
{
    public class CaseNote : BaseEntity
    {
        [Required]
        public Guid CaseId { get; set; }
        public virtual Case Case { get; set; } = null!;

        // Your DbContext expects "Title", but you have "Subject"
        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty; // Changed from Subject to Title

        [Required]
        public string Content { get; set; } = string.Empty;

        // Your DbContext expects "NoteType", but you have "Type"
        [MaxLength(50)]
        public string NoteType { get; set; } = "General"; // Changed from Type to NoteType

        [MaxLength(50)]
        public string Priority { get; set; } = "Medium";

        [MaxLength(50)]
        public string Status { get; set; } = "Draft";

        public DateTime? FollowUpDate { get; set; }
        public bool IsConfidential { get; set; }
        public bool RequiresApproval { get; set; }
        public DateTime? ApprovedDate { get; set; }

        public Guid? ApprovedById { get; set; }
        public virtual ApplicationUser? ApprovedBy { get; set; }

        [MaxLength(500)]
        public string? ApprovalNotes { get; set; } = string.Empty;

        public bool IsTemplate { get; set; }

        [MaxLength(100)]
        public string? TemplateCategory { get; set; } = string.Empty;
        [MaxLength(500)]
        public string Tags { get; set; } = string.Empty;
        public bool IsApproved { get; set; } = false;
        public bool IsFollowUpComplete { get; set; } = false;

        // Add missing properties that your DbContext expects
        public Guid? AuthorId { get; set; } // Missing - expected by DbContext
        public virtual ApplicationUser? Author { get; set; } // Missing - expected by DbContext

        public Guid? AssignedToId { get; set; } // Missing - expected by DbContext
        public virtual ApplicationUser? AssignedTo { get; set; } // Missing - expected by DbContext

        public Guid? RelatedPersonId { get; set; } // Missing - expected by DbContext
        public virtual Person? RelatedPerson { get; set; } // Missing - expected by DbContext

        public Guid? RelatedServiceReferralId { get; set; } // Missing - expected by DbContext
        public virtual ServiceReferral? RelatedServiceReferral { get; set; } // Missing - expected by DbContext

        public Guid? RelatedAssessmentId { get; set; } // Missing - expected by DbContext
        public virtual Assessment? RelatedAssessment { get; set; } // Missing - expected by DbContext

        // Navigation properties
        public virtual ICollection<CaseNoteComment> Comments { get; set; } = new List<CaseNoteComment>();
        public virtual ICollection<CaseNoteDocument> CaseNoteDocuments { get; set; } = new List<CaseNoteDocument>();
    }
}