using DisabilityServices.Core.Enums;
using System.ComponentModel.DataAnnotations;

namespace DisabilityServices.Core.Entities
{
    public class Organization : BaseEntity
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public OrganizationType OrganizationType { get; set; }

        public Province? Province { get; set; }

        [MaxLength(100)]
        public string? District { get; set; }

        [MaxLength(100)]
        public string? Municipality { get; set; }

        [MaxLength(50)]
        public string? RegistrationNumber { get; set; }

        // Required contact fields from your database schema
        [Required]
        [MaxLength(100)]
        public string ContactEmail { get; set; } = string.Empty;

        [Required]
        [MaxLength(15)]
        public string ContactPhone { get; set; } = string.Empty;

        // Navigation properties
        public virtual ICollection<ApplicationUser> Users { get; set; } = new List<ApplicationUser>();
        public virtual ICollection<Service> Services { get; set; } = new List<Service>();
        public virtual ICollection<Case> Cases { get; set; } = new List<Case>();

        // Note: CreatedBy and UpdatedBy navigation properties are inherited from BaseEntity
    }
}