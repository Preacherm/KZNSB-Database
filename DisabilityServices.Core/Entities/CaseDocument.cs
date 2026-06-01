using DisabilityServices.Core.Enums;
using System;
using System.ComponentModel.DataAnnotations;

namespace DisabilityServices.Core.Entities
{
    public class CaseDocument : BaseEntity
    {
        [Required]
        public Guid CaseId { get; set; }
        public virtual Case Case { get; set; } = null!;

        [Required]
        public Guid UploadedById { get; set; }
        public virtual ApplicationUser UploadedBy { get; set; } = null!;

        [Required]
        [MaxLength(200)]
        public string DocumentName { get; set; } = string.Empty;

        [Required]
        [MaxLength(500)]
        public string FilePath { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string FileType { get; set; } = string.Empty;

        public long FileSizeBytes { get; set; } // Changed from FileSize to match DTO

        // Use enum types to match DTO
        public DocumentType DocumentType { get; set; }
        public DocumentCategory Category { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }

        public DateTime? ExpiryDate { get; set; }

        [MaxLength(50)]
        public string Status { get; set; } = "Active";

        [Required]
        [MaxLength(100)]
        public string ContentType { get; set; } = string.Empty;

        public bool IsRequired { get; set; }
        public bool IsUploaded { get; set; }
        public DateTime? UploadedDate { get; set; }

        [MaxLength(32)]
        public string? FileHash { get; set; }

        [MaxLength(100)]
        public string Version { get; set; } = "1.0";

        // ADD: Properties that DTO expects
        public bool IsConfidential { get; set; }

        [MaxLength(500)]
        public string Tags { get; set; } = string.Empty;

        // Approval properties
        public Guid? ApprovedById { get; set; }
        public virtual ApplicationUser? ApprovedBy { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public string? ApprovalNotes { get; set; }
        public bool RequiresApproval { get; set; }
        public bool IsApproved { get; set; } = false;

        // Related entities
        public Guid? RelatedPersonId { get; set; }
        public virtual Person? RelatedPerson { get; set; }
        public Guid? RelatedAssessmentId { get; set; }
        public virtual Assessment? RelatedAssessment { get; set; }
        public Guid? RelatedServiceReferralId { get; set; }
        public virtual ServiceReferral? RelatedServiceReferral { get; set; }

        // Alias properties for backward compatibility
        public string FileName => DocumentName;
        public long FileSize => FileSizeBytes; // Alias for old property name
        public int VersionNumber => int.TryParse(Version, out int v) ? v : 1;
    }
}