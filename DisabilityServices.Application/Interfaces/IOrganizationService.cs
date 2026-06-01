using DisabilityServices.Application.DTOs;
using DisabilityServices.Core.Enums;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace DisabilityServices.Application.Interfaces
{
    public interface IOrganizationService
    {
        Task<IEnumerable<OrganizationDto>> GetAllOrganizationsAsync(CancellationToken cancellationToken = default);
        Task<OrganizationDto?> GetOrganizationByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<IEnumerable<OrganizationDto>> GetOrganizationsByTypeAsync(string type, CancellationToken cancellationToken = default);
        Task<IEnumerable<OrganizationDto>> GetOrganizationsByProvinceAsync(string province, CancellationToken cancellationToken = default);
        Task<OrganizationDto> CreateOrganizationAsync(CreateOrganizationRequest request, Guid currentUserId, CancellationToken cancellationToken = default);
        Task<OrganizationDto?> UpdateOrganizationAsync(Guid id, UpdateOrganizationRequest request, Guid currentUserId, CancellationToken cancellationToken = default);
        Task DeactivateOrganizationAsync(Guid id, CancellationToken cancellationToken = default);
    }

    public class CreateOrganizationRequest
    {
        [Required(ErrorMessage = "Organization name is required")]
        [StringLength(200, ErrorMessage = "Organization name cannot exceed 200 characters")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Organization type is required")]
        public string Type { get; set; } = string.Empty;

        [JsonPropertyName("province")]
        public string? Province { get; set; }

        [StringLength(100, ErrorMessage = "District name cannot exceed 100 characters")]
        public string? District { get; set; }

        [StringLength(100, ErrorMessage = "Municipality name cannot exceed 100 characters")]
        public string? Municipality { get; set; }

        [StringLength(50, ErrorMessage = "Registration number cannot exceed 50 characters")]
        public string? RegistrationNumber { get; set; }

        [Required(ErrorMessage = "Contact email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [StringLength(100, ErrorMessage = "Contact email cannot exceed 100 characters")]
        public string ContactEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "Contact phone is required")]
        [StringLength(15, ErrorMessage = "Contact phone cannot exceed 15 characters")]
        public string ContactPhone { get; set; } = string.Empty;

        // Helper method to convert string to enum
        public Province? GetProvinceEnum()
        {
            if (string.IsNullOrEmpty(Province))
                return null;

            if (Enum.TryParse<Province>(Province, true, out var result))
                return result;

            return null;
        }

        // Helper method to validate organization type
        public bool IsValidOrganizationType()
        {
            return Enum.TryParse<OrganizationType>(Type, true, out _);
        }

        // Helper method to get organization type enum
        public OrganizationType GetOrganizationTypeEnum()
        {
            if (Enum.TryParse<OrganizationType>(Type, true, out var result))
                return result;

            throw new ArgumentException($"Invalid organization type: {Type}");
        }
    }

    public class UpdateOrganizationRequest
    {
        [Required(ErrorMessage = "Organization name is required")]
        [StringLength(100, ErrorMessage = "Organization name cannot exceed 100 characters")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("province")]
        public string? Province { get; set; } // Changed to string for easier binding

        [StringLength(100, ErrorMessage = "District name cannot exceed 100 characters")]
        public string? District { get; set; }

        [StringLength(100, ErrorMessage = "Municipality name cannot exceed 100 characters")]
        public string? Municipality { get; set; }

        [StringLength(50, ErrorMessage = "Registration number cannot exceed 50 characters")]
        public string? RegistrationNumber { get; set; }

        public bool IsActive { get; set; } = true;

        // Helper method to convert string to enum
        public Province? GetProvinceEnum()
        {
            if (string.IsNullOrEmpty(Province))
                return null;

            if (Enum.TryParse<Province>(Province, true, out var result))
                return result;

            return null;
        }
    }
}