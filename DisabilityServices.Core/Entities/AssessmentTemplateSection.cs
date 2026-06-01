using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DisabilityServices.Core.Entities
{
    public class AssessmentTemplateSection : BaseEntity
    {
        [Required]
        public Guid AssessmentTemplateId { get; set; } // This should match the foreign key
        public virtual AssessmentTemplate AssessmentTemplate { get; set; } = null!; // This should match the navigation property

        [Required]
        [MaxLength(200)]
        public string SectionName { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Description { get; set; } = string.Empty;

        public int DisplayOrder { get; set; }

        public decimal? MaxScore { get; set; }

        [MaxLength(500)]
        public string? ScoringInstructions { get; set; } = string.Empty;

        public bool IsRequired { get; set; } = true;

        // Navigation properties
        public virtual ICollection<AssessmentTemplateQuestion> Questions { get; set; } = new List<AssessmentTemplateQuestion>();
    }
}