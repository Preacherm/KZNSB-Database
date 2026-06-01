using DisabilityServices.Core.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DisabilityServices.Application.DTOs
{
    public class CaseDocumentDto
    {
        public Guid Id { get; set; }
        public Guid CaseId { get; set; }
        public string CaseNumber { get; set; } = string.Empty;
        public string DocumentName { get; set; } = string.Empty;
        public DocumentType DocumentType { get; set; }
        public DocumentCategory Category { get; set; }
        public string Description { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public long FileSizeBytes { get; set; }
        public string ContentType { get; set; } = string.Empty;
        public bool IsConfidential { get; set; }
        public bool RequiresApproval { get; set; }
        public bool IsApproved { get; set; }
        public string UploadedByName { get; set; } = string.Empty;
        public string ApprovedByName { get; set; } = string.Empty;
        public DateTime? ApprovedDate { get; set; }
        public string Version { get; set; } = string.Empty;
        public DateTime? ExpiryDate { get; set; }
        public string Tags { get; set; } = string.Empty;
        public string RelatedPersonName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }

    public class CreateCaseDocumentDto
    {
        [Required]
        public Guid CaseId { get; set; }

        [Required]
        [MaxLength(200)]
        public string DocumentName { get; set; } = string.Empty;

        [Required]
        public DocumentType DocumentType { get; set; }

        [Required]
        public DocumentCategory Category { get; set; }

        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;

        public bool IsConfidential { get; set; }
        public bool RequiresApproval { get; set; }
        public DateTime? ExpiryDate { get; set; }

        [MaxLength(500)]
        public string Tags { get; set; } = string.Empty;

        // Related entities
        public Guid? RelatedPersonId { get; set; }
        public Guid? RelatedAssessmentId { get; set; }
        public Guid? RelatedServiceReferralId { get; set; }
    }

    public class UpdateCaseDocumentDto
    {
        [Required]
        [MaxLength(200)]
        public string DocumentName { get; set; } = string.Empty;

        [Required]
        public DocumentType DocumentType { get; set; }

        [Required]
        public DocumentCategory Category { get; set; }

        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;

        public bool IsConfidential { get; set; }
        public DateTime? ExpiryDate { get; set; }

        [MaxLength(500)]
        public string Tags { get; set; } = string.Empty;
    }

    public class CaseDocumentSearchDto
    {
        public string? SearchTerm { get; set; }
        public Guid? CaseId { get; set; }
        public DocumentType? DocumentType { get; set; }
        public DocumentCategory? Category { get; set; }
        public bool? IsConfidential { get; set; }
        public bool? RequiresApproval { get; set; }
        public bool? IsApproved { get; set; }
        public bool? IsExpired { get; set; }
        public DateTime? UploadedDateFrom { get; set; }
        public DateTime? UploadedDateTo { get; set; }
        public List<string>? Tags { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }
}
