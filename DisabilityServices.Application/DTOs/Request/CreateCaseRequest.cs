using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DisabilityServices.Application.DTOs.Request
{
    public class CreateCaseRequest
    {
        [Required]
        public Guid PersonId { get; set; }

        [Required]
        public Guid PrimaryWorkerId { get; set; }

        [Required]
        public Guid OrganizationId { get; set; }

        [MaxLength(200)]
        public string? Title { get; set; }

        [MaxLength(2000)]
        public string? Description { get; set; }

        public string Priority { get; set; } = "Medium";

        [MaxLength(2000)]
        public string? CaseSummary { get; set; }

        public List<string> Goals { get; set; } = new();
    }

    public class UpdateCaseRequest
    {
        public Guid? PrimaryWorkerId { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? Status { get; set; }
        public string? Priority { get; set; }

        [MaxLength(2000)]
        public string? CaseSummary { get; set; }

        public List<string>? Goals { get; set; }
    }

    public class CreateServiceReferralRequest
    {
        [Required]
        public Guid ServiceId { get; set; }

        [Required]
        public Guid ReceivingOrganizationId { get; set; }

        public string Urgency { get; set; } = "Routine";

        [MaxLength(1000)]
        public string? Notes { get; set; }

        public DateTime? FollowUpDate { get; set; }
    }
}
