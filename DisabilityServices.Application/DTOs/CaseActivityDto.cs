using DisabilityServices.Core.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DisabilityServices.Application.DTOs
{
    public class CaseActivityDto
    {
        public Guid Id { get; set; }
        public Guid CaseId { get; set; }
        public string CaseNumber { get; set; } = string.Empty;
        public ActivityType ActivityType { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string PerformedByName { get; set; } = string.Empty;
        public DateTime ActivityDate { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime? CompletedDate { get; set; }
        public ActivityStatus Status { get; set; }
        public ActivityPriority Priority { get; set; }
        public string AssignedToName { get; set; } = string.Empty;
        public string Outcome { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public int? DurationMinutes { get; set; }
        public string RelatedPersonName { get; set; } = string.Empty;
        public string Tags { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }

    public class CreateCaseActivityDto
    {
        [Required]
        public Guid CaseId { get; set; }

        [Required]
        public ActivityType ActivityType { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string Description { get; set; } = string.Empty;

        [Required]
        public DateTime ActivityDate { get; set; }

        public DateTime? DueDate { get; set; }

        [Required]
        public ActivityPriority Priority { get; set; }

        public Guid? AssignedToId { get; set; }

        [MaxLength(500)]
        public string Location { get; set; } = string.Empty;

        public int? DurationMinutes { get; set; }

        [MaxLength(500)]
        public string Tags { get; set; } = string.Empty;

        // Related entities
        public Guid? RelatedPersonId { get; set; }
        public Guid? RelatedServiceReferralId { get; set; }
        public Guid? RelatedAssessmentId { get; set; }
        public Guid? RelatedCaseNoteId { get; set; }
    }

    public class UpdateCaseActivityDto
    {
        [Required]
        public ActivityType ActivityType { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string Description { get; set; } = string.Empty;

        public DateTime ActivityDate { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime? CompletedDate { get; set; }

        [Required]
        public ActivityStatus Status { get; set; }

        [Required]
        public ActivityPriority Priority { get; set; }

        public Guid? AssignedToId { get; set; }

        [MaxLength(1000)]
        public string Outcome { get; set; } = string.Empty;

        [MaxLength(500)]
        public string Location { get; set; } = string.Empty;

        public int? DurationMinutes { get; set; }

        [MaxLength(500)]
        public string Tags { get; set; } = string.Empty;
    }

    public class CaseActivitySearchDto
    {
        public string? SearchTerm { get; set; }
        public Guid? CaseId { get; set; }
        public ActivityType? ActivityType { get; set; }
        public ActivityStatus? Status { get; set; }
        public ActivityPriority? Priority { get; set; }
        public Guid? PerformedById { get; set; }
        public Guid? AssignedToId { get; set; }
        public DateTime? ActivityDateFrom { get; set; }
        public DateTime? ActivityDateTo { get; set; }
        public bool? IsOverdue { get; set; }
        public bool? IsCompleted { get; set; }
        public List<string>? Tags { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }

    public class CaseDocumentationSummaryDto
    {
        public int TotalNotes { get; set; }
        public int TotalDocuments { get; set; }
        public int TotalActivities { get; set; }
        public int PendingApprovals { get; set; }
        public int OverdueFollowUps { get; set; }
        public int OverdueActivities { get; set; }
        public Dictionary<NoteType, int> NotesByType { get; set; } = new();
        public Dictionary<DocumentType, int> DocumentsByType { get; set; } = new();
        public Dictionary<ActivityType, int> ActivitiesByType { get; set; } = new();
        public List<CaseNoteDto> RecentNotes { get; set; } = new();
        public List<CaseActivityDto> UpcomingActivities { get; set; } = new();
    }
}
