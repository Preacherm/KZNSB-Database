using DisabilityServices.Core.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DisabilityServices.Core.Entities
{
    public class DisabilityProfile : BaseEntity
    {
        public Guid PersonId { get; set; }

        [Required]
        [MaxLength(50)]
        public string DisabilityType { get; set; } = string.Empty; // ICF codes

        public Severity Severity { get; set; }
        public DateTime? DiagnosisDate { get; set; }

        [MaxLength(200)]
        public string? DiagnosedBy { get; set; }

        [MaxLength(1000)]
        public string? Description { get; set; }

        public string? FunctionalLimitations { get; set; } // JSON serialized
        public string? AssistiveDevices { get; set; } // JSON serialized
        public bool IsPrimary { get; set; } = false;

        // Navigation properties
        public virtual Person Person { get; set; } = null!;
    }
}
