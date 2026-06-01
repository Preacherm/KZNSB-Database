using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DisabilityServices.Application.DTOs
{
    public class ServiceDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public Guid? CategoryId { get; set; }
        public ServiceCategoryDto? Category { get; set; }
        public Guid ProviderOrganizationId { get; set; }
        public OrganizationSummaryDto? ProviderOrganization { get; set; }
        public List<string>? GeographicCoverage { get; set; }
        public List<string>? EligibilityCriteria { get; set; }
        public Dictionary<string, string>? ContactInfo { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        // Service Type relationship
        public Guid? ServiceTypeId { get; set; }
        public string? ServiceTypeName { get; set; }
        public string? CategoryName { get; set; }
        public decimal? Cost { get; set; }
        public bool RequiresAssessment { get; set; }
        public int MaxWaitingTime { get; set; } = 30; // in days
        public int CurrentWaitingList { get; set; }
        public string ContactPerson { get; set; } = string.Empty;
        public string ContactPhone { get; set; } = string.Empty;
        public string ContactEmail { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string OrganizationName { get; set; } = string.Empty;
        public List<ServiceEligibilityDto> Eligibilities { get; set; } = new();
    }

    public class CreateServiceDto
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Description { get; set; }

        [Required]
        public Guid OrganizationId { get; set; }

        public Guid? CategoryId { get; set; }

        public Guid? ServiceTypeId { get; set; }

        public decimal? Cost { get; set; }

        [MaxLength(100)]
        public string? Duration { get; set; }

        [MaxLength(500)]
        public string? Location { get; set; }

        public bool IsActive { get; set; } = true;

        public int? Capacity { get; set; }

        public int? WaitingListCount { get; set; }

        [MaxLength(1000)]
        public string? Requirements { get; set; }

        [MaxLength(1000)]
        public string? ContactInfo { get; set; }

        public List<string> Eligibilities { get; set; } = new List<string>();
    }

    public class UpdateServiceDto
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Description { get; set; }

        public Guid? CategoryId { get; set; }

        public Guid? ServiceTypeId { get; set; }

        public decimal? Cost { get; set; }

        [MaxLength(100)]
        public string? Duration { get; set; }

        [MaxLength(500)]
        public string? Location { get; set; }

        public bool IsActive { get; set; } = true;

        public int? Capacity { get; set; }

        public int? WaitingListCount { get; set; }

        [MaxLength(1000)]
        public string? Requirements { get; set; }

        [MaxLength(1000)]
        public string? ContactInfo { get; set; }

        public List<string> Eligibilities { get; set; } = new List<string>();
    }

    public class ServiceSearchDto
    {
        public string? SearchTerm { get; set; }
        public Guid? ServiceTypeId { get; set; }
        public Guid? CategoryId { get; set; }
        public Guid? ProviderOrganizationId { get; set; }
        public string? Province { get; set; }
        public bool? IsActive { get; set; }
        public decimal? MaxCost { get; set; }
        public bool? AvailableNow { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }

    public class ServiceEligibilityDto
    {
        public Guid Id { get; set; }
        public string EligibilityType { get; set; } = string.Empty;
        public string Criteria { get; set; } = string.Empty;
        public bool IsRequired { get; set; }
    }

    public class CreateServiceEligibilityDto
    {
        [Required]
        [MaxLength(100)]
        public string EligibilityType { get; set; } = string.Empty;

        [Required]
        [MaxLength(500)]
        public string Criteria { get; set; } = string.Empty;

        public bool IsRequired { get; set; } = true;
    }

    public class UpdateServiceEligibilityDto
    {
        public Guid? Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string EligibilityType { get; set; } = string.Empty;

        [Required]
        [MaxLength(500)]
        public string Criteria { get; set; } = string.Empty;

        public bool IsRequired { get; set; } = true;
    }

    public class CreateServiceReferralDto
    {
        [Required]
        public Guid CaseId { get; set; }

        [Required]
        public Guid ServiceId { get; set; }

        [Required]
        public Guid ReceivingOrganizationId { get; set; }

        [Required]
        public string Priority { get; set; } = string.Empty;

        [Required]
        public string Urgency { get; set; } = string.Empty;

        [Required]
        [MaxLength(1000)]
        public string ReferralReason { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Notes { get; set; }

        public DateTime? AppointmentDate { get; set; }
        public DateTime? FollowUpDate { get; set; }

        [Required]
        public bool ConsentProvided { get; set; }
    }

    public class CancelServiceReferralDto
    {
        [Required]
        [MaxLength(500)]
        public string Reason { get; set; } = string.Empty;
    }

    public class UpdateServiceReferralDto
    {
        [Required]
        public string Status { get; set; } = string.Empty;

        public string Priority { get; set; } = string.Empty;
        public string Urgency { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Notes { get; set; }

        public DateTime? AppointmentDate { get; set; }
        public DateTime? CompletionDate { get; set; }
        public DateTime? FollowUpDate { get; set; }

        [MaxLength(1000)]
        public string? Outcome { get; set; }
    }

    public class ServiceReferralSearchDto
    {
        public Guid? CaseId { get; set; }
        public Guid? ServiceId { get; set; }
        public Guid? ReferringOrganizationId { get; set; }
        public Guid? ReceivingOrganizationId { get; set; }
        public string? Status { get; set; }
        public string? Priority { get; set; }
        public string? Urgency { get; set; }
        public DateTime? ReferralDateFrom { get; set; }
        public DateTime? ReferralDateTo { get; set; }
        public bool? OverdueOnly { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }
}
