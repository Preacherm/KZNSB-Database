using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DisabilityServices.Core.Entities
{
    public class ServiceType : BaseEntity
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

        // Navigation properties
        public virtual ICollection<ServiceCategory> Categories { get; set; } = new List<ServiceCategory>();
        public virtual ICollection<Service> Services { get; set; } = new List<Service>();
    }
}
