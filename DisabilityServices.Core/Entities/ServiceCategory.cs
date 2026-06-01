using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DisabilityServices.Core.Entities
{
    public class ServiceCategory : BaseEntity
    {
        [Required]
        [MaxLength(200)] // Changed from 100 to 200 to match configuration
        public string Name { get; set; } = string.Empty;

        [MaxLength(1000)] // Changed from 500 to 1000 to match configuration
        public string? Description { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? Icon { get; set; } = string.Empty;

        [MaxLength(7)]
        public string? Color { get; set; } = string.Empty; // Hex color code

        public int DisplayOrder { get; set; }

        public bool IsActive { get; set; } = true;

        // ✅ ADD: Self-referencing properties that your configuration expects
        public Guid? ParentCategoryId { get; set; }
        public virtual ServiceCategory? ParentCategory { get; set; }
        public virtual ICollection<ServiceCategory> SubCategories { get; set; } = new List<ServiceCategory>();

        // Service Type relationship
        public Guid? ServiceTypeId { get; set; }
        public virtual ServiceType? ServiceType { get; set; }

        // Navigation properties
        public virtual ICollection<Service> Services { get; set; } = new List<Service>();
    }
}