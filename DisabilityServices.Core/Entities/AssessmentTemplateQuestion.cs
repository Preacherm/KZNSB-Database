using System;
using System.ComponentModel.DataAnnotations;

namespace DisabilityServices.Core.Entities
{
    public class AssessmentTemplateQuestion : BaseEntity
    {
        [Required]
        public Guid AssessmentTemplateSectionId { get; set; } // This should match the foreign key
        public virtual AssessmentTemplateSection AssessmentTemplateSection { get; set; } = null!; // This should match the navigation property

        [Required]
        [MaxLength(1000)]
        public string QuestionText { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string QuestionType { get; set; } = string.Empty; // Text, Number, YesNo, MultipleChoice, etc.

        public string? AnswerOptions { get; set; } = string.Empty; // JSON for multiple choice options

        public decimal? MaxScore { get; set; }

        public bool IsRequired { get; set; } = true;

        public int DisplayOrder { get; set; }

        [MaxLength(500)]
        public string? HelpText { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? ValidationRules { get; set; } = string.Empty; // JSON for validation rules
    }
}