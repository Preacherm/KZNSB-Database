using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DisabilityServices.Application.DTOs
{
    public class CaseDto
    {
        public Guid Id { get; set; }
        public string CaseNumber { get; set; } = string.Empty;
        public Guid PersonId { get; set; }
        public string PersonFullName { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? CaseSummary { get; set; }
        public string Status { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty;
        public DateTime OpenedDate { get; set; }
        public DateTime? ClosedDate { get; set; }
        public Guid PrimaryWorkerId { get; set; }
        public string? PrimaryWorkerName { get; set; }
        public Guid OrganizationId { get; set; }
        public string? Goals { get; set; }
        public int ServiceReferralsCount { get; set; }
        public int ActiveCasesNotesCount { get; set; }
        public int DocumentsCount { get; set; }
        public int AssessmentsCount { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public Guid? CreatedById { get; set; }
        public Guid? UpdatedById { get; set; }
    }

    public class CaseSummaryDto
    {
        public Guid Id { get; set; }
        public string Status { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty;
        public DateTime OpenedDate { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string? PrimaryWorkerName { get; set; }
        public string? OrganizationName { get; set; }
    }
}
