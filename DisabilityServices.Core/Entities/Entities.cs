using System;
using System.ComponentModel.DataAnnotations;

namespace DisabilityServices.Core.Entities
{
    public abstract class BaseEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Change to nullable GUID
        public Guid? CreatedById { get; set; }
        public Guid? UpdatedById { get; set; }

        // Add the missing IsActive property that your database requires
        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; } = false;

        // Navigation properties for audit
        public virtual ApplicationUser? CreatedBy { get; set; }
        public virtual ApplicationUser? UpdatedBy { get; set; }
    }
}