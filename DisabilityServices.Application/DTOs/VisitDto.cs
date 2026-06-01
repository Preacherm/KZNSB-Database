using System;
using System.ComponentModel.DataAnnotations;

namespace DisabilityServices.Application.DTOs
{
    // =========================================================================
    // Response DTOs
    // =========================================================================

    public class VisitDto
    {
        public Guid Id { get; set; }
        public Guid PersonId { get; set; }
        public string PersonName { get; set; } = string.Empty;
        public Guid CaseId { get; set; }
        public string CaseNumber { get; set; } = string.Empty;
        public Guid? ServiceId { get; set; }
        public string? ServiceName { get; set; }
        public Guid? ServiceTypeId { get; set; }
        public string? ServiceTypeName { get; set; }
        public Guid? ServiceReferralId { get; set; }
        public DateTime VisitDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? Location { get; set; }
        public string? AssessmentNotes { get; set; }
        public string? Results { get; set; }
        public string NextAction { get; set; } = "None";
        public string? ReferralNotes { get; set; }
        public DateTime? FollowUpDate { get; set; }
        public DateTime? CompletedDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class VisitSummaryDto
    {
        public Guid Id { get; set; }
        public string PersonName { get; set; } = string.Empty;
        public string? ServiceTypeName { get; set; }
        public DateTime VisitDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? Location { get; set; }
        public string NextAction { get; set; } = "None";
    }

    // =========================================================================
    // Request DTOs
    // =========================================================================

    /// <summary>
    /// The key DTO — simplified "one form" visit creation.
    /// System auto-creates Person (if new), Case, ServiceReferral behind the scenes.
    /// </summary>
    public class QuickVisitRequest
    {
        // Person identification
        public bool IsNewPerson { get; set; } = false;
        public Guid? PersonId { get; set; }

        // New person fields (used when IsNewPerson = true)
        [MaxLength(100)]
        public string? FirstName { get; set; }
        [MaxLength(100)]
        public string? LastName { get; set; }
        [MaxLength(15)]
        public string? Phone { get; set; }
        [MaxLength(100)]
        public string? Email { get; set; }
        [MaxLength(20)]
        public string? IdNumber { get; set; }

        // Visit details
        public Guid? ServiceId { get; set; }
        [Required]
        public Guid ServiceTypeId { get; set; }
        public DateTime VisitDate { get; set; } = DateTime.UtcNow;
        [MaxLength(500)]
        public string? Location { get; set; }

        // Assessment
        [MaxLength(2000)]
        public string? AssessmentNotes { get; set; }
        [MaxLength(2000)]
        public string? Results { get; set; }

        // Next action
        public string NextAction { get; set; } = "None";
        [MaxLength(1000)]
        public string? ReferralNotes { get; set; }
        public DateTime? FollowUpDate { get; set; }
    }

    /// <summary>
    /// Result returned after quick-create — shows what was auto-created.
    /// </summary>
    public class QuickVisitResultDto
    {
        public VisitDto Visit { get; set; } = null!;
        public Guid PersonId { get; set; }
        public string PersonName { get; set; } = string.Empty;
        public bool PersonWasCreated { get; set; }
        public Guid CaseId { get; set; }
        public string CaseNumber { get; set; } = string.Empty;
        public bool CaseWasCreated { get; set; }
        public Guid? ServiceReferralId { get; set; }
    }

    public class UpdateVisitRequest
    {
        public string? Status { get; set; }
        [MaxLength(2000)]
        public string? AssessmentNotes { get; set; }
        [MaxLength(2000)]
        public string? Results { get; set; }
        public string? NextAction { get; set; }
        [MaxLength(1000)]
        public string? ReferralNotes { get; set; }
        public DateTime? FollowUpDate { get; set; }
        public DateTime? CompletedDate { get; set; }
    }

    public class VisitSearchRequest
    {
        public Guid? PersonId { get; set; }
        public Guid? CaseId { get; set; }
        public string? Status { get; set; }
        public Guid? ServiceTypeId { get; set; }
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public string? SearchTerm { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }
}
