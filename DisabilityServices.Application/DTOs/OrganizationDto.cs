using DisabilityServices.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DisabilityServices.Application.DTOs
{
    public class OrganizationDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string Province { get; set; } = string.Empty; // Changed to string to match mapping
        public string District { get; set; } = string.Empty;
        public string Municipality { get; set; } = string.Empty;
        public string RegistrationNumber { get; set; } = string.Empty;
        public string ContactEmail { get; set; } = string.Empty; // Added missing property
        public string ContactPhone { get; set; } = string.Empty; // Added missing property
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public List<UserSummaryDto> Users { get; set; } = new();
        public List<ServiceSummaryDto> Services { get; set; } = new();
    }

    public class OrganizationSummaryDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string Province { get; set; } = string.Empty; // Changed to string to match mapping
        public string ContactEmail { get; set; } = string.Empty; // Added missing property
        public string ContactPhone { get; set; } = string.Empty; // Added missing property
    }
}