using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DisabilityServices.Core.Entities
{
    public class CaseNoteDocument : BaseEntity
    {
        [Required]
        public Guid CaseNoteId { get; set; }
        public virtual CaseNote CaseNote { get; set; } = null!;

        [Required]
        [MaxLength(200)]
        public string DocumentName { get; set; } = string.Empty;

        [Required]
        [MaxLength(500)]
        public string FilePath { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string FileType { get; set; } = string.Empty;

        public long FileSize { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string ContentType { get; set; } = string.Empty;

        [MaxLength(32)]
        public string? FileHash { get; set; } = string.Empty;

        public bool IsUploaded { get; set; }
        public DateTime? UploadedDate { get; set; }

        // Add missing properties that your DbContext expects
        public Guid? UploadedById { get; set; } // Missing - expected by DbContext
        public virtual ApplicationUser? UploadedBy { get; set; } // Missing - expected by DbContext

        // Add alias property for backward compatibility
        public string FileName => DocumentName; // Alias for backward compatibility
    }
}