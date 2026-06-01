using AutoMapper;
using DisabilityServices.Application.DTOs;
using DisabilityServices.Application.Interfaces;
using DisabilityServices.Core.Entities;
using DisabilityServices.Core.Enums;
using DisabilityServices.Core.Interfaces.Repositories;
using DisabilityServices.Core.Interfaces.Services;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DisabilityServices.Application.Services
{
    public class OrganizationService : IOrganizationService
    {
        private readonly IOrganizationRepository _organizationRepository;
        private readonly IAuditService _auditService;
        private readonly IMapper _mapper;
        private readonly ILogger<OrganizationService> _logger;

        public OrganizationService(
            IOrganizationRepository organizationRepository,
            IAuditService auditService,
            IMapper mapper,
            ILogger<OrganizationService> logger)
        {
            _organizationRepository = organizationRepository;
            _auditService = auditService;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IEnumerable<OrganizationDto>> GetAllOrganizationsAsync(CancellationToken cancellationToken = default)
        {
            var organizations = await _organizationRepository.GetActiveOrganizationsAsync(cancellationToken);
            return _mapper.Map<IEnumerable<OrganizationDto>>(organizations);
        }

        public async Task<OrganizationDto?> GetOrganizationByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var organization = await _organizationRepository.GetByIdAsync(id, cancellationToken);
            if (organization == null)
                return null;

            return _mapper.Map<OrganizationDto>(organization);
        }

        public async Task<IEnumerable<OrganizationDto>> GetOrganizationsByTypeAsync(string type, CancellationToken cancellationToken = default)
        {
            if (!Enum.TryParse<OrganizationType>(type, true, out var organizationType))
                return Enumerable.Empty<OrganizationDto>();

            var organizations = await _organizationRepository.GetByTypeAsync(organizationType, cancellationToken);
            return _mapper.Map<IEnumerable<OrganizationDto>>(organizations);
        }

        public async Task<IEnumerable<OrganizationDto>> GetOrganizationsByProvinceAsync(string province, CancellationToken cancellationToken = default)
        {
            var organizations = await _organizationRepository.GetByProvinceAsync(province, cancellationToken);
            return _mapper.Map<IEnumerable<OrganizationDto>>(organizations);
        }

        public async Task<OrganizationDto> CreateOrganizationAsync(
            CreateOrganizationRequest request,
            Guid currentUserId,
            CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Creating new organization: {Name}", request.Name);

                // Validate organization type using helper method
                if (!request.IsValidOrganizationType())
                {
                    throw new ArgumentException($"Invalid organization type: {request.Type}");
                }

                var organizationType = request.GetOrganizationTypeEnum();
                var provinceEnum = request.GetProvinceEnum();

                // Check for duplicate registration number if provided
                if (!string.IsNullOrEmpty(request.RegistrationNumber))
                {
                    var existingOrg = await _organizationRepository.GetByRegistrationNumberAsync(request.RegistrationNumber, cancellationToken);
                    if (existingOrg != null)
                    {
                        throw new InvalidOperationException("An organization with this registration number already exists.");
                    }
                }

                var organization = new Organization
                {
                    // EXPLICITLY set ID
                    Id = Guid.NewGuid(),

                    // Basic information
                    Name = request.Name.Trim(),
                    OrganizationType = organizationType,
                    Province = provinceEnum,
                    District = request.District?.Trim(),
                    Municipality = request.Municipality?.Trim(),
                    RegistrationNumber = request.RegistrationNumber?.Trim(),

                    // Required contact fields
                    ContactEmail = request.ContactEmail.Trim(),
                    ContactPhone = request.ContactPhone.Trim(),

                    // EXPLICITLY set ALL audit fields (don't rely on BaseEntity)
                    IsActive = true,
                    IsDeleted = false,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    CreatedById = currentUserId
                };

                _logger.LogInformation("Organization prepared with explicit values: {@OrganizationInfo}", new
                {
                    organization.Id,
                    organization.Name,
                    organization.OrganizationType,
                    organization.Province,
                    organization.ContactEmail,
                    organization.ContactPhone,
                    organization.IsActive,
                    organization.IsDeleted,
                    organization.CreatedAt,
                    organization.UpdatedAt,
                    organization.CreatedById
                });

                // Repository handles SaveChanges
                var createdOrganization = await _organizationRepository.AddAsync(organization, cancellationToken);

                await _auditService.LogAsync(
                    "CREATE", "Organizations", createdOrganization.Id, currentUserId, null,
                    null, createdOrganization, null, null, cancellationToken);

                _logger.LogInformation("Organization created successfully: {OrganizationId}", createdOrganization.Id);

                return _mapper.Map<OrganizationDto>(createdOrganization);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating organization: {Name}", request.Name);
                throw;
            }
        }

        public async Task<OrganizationDto?> UpdateOrganizationAsync(
            Guid id,
            UpdateOrganizationRequest request,
            Guid currentUserId,
            CancellationToken cancellationToken = default)
        {
            var existingOrganization = await _organizationRepository.GetByIdAsync(id, cancellationToken);
            if (existingOrganization == null)
                return null;

            var oldValues = _mapper.Map<OrganizationDto>(existingOrganization);

            // Update properties
            existingOrganization.Name = request.Name.Trim();
            existingOrganization.Province = request.GetProvinceEnum(); // Use the helper method
            existingOrganization.District = request.District?.Trim();
            existingOrganization.Municipality = request.Municipality?.Trim();
            existingOrganization.RegistrationNumber = request.RegistrationNumber?.Trim();
            existingOrganization.IsActive = request.IsActive;
            existingOrganization.UpdatedById = currentUserId;

            var updatedOrganization = await _organizationRepository.UpdateAsync(existingOrganization, cancellationToken);

            await _auditService.LogAsync(
                "UPDATE", "Organizations", updatedOrganization.Id, currentUserId, null,
                oldValues, updatedOrganization, null, null, cancellationToken);

            _logger.LogInformation("Organization updated successfully: {OrganizationId}", updatedOrganization.Id);

            return _mapper.Map<OrganizationDto>(updatedOrganization);
        }

        public async Task DeactivateOrganizationAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var organization = await _organizationRepository.GetByIdAsync(id, cancellationToken);
            if (organization == null)
                return;

            organization.IsActive = false;
            await _organizationRepository.UpdateAsync(organization, cancellationToken);

            await _auditService.LogAsync(
                "DEACTIVATE", "Organizations", id, null, null,
                null, new { IsActive = false }, null, null, cancellationToken);

            _logger.LogInformation("Organization deactivated: {OrganizationId}", id);
        }
    }
}
