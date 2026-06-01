using DisabilityServices.Core.Enums;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DisabilityServices.Core.Entities
{
    public class ApplicationUser : IdentityUser<Guid>
    {
        [Required]
        [MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string LastName { get; set; } = string.Empty;

        [MaxLength(13)]
        public string? IdNumber { get; set; }

        public DateTime? DateOfBirth { get; set; }

        public Gender? Gender { get; set; }

        public Guid? OrganizationId { get; set; }
        public UserRole Role { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime? LastLogin { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual Organization? Organization { get; set; }
        public virtual ICollection<Case> AssignedCases { get; set; } = new List<Case>();
        public virtual ICollection<Person> AssignedPersons { get; set; } = new List<Person>();
        public virtual ICollection<Organization> CreatedOrganizations { get; set; } = new List<Organization>();
        public virtual ICollection<Organization> UpdatedOrganizations { get; set; } = new List<Organization>();
    }
}
