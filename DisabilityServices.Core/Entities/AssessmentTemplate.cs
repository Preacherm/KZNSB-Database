using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DisabilityServices.Core.Entities
{
    public class AssessmentTemplate : BaseEntity
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Description { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string AssessmentType { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string Version { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;
        public bool IsPublished { get; set; }
        public int EstimatedDurationMinutes { get; set; }

        [MaxLength(1000)]
        public string? Instructions { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? ScoringInstructions { get; set; } = string.Empty;

        public int DisplayOrder { get; set; }

        // Navigation properties
        public virtual ICollection<AssessmentTemplateSection> Sections { get; set; } = new List<AssessmentTemplateSection>();
    }
}