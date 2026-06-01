using DisabilityServices.Core.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DisabilityServices.Application.DTOs
{
    public class ServiceReferralDto
    {
        public Guid Id { get; set; }
        public Guid CaseId { get; set; }
        public Guid ServiceId { get; set; }
        public ServiceSummaryDto? Service { get; set; }
        public Guid ReferringUserId { get; set; }
        public UserSummaryDto? ReferringUser { get; set; }
        public Guid ReferringOrganizationId { get; set; }
        public OrganizationSummaryDto? ReferringOrganization { get; set; }
        public Guid ReceivingOrganizationId { get; set; }
        public OrganizationSummaryDto? ReceivingOrganization { get; set; }
        public DateTime ReferralDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public string Urgency { get; set; } = string.Empty;
        public string? Notes { get; set; }
        public DateTime? FollowUpDate { get; set; }
        public string? Outcome { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        // Extended properties for enhanced referral management
        public string Priority { get; set; } = string.Empty; // enum as string
        public string ReferralReason { get; set; } = string.Empty;
        public DateTime? AppointmentDate { get; set; }
        public DateTime? CompletionDate { get; set; }
        public bool ConsentProvided { get; set; }
        public DateTime? ConsentDate { get; set; }
        public string CaseNumber { get; set; } = string.Empty;
        public string PersonName { get; set; } = string.Empty;
        public string ServiceName { get; set; } = string.Empty;
        public string OrganizationName { get; set; } = string.Empty;
        public string ReferredByName { get; set; } = string.Empty;
    }

    public class AssessmentDto
    {
        public Guid Id { get; set; }
        public Guid PersonId { get; set; }
        public Guid? CaseId { get; set; }
        public Guid ConductedById { get; set; }
        public UserSummaryDto? ConductedBy { get; set; }
        public string AssessmentType { get; set; } = string.Empty;
        public DateTime AssessmentDate { get; set; }
        public string? Findings { get; set; }
        public string? Recommendations { get; set; }
        public Dictionary<string, object>? Score { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        // Extended properties for enhanced assessment management
        public string AssessmentNumber { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty; // enum as string
        public DateTime ScheduledDate { get; set; }
        public DateTime? CompletedDate { get; set; }
        public string Purpose { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public int EstimatedDurationMinutes { get; set; }
        public string Instructions { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public string Summary { get; set; } = string.Empty;
        public string DisabilityLevel { get; set; } = string.Empty; // enum as string
        public string SupportNeeds { get; set; } = string.Empty;
        public bool RequiresFollowUp { get; set; }
        public DateTime? NextAssessmentDate { get; set; }
        public bool ConsentProvided { get; set; }
        public DateTime? ConsentDate { get; set; }
        public string ConsentProvidedByName { get; set; } = string.Empty;
        public string PersonName { get; set; } = string.Empty;
        public string CaseNumber { get; set; } = string.Empty;
        public string AssessorName { get; set; } = string.Empty;
        public List<AssessmentDocumentDto> Documents { get; set; } = new();
        public List<AssessmentScoreDto> Scores { get; set; } = new();
    }

    public class CaseNoteDto
    {
        public Guid Id { get; set; }
        public Guid CaseId { get; set; }
        public Guid AuthorId { get; set; }
        public UserSummaryDto? Author { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public bool IsConfidential { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        // Extended properties for enhanced case note management
        public string CaseNumber { get; set; } = string.Empty;
        public string NoteType { get; set; } = string.Empty; // enum as string
        public string Priority { get; set; } = string.Empty; // enum as string
        public string Tags { get; set; } = string.Empty;
        public DateTime? FollowUpDate { get; set; }
        public bool IsFollowUpComplete { get; set; }
        public Guid? AssignedToId { get; set; }
        public string AssignedToName { get; set; } = string.Empty;
        public bool RequiresApproval { get; set; }
        public bool IsApproved { get; set; }
        public Guid? ApprovedById { get; set; }
        public string ApprovedByName { get; set; } = string.Empty;
        public DateTime? ApprovedDate { get; set; }
        public string RelatedPersonName { get; set; } = string.Empty;
        public List<CaseNoteDocumentDto> Documents { get; set; } = new();
        public List<CaseNoteCommentDto> Comments { get; set; } = new();
    }

    public class CreateCaseNoteDto
    {
        [Required]
        public Guid CaseId { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Content { get; set; } = string.Empty;

        [Required]
        public string Type { get; set; } = string.Empty;

        public bool IsConfidential { get; set; }

        // Extended properties
        [Required]
        public string NoteType { get; set; } = string.Empty;

        [Required]
        public string Priority { get; set; } = string.Empty;

        [MaxLength(500)]
        public string Tags { get; set; } = string.Empty;

        public DateTime? FollowUpDate { get; set; }
        public Guid? AssignedToId { get; set; }
        public bool RequiresApproval { get; set; }

        // Related entities
        public Guid? RelatedPersonId { get; set; }
        public Guid? RelatedServiceReferralId { get; set; }
        public Guid? RelatedAssessmentId { get; set; }
    }
    public class UpdateCaseNoteDto
    {
        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Content { get; set; } = string.Empty;

        [Required]
        public string Type { get; set; } = string.Empty;

        public bool IsConfidential { get; set; }

        [Required]
        public string NoteType { get; set; } = string.Empty;

        [Required]
        public string Priority { get; set; } = string.Empty;

        [MaxLength(500)]
        public string Tags { get; set; } = string.Empty;

        public DateTime? FollowUpDate { get; set; }
        public bool IsFollowUpComplete { get; set; }
        public Guid? AssignedToId { get; set; }
    }

    public class CaseNoteSearchDto
    {
        public string? SearchTerm { get; set; }
        public Guid? CaseId { get; set; }
        public Guid? AuthorId { get; set; }
        public Guid? AssignedToId { get; set; }
        public string? Type { get; set; }
        public string? NoteType { get; set; }
        public string? Priority { get; set; }
        public bool? IsConfidential { get; set; }
        public bool? RequiresApproval { get; set; }
        public bool? IsApproved { get; set; }
        public bool? HasFollowUp { get; set; }
        public bool? IsFollowUpOverdue { get; set; }
        public DateTime? CreatedDateFrom { get; set; }
        public DateTime? CreatedDateTo { get; set; }
        public List<string>? Tags { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }

    public class CaseNoteDocumentDto
    {
        public Guid Id { get; set; }
        public string DocumentName { get; set; } = string.Empty;
        public string DocumentType { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public long FileSizeBytes { get; set; }
        public string ContentType { get; set; } = string.Empty;
        public bool IsConfidential { get; set; }
        public string UploadedByName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }

    public class CaseNoteCommentDto
    {
        public Guid Id { get; set; }
        public string Content { get; set; } = string.Empty;
        public Guid AuthorId { get; set; }
        public string AuthorName { get; set; } = string.Empty;
        public Guid? ParentCommentId { get; set; }
        public bool IsEdited { get; set; }
        public DateTime? EditedDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<CaseNoteCommentDto> Replies { get; set; } = new();
    }
    public class CreateCaseNoteCommentDto
    {
        [Required]
        public string Content { get; set; } = string.Empty;

        public Guid? ParentCommentId { get; set; }
    }

    public class UpdateCaseNoteCommentDto
    {
        [Required]
        public string Content { get; set; } = string.Empty;
    }
    public class CreateCaseNoteDocumentDto
    {
        [Required]
        [MaxLength(200)]
        public string DocumentName { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string DocumentType { get; set; } = string.Empty;

        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;

        public bool IsConfidential { get; set; }
    }
    public class DataPermissionDto
    {
        public Guid Id { get; set; }
        public Guid PersonId { get; set; }
        public Guid? OrganizationId { get; set; }
        public OrganizationSummaryDto? Organization { get; set; }
        public Guid? UserId { get; set; }
        public UserSummaryDto? User { get; set; }
        public string PermissionType { get; set; } = string.Empty;
        public List<string> DataCategories { get; set; } = new();
        public DateTime GrantedDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public bool IsActive { get; set; }
        public Guid? GrantedByUserId { get; set; }
        public UserSummaryDto? GrantedByUser { get; set; }
        public DateTime CreatedAt { get; set; }

        // Extended properties for POPIA compliance
        public string Purpose { get; set; } = string.Empty;
        public string LegalBasis { get; set; } = string.Empty;
        public bool CanWithdraw { get; set; } = true;
        public DateTime? WithdrawnDate { get; set; }
        public string? WithdrawalReason { get; set; }
        public bool RequiresReconfirmation { get; set; }
        public DateTime? LastReconfirmed { get; set; }
        public string ConsentMethod { get; set; } = string.Empty; // Electronic, Written, Verbal
        public string ConsentEvidence { get; set; } = string.Empty; // Reference to evidence
    }

    public class CreateDataPermissionDto
    {
        [Required]
        public Guid PersonId { get; set; }

        public Guid? OrganizationId { get; set; }
        public Guid? UserId { get; set; }

        [Required]
        public string PermissionType { get; set; } = string.Empty;

        [Required]
        public List<string> DataCategories { get; set; } = new();

        [Required]
        [MaxLength(500)]
        public string Purpose { get; set; } = string.Empty;

        [Required]
        public string LegalBasis { get; set; } = string.Empty;

        public DateTime? ExpiryDate { get; set; }
        public bool RequiresReconfirmation { get; set; }

        [Required]
        public string ConsentMethod { get; set; } = string.Empty;

        [MaxLength(500)]
        public string ConsentEvidence { get; set; } = string.Empty;
    }
    public class WithdrawDataPermissionDto
    {
        [Required]
        [MaxLength(500)]
        public string WithdrawalReason { get; set; } = string.Empty;

        [Required]
        public string ConsentMethod { get; set; } = string.Empty;

        [MaxLength(500)]
        public string ConsentEvidence { get; set; } = string.Empty;
    }

    public class DataPermissionSearchDto
    {
        public Guid? PersonId { get; set; }
        public Guid? OrganizationId { get; set; }
        public Guid? UserId { get; set; }
        public string? PermissionType { get; set; }
        public List<string>? DataCategories { get; set; }
        public bool? IsActive { get; set; }
        public bool? IsExpired { get; set; }
        public bool? RequiresReconfirmation { get; set; }
        public DateTime? GrantedDateFrom { get; set; }
        public DateTime? GrantedDateTo { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }

    public class UpdateDataPermissionDto
    {
        public Guid? OrganizationId { get; set; }
        public Guid? UserId { get; set; }

        [Required]
        public string PermissionType { get; set; } = string.Empty;

        [Required]
        public List<string> DataCategories { get; set; } = new();

        [Required]
        [MaxLength(500)]
        public string Purpose { get; set; } = string.Empty;

        [Required]
        public string LegalBasis { get; set; } = string.Empty;

        public DateTime? ExpiryDate { get; set; }
        public bool IsActive { get; set; }
        public bool RequiresReconfirmation { get; set; }
    }
    public class CreateAssessmentDto
    {
        [Required]
        public Guid PersonId { get; set; }

        public Guid? CaseId { get; set; }

        [Required]
        public Guid AssessorId { get; set; }

        [Required]
        [MaxLength(100)]
        public string AssessmentType { get; set; } = string.Empty;

        [Required]
        public DateTime ScheduledDate { get; set; }

        [Required]
        [MaxLength(500)]
        public string Purpose { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Location { get; set; }

        public int EstimatedDurationMinutes { get; set; } = 120;

        [MaxLength(1000)]
        public string? Instructions { get; set; }

        [MaxLength(1000)]
        public string? Notes { get; set; }

        public bool ConsentProvided { get; set; }

        public DateTime? ConsentDate { get; set; }

        public Guid? ConsentProvidedById { get; set; }
    }

    public class UpdateAssessmentDto
    {
        [Required]
        public string Status { get; set; } = string.Empty;

        public DateTime? ScheduledDate { get; set; }
        public DateTime? CompletedDate { get; set; }
        public DateTime? AssessmentDate { get; set; }

        [MaxLength(500)]
        public string Location { get; set; } = string.Empty;

        [Range(30, 480)]
        public int EstimatedDurationMinutes { get; set; }

        [MaxLength(1000)]
        public string Instructions { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string Notes { get; set; } = string.Empty;

        public string? Findings { get; set; }
        public string? Recommendations { get; set; }

        [MaxLength(2000)]
        public string Summary { get; set; } = string.Empty;

        public string? DisabilityLevel { get; set; }

        [MaxLength(500)]
        public string SupportNeeds { get; set; } = string.Empty;

        public bool RequiresFollowUp { get; set; }
        public DateTime? NextAssessmentDate { get; set; }

        public Dictionary<string, object>? Score { get; set; }
        public List<UpdateAssessmentScoreDto> Scores { get; set; } = new();
    }

    public class AssessmentSearchDto
    {
        public Guid? PersonId { get; set; }
        public Guid? CaseId { get; set; }
        public Guid? AssessorId { get; set; }
        public string? AssessmentType { get; set; }
        public string? Status { get; set; }
        public DateTime? ScheduledDateFrom { get; set; }
        public DateTime? ScheduledDateTo { get; set; }
        public DateTime? CompletedDateFrom { get; set; }
        public DateTime? CompletedDateTo { get; set; }
        public Guid? OrganizationId { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? SortBy { get; set; }
        public bool SortDescending { get; set; }
    }

    public class AssessmentDocumentDto
    {
        public Guid Id { get; set; }
        public string DocumentName { get; set; } = string.Empty;
        public string DocumentType { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public long FileSizeBytes { get; set; }
        public string ContentType { get; set; } = string.Empty;
        public bool IsRequired { get; set; }
        public bool IsUploaded { get; set; }
        public DateTime? UploadedDate { get; set; }
    }

    public class CreateAssessmentDocumentDto
    {
        [Required]
        [MaxLength(200)]
        public string DocumentName { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string DocumentType { get; set; } = string.Empty;

        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;

        public bool IsRequired { get; set; }
    }

    public class AssessmentScoreDto
    {
        public Guid Id { get; set; }
        public string Category { get; set; } = string.Empty;
        public string Subcategory { get; set; } = string.Empty;
        public decimal Score { get; set; }
        public decimal? MaxScore { get; set; }
        public string Comments { get; set; } = string.Empty;
        public int DisplayOrder { get; set; }
    }

    public class CreateAssessmentScoreDto
    {
        [Required]
        [MaxLength(100)]
        public string Category { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string Subcategory { get; set; } = string.Empty;

        [Required]
        [Range(0, double.MaxValue)]
        public decimal Score { get; set; }

        [Range(0, double.MaxValue)]
        public decimal? MaxScore { get; set; }

        [MaxLength(500)]
        public string Comments { get; set; } = string.Empty;

        public int DisplayOrder { get; set; }
    }

    public class UpdateAssessmentScoreDto
    {
        public Guid? Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Category { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string Subcategory { get; set; } = string.Empty;

        [Required]
        [Range(0, double.MaxValue)]
        public decimal Score { get; set; }

        [Range(0, double.MaxValue)]
        public decimal? MaxScore { get; set; }

        [MaxLength(500)]
        public string Comments { get; set; } = string.Empty;

        public int DisplayOrder { get; set; }
    }

    // Assessment Template DTOs
    public class AssessmentTemplateDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string AssessmentType { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public int EstimatedDurationMinutes { get; set; }
        public string Instructions { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public List<AssessmentTemplateSectionDto> Sections { get; set; } = new();
    }

    public class CreateAssessmentTemplateDto
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string Description { get; set; } = string.Empty;

        [Required]
        public string AssessmentType { get; set; } = string.Empty;

        [Range(30, 480)]
        public int EstimatedDurationMinutes { get; set; } = 120;

        [MaxLength(1000)]
        public string Instructions { get; set; } = string.Empty;

        public List<CreateAssessmentTemplateSectionDto> Sections { get; set; } = new();
    }

    public class AssessmentTemplateSectionDto
    {
        public Guid Id { get; set; }
        public string SectionName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int DisplayOrder { get; set; }
        public decimal? MaxScore { get; set; }
        public bool IsRequired { get; set; }
        public string Instructions { get; set; } = string.Empty;
        public List<AssessmentTemplateQuestionDto> Questions { get; set; } = new();
    }

    public class CreateAssessmentTemplateSectionDto
    {
        [Required]
        [MaxLength(200)]
        public string SectionName { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string Description { get; set; } = string.Empty;

        public int DisplayOrder { get; set; }
        public decimal? MaxScore { get; set; }
        public bool IsRequired { get; set; } = true;

        [MaxLength(1000)]
        public string Instructions { get; set; } = string.Empty;

        public List<CreateAssessmentTemplateQuestionDto> Questions { get; set; } = new();
    }

    public class AssessmentTemplateQuestionDto
    {
        public Guid Id { get; set; }
        public string QuestionText { get; set; } = string.Empty;
        public string QuestionType { get; set; } = string.Empty; // enum as string
        public int DisplayOrder { get; set; }
        public bool IsRequired { get; set; }
        public decimal? MaxScore { get; set; }
        public string Instructions { get; set; } = string.Empty;
        public string AnswerOptions { get; set; } = string.Empty;
    }

    public class CreateAssessmentTemplateQuestionDto
    {
        [Required]
        [MaxLength(500)]
        public string QuestionText { get; set; } = string.Empty;

        [Required]
        public string QuestionType { get; set; } = string.Empty;

        public int DisplayOrder { get; set; }
        public bool IsRequired { get; set; } = true;
        public decimal? MaxScore { get; set; }

        [MaxLength(1000)]
        public string Instructions { get; set; } = string.Empty;

        [MaxLength(2000)]
        public string AnswerOptions { get; set; } = string.Empty;
    }

    public class AssessmentSummaryDto
    {
        public int TotalAssessments { get; set; }
        public int ScheduledAssessments { get; set; }
        public int CompletedAssessments { get; set; }
        public int OverdueAssessments { get; set; }
        public int RequiringFollowUp { get; set; }
        public Dictionary<string, int> AssessmentsByType { get; set; } = new();
        public Dictionary<string, int> AssessmentsByDisabilityLevel { get; set; } = new();
    }
}
