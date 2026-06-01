using DisabilityServices.Core.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DisabilityServices.Core.Entities
{
    public class Assessment : BaseEntity
    {
        [Required]
        public Guid PersonId { get; set; }
        public virtual Person Person { get; set; } = null!;

        public Guid? CaseId { get; set; }
        public virtual Case? Case { get; set; }

        [Required]
        public Guid ConductedById { get; set; }
        // ❌ FIXED: Changed from "User" to "ApplicationUser"
        public virtual ApplicationUser ConductedBy { get; set; } = null!;

        [Required]
        [MaxLength(100)]
        public string AssessmentType { get; set; } = string.Empty; // enum as string

        [Required]
        public DateTime AssessmentDate { get; set; }

        public string? Findings { get; set; } = string.Empty;
        public string? Recommendations { get; set; } = string.Empty;

        [MaxLength(4000)]
        public string? ScoreJson { get; set; } = string.Empty; // JSON serialized Dictionary<string, object>

        // Extended properties for enhanced assessment management
        [Required]
        [MaxLength(50)]
        public string AssessmentNumber { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Status { get; set; } = string.Empty; // enum as string

        [Required]
        public DateTime ScheduledDate { get; set; }

        public DateTime? CompletedDate { get; set; }

        [Required]
        [MaxLength(500)]
        public string Purpose { get; set; } = string.Empty;

        [MaxLength(500)]
        public string Location { get; set; } = string.Empty;

        public int EstimatedDurationMinutes { get; set; } = 120;

        [MaxLength(1000)]
        public string Instructions { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string Notes { get; set; } = string.Empty;

        [MaxLength(2000)]
        public string Summary { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? DisabilityLevel { get; set; } = string.Empty; // enum as string

        [MaxLength(500)]
        public string SupportNeeds { get; set; } = string.Empty;

        public bool RequiresFollowUp { get; set; }
        public DateTime? NextAssessmentDate { get; set; }
        public bool ConsentProvided { get; set; }
        public DateTime? ConsentDate { get; set; }

        public Guid? ConsentProvidedById { get; set; }
        public virtual ApplicationUser? ConsentProvidedBy { get; set; }

        // Add alias properties for compatibility with error-causing code
        public Guid AssessorId => ConductedById;
        public virtual ApplicationUser Assessor => ConductedBy;

        // Navigation properties
        public virtual ICollection<AssessmentDocument> AssessmentDocuments { get; set; } = new List<AssessmentDocument>();
        public virtual ICollection<AssessmentScore> AssessmentScores { get; set; } = new List<AssessmentScore>();
    }
}