using System;
using System.ComponentModel.DataAnnotations;

namespace DisabilityServices.Core.Entities
{
    public class Consent : BaseEntity
    {
        [Required]
        public Guid PersonId { get; set; }
        public virtual Person Person { get; set; } = null!;

        [Required]
        [MaxLength(500)] // Your DbContext expects MaxLength(500), but you have MaxLength(100)
        public string Purpose { get; set; } = string.Empty; // Changed from MaxLength(100) to MaxLength(500)

        [Required]
        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;

        [Required]
        public bool IsGranted { get; set; }

        [Required]
        public DateTime ConsentDate { get; set; }

        public DateTime? ExpiryDate { get; set; }
        public DateTime? RevokedDate { get; set; }

        [MaxLength(1000)]
        public string? RevokedReason { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string ConsentType { get; set; } = string.Empty; // DataProcessing, DataSharing, etc.

        [MaxLength(100)]
        public string? ConsentMethod { get; set; } = string.Empty; // Verbal, Written, Electronic

        [MaxLength(500)]
        public string? LegalBasis { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        [MaxLength(1000)]
        public string? AdditionalNotes { get; set; } = string.Empty;

        // Add missing properties that your DbContext expects
        public Guid? ConsentGivenById { get; set; } // Missing - expected by DbContext
        public virtual ApplicationUser? ConsentGivenBy { get; set; } // Missing - expected by DbContext
    }
}