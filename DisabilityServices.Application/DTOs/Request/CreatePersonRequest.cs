using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DisabilityServices.Application.DTOs.Request
{
    public class CreatePersonRequest
    {
        public string? IdNumber { get; set; }

        [Required]
        [MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string LastName { get; set; } = string.Empty;
        public string? Title { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? Gender { get; set; }
        public string? Race { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public string? Province { get; set; }
        public string? District { get; set; }
        public string? Municipality { get; set; }
        public string? Ward { get; set; }
        public Dictionary<string, string>? EmergencyContact { get; set; }
        public string? HighestQualification { get; set; }
        public bool ConsentDataSharing { get; set; } = false;
        public Guid? AssignedWorkerId { get; set; }

        public List<CreateDisabilityProfileRequest>? DisabilityProfiles { get; set; }
    }

    public class UpdatePersonRequest
    {
        [Required]
        [MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string LastName { get; set; } = string.Empty;
        public string? Title { get; set; }

        public DateTime? DateOfBirth { get; set; }
        public string? Gender { get; set; }
        public string? Race { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public string? Province { get; set; }
        public string? District { get; set; }
        public string? Municipality { get; set; }
        public string? Ward { get; set; }
        public Dictionary<string, string>? EmergencyContact { get; set; }
        public string? HighestQualification { get; set; }
        public Guid? AssignedWorkerId { get; set; }
        public List<CreateDisabilityProfileRequest>? DisabilityProfiles { get; set; }
    }

    public class AssignWorkerRequest
    {
        public Guid? WorkerId { get; set; }
    }

    public class CreateDisabilityProfileRequest
    {
        [Required]
        public string DisabilityType { get; set; } = string.Empty;
        public string Severity { get; set; } = string.Empty;
        public DateTime? DiagnosisDate { get; set; }
        public string? DiagnosedBy { get; set; }
        public string? Description { get; set; }
        public List<string>? FunctionalLimitations { get; set; }
        public List<string>? AssistiveDevices { get; set; }
        public bool IsPrimary { get; set; } = false;
    }
}
