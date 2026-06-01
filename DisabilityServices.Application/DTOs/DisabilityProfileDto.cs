using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DisabilityServices.Application.DTOs
{
    public class DisabilityProfileDto
    {
        public Guid Id { get; set; }
        public Guid PersonId { get; set; }
        public string DisabilityType { get; set; } = string.Empty;
        public string Severity { get; set; } = string.Empty;
        public DateTime? DiagnosisDate { get; set; }
        public string? DiagnosedBy { get; set; }
        public string? Description { get; set; }
        public List<string>? FunctionalLimitations { get; set; }
        public List<string>? AssistiveDevices { get; set; }
        public bool IsPrimary { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
