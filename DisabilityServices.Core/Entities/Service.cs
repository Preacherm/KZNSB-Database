using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DisabilityServices.Core.Entities
{
    public class Service : BaseEntity
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Description { get; set; }

        public Guid? CategoryId { get; set; }
        public virtual ServiceCategory? Category { get; set; }

        // Use ProviderOrganizationId to match your mapping profile
        [Required]
        public Guid ProviderOrganizationId { get; set; }
        public virtual Organization ProviderOrganization { get; set; } = null!;

        // JSON serialized properties for complex data
        [MaxLength(2000)]
        public string? GeographicCoverageJson { get; set; }

        [MaxLength(2000)]
        public string? EligibilityCriteriaJson { get; set; }

        [MaxLength(2000)]
        public string? ContactInfoJson { get; set; }

        public bool IsActive { get; set; } = true;

        // Service Type relationship
        public Guid? ServiceTypeId { get; set; }
        public virtual ServiceType? ServiceType { get; set; }

        public decimal? Cost { get; set; }

        [MaxLength(100)]
        public string? Duration { get; set; }

        [MaxLength(500)]
        public string? Location { get; set; }

        public bool RequiresAssessment { get; set; }

        public int? Capacity { get; set; }

        public int? WaitingListCount { get; set; }

        [MaxLength(1000)]
        public string? Requirements { get; set; }

        public int MaxWaitingTime { get; set; } = 30; // in days

        public int CurrentWaitingList { get; set; }

        [MaxLength(200)]
        public string ContactPerson { get; set; } = string.Empty;

        [MaxLength(15)]
        public string ContactPhone { get; set; } = string.Empty;

        [MaxLength(100)]
        public string ContactEmail { get; set; } = string.Empty;

        [MaxLength(500)]
        public string Address { get; set; } = string.Empty;

        // Navigation properties
        public virtual ICollection<ServiceReferral> ServiceReferrals { get; set; } = new List<ServiceReferral>();
        public virtual ICollection<ServiceEligibility> ServiceEligibilities { get; set; } = new List<ServiceEligibility>();

        // Alias property for DbContext compatibility if needed
        public Guid OrganizationId => ProviderOrganizationId;
        public virtual Organization Organization => ProviderOrganization;
    }
}