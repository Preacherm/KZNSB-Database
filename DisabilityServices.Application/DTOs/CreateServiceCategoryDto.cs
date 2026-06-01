using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DisabilityServices.Application.DTOs
{
    public class CreateServiceCategoryDto
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Description { get; set; }

        [MaxLength(50)]
        public string? Icon { get; set; }

        [MaxLength(7)]
        public string? Color { get; set; }

        public int DisplayOrder { get; set; }

        public bool IsActive { get; set; } = true;

        public Guid? ParentCategoryId { get; set; }

        public Guid? ServiceTypeId { get; set; }
    }

    public class UpdateServiceCategoryDto
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Description { get; set; }

        [MaxLength(50)]
        public string? Icon { get; set; }

        [MaxLength(7)]
        public string? Color { get; set; }

        public int DisplayOrder { get; set; }

        public bool IsActive { get; set; } = true;

        // ADD: ParentCategoryId property that the service expects
        public Guid? ParentCategoryId { get; set; }

        public Guid? ServiceTypeId { get; set; }
    }

    // Alternative: Create a separate DTO for moving categories if you prefer
    public class MoveCategoryDto
    {
        [Required]
        public Guid CategoryId { get; set; }

        public Guid? NewParentCategoryId { get; set; }
    }
}