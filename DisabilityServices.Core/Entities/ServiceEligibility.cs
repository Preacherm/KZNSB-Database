using System;
using System.ComponentModel.DataAnnotations;

namespace DisabilityServices.Core.Entities
{
    public class ServiceEligibility : BaseEntity
    {
        [Required]
        public Guid ServiceId { get; set; }
        public virtual Service Service { get; set; } = null!;

        [Required]
        [MaxLength(100)]
        public string EligibilityType { get; set; } = string.Empty;

        [Required]
        [MaxLength(500)]
        public string Criteria { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Description { get; set; }

        public bool IsRequired { get; set; } = true;

        public int DisplayOrder { get; set; }

        [MaxLength(100)]
        public string? AgeRange { get; set; }

        [MaxLength(100)]
        public string? IncomeRange { get; set; }

        [MaxLength(200)]
        public string? DisabilityTypes { get; set; } // JSON array of disability types

        [MaxLength(200)]
        public string? GeographicRestrictions { get; set; } // JSON array of provinces/municipalities
    }
}