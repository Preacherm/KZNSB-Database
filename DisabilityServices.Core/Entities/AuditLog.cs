using System;
using System.ComponentModel.DataAnnotations;

namespace DisabilityServices.Core.Entities
{
    public class AuditLog
    {
        public Guid Id { get; set; }

        // Changed from EntityType to match configuration expectation of TableName
        [Required]
        [MaxLength(100)] // Updated to match configuration (was 50)
        public string TableName { get; set; } = string.Empty;

        // Keep EntityId for backward compatibility but also add RecordId
        public Guid? EntityId { get; set; } // Made nullable to match usage
        public Guid? RecordId { get; set; } // Add this property that the interface expects

        [Required]
        [MaxLength(100)] // Updated to match configuration (was 50)
        public string Action { get; set; } = string.Empty;

        // Keep Details for backward compatibility
        public string? Details { get; set; } = string.Empty;

        [Required]
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        // User relationship properties
        public Guid? UserId { get; set; } // Made nullable to match configuration
        public virtual ApplicationUser? User { get; set; } // Add navigation property

        [MaxLength(100)]
        public string? UserName { get; set; } = string.Empty;

        [MaxLength(45)]
        public string? IpAddress { get; set; }

        [MaxLength(500)]
        public string? UserAgent { get; set; }

        // Person relationship properties (expected by configuration)
        public Guid? PersonId { get; set; } // Add PersonId property
        public virtual Person? Person { get; set; } // Add navigation property

        public Guid? OrganizationId { get; set; }

        // JSON fields for detailed audit information
        public string? OldValues { get; set; } // Will be mapped as nvarchar(max)
        public string? NewValues { get; set; } // Will be mapped as nvarchar(max)

        // Additional useful properties for auditing
        public string? EntityType { get; set; } // Keep for backward compatibility
        public DateTime CreatedAt => Timestamp; // Alias for consistency
    }
}