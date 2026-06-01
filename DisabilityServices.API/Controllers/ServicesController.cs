using DisabilityServices.Application.DTOs;
using DisabilityServices.Application.Interfaces;
using DisabilityServices.Core.Enums;
using DisabilityServices.Core.Models.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DisabilityServices.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ServicesController : ControllerBase
    {
        private readonly IServiceService _serviceService;
        private readonly ILogger<ServicesController> _logger;

        public ServicesController(IServiceService serviceService, ILogger<ServicesController> logger)
        {
            _serviceService = serviceService;
            _logger = logger;
        }

        /// <summary>
        /// Search for services with filters
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(PagedResult<ServiceDto>), 200)]
        public async Task<ActionResult<PagedResult<ServiceDto>>> SearchServices([FromQuery] ServiceSearchDto searchDto)
        {
            var result = await _serviceService.SearchServicesAsync(searchDto);
            return Ok(result);
        }

        /// <summary>
        /// Get service by ID
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ServiceDto), 200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<ServiceDto>> GetService(Guid id)
        {
            var service = await _serviceService.GetServiceByIdAsync(id);
            if (service == null)
                return NotFound();

            return Ok(service);
        }

        /// <summary>
        /// Create a new service
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin,OrganizationAdmin,ServiceCoordinator")]
        [ProducesResponseType(typeof(ServiceDto), 201)]
        [ProducesResponseType(400)]
        public async Task<ActionResult<ServiceDto>> CreateService(CreateServiceDto createDto)
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
            var service = await _serviceService.CreateServiceAsync(createDto, userId);

            return CreatedAtAction(nameof(GetService), new { id = service.Id }, service);
        }

        /// <summary>
        /// Update an existing service
        /// </summary>
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,OrganizationAdmin,ServiceCoordinator")]
        [ProducesResponseType(typeof(ServiceDto), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<ServiceDto>> UpdateService(Guid id, UpdateServiceDto updateDto)
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
            var service = await _serviceService.UpdateServiceAsync(id, updateDto, userId);

            return Ok(service);
        }

        /// <summary>
        /// Delete a service
        /// </summary>
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,OrganizationAdmin")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> DeleteService(Guid id)
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
            var deleted = await _serviceService.DeleteServiceAsync(id, userId);

            if (!deleted)
                return NotFound();

            return NoContent();
        }

        /// <summary>
        /// Get services by organization
        /// </summary>
        [HttpGet("organization/{organizationId}")]
        [ProducesResponseType(typeof(List<ServiceDto>), 200)]
        public async Task<ActionResult<List<ServiceDto>>> GetServicesByOrganization(Guid organizationId)
        {
            var services = await _serviceService.GetServicesByOrganizationAsync(organizationId);
            return Ok(services);
        }

        /// <summary>
        /// Get available services for a person
        /// </summary>
        [HttpGet("available/{personId}")]
        [ProducesResponseType(typeof(List<ServiceDto>), 200)]
        public async Task<ActionResult<List<ServiceDto>>> GetAvailableServices(Guid personId)
        {
            var services = await _serviceService.GetAvailableServicesAsync(personId);
            return Ok(services);
        }

        /// <summary>
        /// Update service waiting list count
        /// </summary>
        [HttpPatch("{id}/waiting-list")]
        [Authorize(Roles = "Admin,OrganizationAdmin,ServiceCoordinator")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> UpdateWaitingList(Guid id, [FromBody] int newCount)
        {
            var updated = await _serviceService.UpdateWaitingListAsync(id, newCount);

            if (!updated)
                return NotFound();

            return Ok();
        }
    }
}