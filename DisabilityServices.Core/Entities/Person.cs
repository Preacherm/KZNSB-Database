using DisabilityServices.Core.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;

namespace DisabilityServices.Core.Entities
{
    public class Person : BaseEntity
    {
        // Id is inherited from BaseEntity (with Guid.NewGuid() initializer)

        // Your DbContext expects "IdentityNumber", but you have "IdNumber"
        [MaxLength(20)] // Your DbContext config expects MaxLength(20), not 13
        public string IdentityNumber { get; set; } = string.Empty; // Changed from IdNumber to IdentityNumber

        [Required]
        [MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string LastName { get; set; } = string.Empty;
        public string? Title { get; set; }

        public DateTime? DateOfBirth { get; set; }

        public Gender? Gender { get; set; }
        public Race? Race { get; set; }
        public Qualification? HighestQualification { get; set; }

        // Your DbContext expects "PhoneNumber", but you have "Phone"
        [MaxLength(15)] // Your DbContext config expects MaxLength(15), not 20
        public string? PhoneNumber { get; set; } = string.Empty; // Changed from Phone to PhoneNumber

        [MaxLength(100)]
        public string? Email { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Address { get; set; } = string.Empty;

        // Your DbContext expects this as an enum, but you have it as string
        public Province? Province { get; set; } // Changed from string to enum

        [MaxLength(100)]
        public string? District { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Municipality { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? Ward { get; set; } = string.Empty;

        public string? EmergencyContact { get; set; } = string.Empty; // JSON serialized

        // Your DbContext expects these properties for POPIA compliance
        public bool ConsentDataSharing { get; set; } = false;
        public DateTime? ConsentTimestamp { get; set; }

        // Add missing properties that your DbContext configuration expects
        [MaxLength(100)]
        public DisabilityType PrimaryDisability { get; set; }

        public string? EncryptedPersonalData { get; set; } = string.Empty; // Your DbContext expects this

        // Worker assignment
        public Guid? AssignedWorkerId { get; set; }
        public virtual ApplicationUser? AssignedWorker { get; set; }

        // Navigation properties
        public virtual ICollection<DisabilityServices.Core.Entities.DisabilityProfile> DisabilityProfiles { get; set; } = new List<DisabilityServices.Core.Entities.DisabilityProfile>();
        public virtual ICollection<Case> Cases { get; set; } = new List<Case>();
        public virtual ICollection<Assessment> Assessments { get; set; } = new List<Assessment>();
        public virtual ICollection<DataPermission> DataPermissions { get; set; } = new List<DataPermission>();
        public virtual ICollection<Consent> Consents { get; set; } = new List<Consent>();
        public virtual ICollection<Visit> Visits { get; set; } = new List<Visit>();
        //[Timestamp]
        //public byte[] RowVersion { get; set; } = default!;
    }
}