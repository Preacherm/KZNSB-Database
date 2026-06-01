using DisabilityServices.Core.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DisabilityServices.Core.Entities
{
    public class Case : BaseEntity
    {
        public Guid PersonId { get; set; }
        public Guid PrimaryWorkerId { get; set; }
        public Guid OrganizationId { get; set; }

        public CaseStatus Status { get; set; } = CaseStatus.Open;
        public Priority Priority { get; set; } = Priority.Medium;

        // Your DbContext expects these properties - ADD THEM:
        [Required]
        [MaxLength(50)]
        public string CaseNumber { get; set; } = string.Empty; // Missing - expected by DbContext

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty; // Missing - expected by DbContext

        [MaxLength(2000)]
        public string? Description { get; set; } = string.Empty; // Missing - expected by DbContext

        [MaxLength(2000)]
        public string? CaseSummary { get; set; } = string.Empty;
        [MaxLength]
        public string? Goals { get; set; } = string.Empty;

        public DateTime OpenedDate { get; set; } = DateTime.Today;
        public DateTime? ClosedDate { get; set; }

        // Navigation properties
        public virtual Person Person { get; set; } = null!;
        public virtual ApplicationUser PrimaryWorker { get; set; } = null!;
        public virtual Organization Organization { get; set; } = null!;

        // Your DbContext expects these navigation properties - UPDATE NAMES:
        public virtual ICollection<ServiceReferral> ServiceReferrals { get; set; } = new List<ServiceReferral>(); // Changed from "Referrals"
        public virtual ICollection<Assessment> Assessments { get; set; } = new List<Assessment>();
        public virtual ICollection<CaseNote> CaseNotes { get; set; } = new List<CaseNote>(); // Changed from "Notes"

        // Add missing navigation properties that your DbContext expects
        public virtual ICollection<CaseActivity> CaseActivities { get; set; } = new List<CaseActivity>();
        public virtual ICollection<CaseDocument> CaseDocuments { get; set; } = new List<CaseDocument>();
        public virtual ICollection<Visit> Visits { get; set; } = new List<Visit>();
        public virtual ICollection<CaseParticipant> Participants { get; set; } = new List<CaseParticipant>();
        public virtual ICollection<InternalCaseReferral> InternalReferrals { get; set; } = new List<InternalCaseReferral>();
        public virtual ApplicationUser CreatedBy { get; set; } = null!;
        public virtual ApplicationUser? UpdatedBy { get; set; }
    }
}
