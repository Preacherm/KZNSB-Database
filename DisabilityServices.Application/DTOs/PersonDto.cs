using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DisabilityServices.Application.DTOs.Request;

namespace DisabilityServices.Application.DTOs
{
    public class PersonDto
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? Title { get; set; }
        public string FullName => $"{FirstName} {LastName}";
        public string? IdNumber { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public int? Age => DateOfBirth?.GetAge();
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
        public bool ConsentDataSharing { get; set; }
        public DateTime? ConsentTimestamp { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public Guid? AssignedWorkerId { get; set; }
        public string? AssignedWorkerName { get; set; }

        public List<DisabilityProfileDto> DisabilityProfiles { get; set; } = new();
        public List<CaseSummaryDto> ActiveCases { get; set; } = new();
        public int ActiveCasesCount => ActiveCases.Count;
    }

    public class PersonSummaryDto
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string? Title { get; set; }
        public string? Race { get; set; }
        public string? Province { get; set; }
        public int ActiveCasesCount { get; set; }
        public List<string> DisabilityTypes { get; set; } = new();
        public string? HighestQualification { get; set; }
        public string? AssignedWorkerName { get; set; }
        public DateTime LastUpdated { get; set; }
    }

    public class PersonLookupDto
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string? Title { get; set; }
        public string? IdNumber { get; set; }
        public string? Province { get; set; }
        public string? Race { get; set; }
    }
}
