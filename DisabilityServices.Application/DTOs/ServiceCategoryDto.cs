using System;
using System.Collections.Generic;

namespace DisabilityServices.Application.DTOs
{
    public class ServiceCategoryDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Icon { get; set; }
        public string? Color { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int ServiceCount { get; set; }

        // Service Type relationship
        public Guid? ServiceTypeId { get; set; }
        public string? ServiceTypeName { get; set; }

        // Add the missing properties that your mapping expects
        public Guid? ParentCategoryId { get; set; }
        public string? ParentCategoryName { get; set; }
        public List<ServiceCategoryDto> SubCategories { get; set; } = new List<ServiceCategoryDto>();
    }

    // Alternative: Create a separate DTO for hierarchical views
    public class ServiceCategoryHierarchyDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Icon { get; set; }
        public string? Color { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int ServiceCount { get; set; }
        public Guid? ParentCategoryId { get; set; }
        public string? ParentCategoryName { get; set; }
        public List<ServiceCategoryHierarchyDto> SubCategories { get; set; } = new List<ServiceCategoryHierarchyDto>();
    }

    // Summary DTO for dropdowns and simple lists
    public class ServiceCategorySummaryDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Icon { get; set; }
        public string? Color { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }
        public int ServiceCount { get; set; }
    }
}