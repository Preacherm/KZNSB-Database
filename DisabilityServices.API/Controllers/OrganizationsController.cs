using DisabilityServices.Application.DTOs;
using DisabilityServices.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DisabilityServices.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class OrganizationsController : ControllerBase
    {
        private readonly IOrganizationService _organizationService;
        private readonly ILogger<OrganizationsController> _logger;

        public OrganizationsController(IOrganizationService organizationService, ILogger<OrganizationsController> logger)
        {
            _organizationService = organizationService;
            _logger = logger;
        }

        /// <summary>
        /// Get all organizations
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<OrganizationDto>), 200)]
        public async Task<ActionResult<IEnumerable<OrganizationDto>>> GetOrganizations(
            CancellationToken cancellationToken = default)
        {
            var organizations = await _organizationService.GetAllOrganizationsAsync(cancellationToken);
            return Ok(organizations);
        }

        /// <summary>
        /// Get organizations by type
        /// </summary>
        [HttpGet("by-type/{type}")]
        [ProducesResponseType(typeof(IEnumerable<OrganizationDto>), 200)]
        public async Task<ActionResult<IEnumerable<OrganizationDto>>> GetOrganizationsByType(
            string type,
            CancellationToken cancellationToken = default)
        {
            var organizations = await _organizationService.GetOrganizationsByTypeAsync(type, cancellationToken);
            return Ok(organizations);
        }

        /// <summary>
        /// Get organizations by province
        /// </summary>
        [HttpGet("by-province/{province}")]
        [ProducesResponseType(typeof(IEnumerable<OrganizationDto>), 200)]
        public async Task<ActionResult<IEnumerable<OrganizationDto>>> GetOrganizationsByProvince(
            string province,
            CancellationToken cancellationToken = default)
        {
            var organizations = await _organizationService.GetOrganizationsByProvinceAsync(province, cancellationToken);
            return Ok(organizations);
        }

        /// <summary>
        /// Get a specific organization by ID
        /// </summary>
        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(OrganizationDto), 200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<OrganizationDto>> GetOrganization(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            var organization = await _organizationService.GetOrganizationByIdAsync(id, cancellationToken);
            if (organization == null)
                return NotFound();

            return Ok(organization);
        }

        /// <summary>
        /// Create a new organization
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "SuperAdmin,OrganizationAdmin")]
        [ProducesResponseType(typeof(OrganizationDto), 201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        [ProducesResponseType(403)]
        [ProducesResponseType(409)]
        public async Task<ActionResult<OrganizationDto>> CreateOrganization(
            CreateOrganizationRequest request,
            CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Creating organization with name: {Name}", request.Name);

                var currentUserId = GetCurrentUserId();
                var organization = await _organizationService.CreateOrganizationAsync(request, currentUserId, cancellationToken);

                _logger.LogInformation("Organization created successfully with ID: {OrganizationId}", organization.Id);

                return CreatedAtAction(
                    nameof(GetOrganization),
                    new { id = organization.Id },
                    organization);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning("Invalid organization type provided: {Type}", request.Type);
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning("Organization creation failed: {Message}", ex.Message);
                return Conflict(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating organization");
                return StatusCode(500, new { message = "An error occurred while creating the organization" });
            }
        }

        /// <summary>
        /// Update an existing organization
        /// </summary>
        [HttpPut("{id:guid}")]
        [Authorize(Roles = "SuperAdmin,OrganizationAdmin")]
        [ProducesResponseType(typeof(OrganizationDto), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        [ProducesResponseType(403)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<OrganizationDto>> UpdateOrganization(
            Guid id,
            UpdateOrganizationRequest request,
            CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Updating organization with ID: {OrganizationId}", id);

                var currentUserId = GetCurrentUserId();
                var organization = await _organizationService.UpdateOrganizationAsync(id, request, currentUserId, cancellationToken);

                if (organization == null)
                {
                    _logger.LogWarning("Organization not found for update: {OrganizationId}", id);
                    return NotFound(new { message = "Organization not found" });
                }

                _logger.LogInformation("Organization updated successfully: {OrganizationId}", id);
                return Ok(organization);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating organization {OrganizationId}", id);
                return StatusCode(500, new { message = "An error occurred while updating the organization" });
            }
        }

        /// <summary>
        /// Deactivate an organization
        /// </summary>
        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "SuperAdmin")]
        [ProducesResponseType(204)]
        [ProducesResponseType(401)]
        [ProducesResponseType(403)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> DeactivateOrganization(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Deactivating organization with ID: {OrganizationId}", id);

                // Check if organization exists first
                var organization = await _organizationService.GetOrganizationByIdAsync(id, cancellationToken);
                if (organization == null)
                {
                    _logger.LogWarning("Organization not found for deactivation: {OrganizationId}", id);
                    return NotFound(new { message = "Organization not found" });
                }

                await _organizationService.DeactivateOrganizationAsync(id, cancellationToken);

                _logger.LogInformation("Organization deactivated successfully: {OrganizationId}", id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deactivating organization {OrganizationId}", id);
                return StatusCode(500, new { message = "An error occurred while deactivating the organization" });
            }
        }

        private Guid GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
            {
                throw new UnauthorizedAccessException("Invalid user ID in token");
            }
            return userId;
        }
    }
}