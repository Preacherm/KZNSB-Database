using DisabilityServices.Application.DTOs;
using DisabilityServices.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DisabilityServices.API.Controllers
{
    [ApiController]
    [Route("api/service-types")]
    [Authorize]
    public class ServiceTypesController : ControllerBase
    {
        private readonly IServiceTypeService _serviceTypeService;
        private readonly ILogger<ServiceTypesController> _logger;

        public ServiceTypesController(
            IServiceTypeService serviceTypeService,
            ILogger<ServiceTypesController> logger)
        {
            _serviceTypeService = serviceTypeService;
            _logger = logger;
        }

        [HttpGet]
        [ProducesResponseType(typeof(List<ServiceTypeDto>), 200)]
        public async Task<ActionResult<List<ServiceTypeDto>>> GetAllServiceTypes()
        {
            var serviceTypes = await _serviceTypeService.GetAllServiceTypesAsync();
            return Ok(serviceTypes);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ServiceTypeDto), 200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<ServiceTypeDto>> GetServiceType(Guid id)
        {
            var serviceType = await _serviceTypeService.GetServiceTypeByIdAsync(id);
            if (serviceType == null)
                return NotFound();

            return Ok(serviceType);
        }

        [HttpGet("{id}/categories")]
        [ProducesResponseType(typeof(List<ServiceCategoryDto>), 200)]
        public async Task<ActionResult<List<ServiceCategoryDto>>> GetCategoriesByServiceType(Guid id)
        {
            var categories = await _serviceTypeService.GetCategoriesByServiceTypeAsync(id);
            return Ok(categories);
        }

        [HttpPost]
        [Authorize(Roles = "SuperAdmin,OrganizationAdmin")]
        [ProducesResponseType(typeof(ServiceTypeDto), 201)]
        [ProducesResponseType(400)]
        public async Task<ActionResult<ServiceTypeDto>> CreateServiceType(CreateServiceTypeDto createDto)
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
            var serviceType = await _serviceTypeService.CreateServiceTypeAsync(createDto, userId);

            return CreatedAtAction(nameof(GetServiceType), new { id = serviceType.Id }, serviceType);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "SuperAdmin,OrganizationAdmin")]
        [ProducesResponseType(typeof(ServiceTypeDto), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<ServiceTypeDto>> UpdateServiceType(Guid id, UpdateServiceTypeDto updateDto)
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
            var serviceType = await _serviceTypeService.UpdateServiceTypeAsync(id, updateDto, userId);

            return Ok(serviceType);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "SuperAdmin,OrganizationAdmin")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> DeleteServiceType(Guid id)
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
            var deleted = await _serviceTypeService.DeleteServiceTypeAsync(id, userId);

            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}
