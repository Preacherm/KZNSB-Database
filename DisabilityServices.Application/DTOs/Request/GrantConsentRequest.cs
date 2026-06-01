using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DisabilityServices.Application.DTOs.Request
{
    public class GrantConsentRequest
    {
        [Required]
        public List<DataPermissionRequest> Permissions { get; set; } = new();
    }

    public class DataPermissionRequest
    {
        public Guid? OrganizationId { get; set; }
        public Guid? UserId { get; set; }

        [Required]
        public string PermissionType { get; set; } = string.Empty;

        [Required]
        public List<string> DataCategories { get; set; } = new();

        public DateTime? ExpiryDate { get; set; }
    }

    public class RevokeConsentRequest
    {
        [Required]
        public Guid ConsentId { get; set; }

        [Required]
        [MaxLength(500)]
        public string Reason { get; set; } = string.Empty;
    }
}
