using DisabilityServices.Core.Enums;
using System.ComponentModel.DataAnnotations;

namespace DisabilityServices.Core.Entities
{
    public class DataPermission : BaseEntity
    {
        [Required]
        public Guid UserId { get; set; }
        public virtual ApplicationUser User { get; set; } = null!;

        [Required]
        [MaxLength(100)]
        public string EntityType { get; set; } = string.Empty;

        [Required]
        public Guid EntityId { get; set; }

        [Required]
        [MaxLength(50)]
        public string Permission { get; set; } = string.Empty; // Read, Write, Delete, etc.

        [Required]
        [MaxLength(100)]
        public string GrantedBy { get; set; } = string.Empty;

        public DateTime GrantedDate { get; set; }

        public DateTime? ExpiryDate { get; set; }

        [MaxLength(500)]
        public string? Reason { get; set; }

        public bool IsActive { get; set; } = true;

        [MaxLength(1000)]
        public string? Conditions { get; set; } // JSON serialized conditions

        [Required]
        public PermissionType PermissionType { get; set; }

        [Required]
        public string DataCategories { get; set; } = string.Empty; // Comma-separated list

        public Guid? PersonId { get; set; }
        public virtual Person? Person { get; set; }

        public Guid? OrganizationId { get; set; }
        public virtual Organization? Organization { get; set; }

        public Guid? GrantedByUserId { get; set; }
        public virtual ApplicationUser? GrantedByUser { get; set; }
    }
}
