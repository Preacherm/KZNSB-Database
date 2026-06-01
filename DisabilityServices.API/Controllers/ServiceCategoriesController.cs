using DisabilityServices.Application.DTOs;
using DisabilityServices.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DisabilityServices.API.Controllers
{
    [ApiController]
    [Route("api/service-categories")]
    [Authorize]
    public class ServiceCategoriesController : ControllerBase
    {
        private readonly IServiceCategoryService _serviceCategoryService;
        private readonly ILogger<ServiceCategoriesController> _logger;

        public ServiceCategoriesController(
            IServiceCategoryService serviceCategoryService,
            ILogger<ServiceCategoriesController> logger)
        {
            _serviceCategoryService = serviceCategoryService;
            _logger = logger;
        }

        /// <summary>
        /// Get all service categories
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(List<ServiceCategoryDto>), 200)]
        public async Task<ActionResult<List<ServiceCategoryDto>>> GetAllCategories()
        {
            var categories = await _serviceCategoryService.GetAllCategoriesAsync();
            return Ok(categories);
        }

        /// <summary>
        /// Get category by ID
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ServiceCategoryDto), 200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<ServiceCategoryDto>> GetCategory(Guid id)
        {
            var category = await _serviceCategoryService.GetCategoryByIdAsync(id);
            if (category == null)
                return NotFound();

            return Ok(category);
        }

        /// <summary>
        /// Get categories by parent category ID
        /// </summary>
        [HttpGet("parent/{parentId}")]
        [ProducesResponseType(typeof(List<ServiceCategoryDto>), 200)]
        public async Task<ActionResult<List<ServiceCategoryDto>>> GetCategoriesByParent(Guid parentId)
        {
            var categories = await _serviceCategoryService.GetCategoriesByParentAsync(parentId);
            return Ok(categories);
        }

        /// <summary>
        /// Get root categories (no parent)
        /// </summary>
        [HttpGet("parent/root")]
        [ProducesResponseType(typeof(List<ServiceCategoryDto>), 200)]
        public async Task<ActionResult<List<ServiceCategoryDto>>> GetRootCategories()
        {
            var categories = await _serviceCategoryService.GetCategoriesByParentAsync(null);
            return Ok(categories);
        }

        /// <summary>
        /// Get category hierarchy (tree structure)
        /// </summary>
        [HttpGet("hierarchy")]
        [ProducesResponseType(typeof(List<ServiceCategoryDto>), 200)]
        public async Task<ActionResult<List<ServiceCategoryDto>>> GetCategoryHierarchy()
        {
            var hierarchy = await _serviceCategoryService.GetCategoryHierarchyAsync();
            return Ok(hierarchy);
        }

        /// <summary>
        /// Get categories by service type ID
        /// </summary>
        [HttpGet("by-service-type/{serviceTypeId}")]
        [ProducesResponseType(typeof(List<ServiceCategoryDto>), 200)]
        public async Task<ActionResult<List<ServiceCategoryDto>>> GetCategoriesByServiceType(Guid serviceTypeId)
        {
            var categories = await _serviceCategoryService.GetCategoriesByServiceTypeAsync(serviceTypeId);
            return Ok(categories);
        }

        /// <summary>
        /// Create a new service category
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "SuperAdmin,OrganizationAdmin")]
        [ProducesResponseType(typeof(ServiceCategoryDto), 201)]
        [ProducesResponseType(400)]
        public async Task<ActionResult<ServiceCategoryDto>> CreateCategory(CreateServiceCategoryDto createDto)
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
            var category = await _serviceCategoryService.CreateCategoryAsync(createDto, userId);

            return CreatedAtAction(nameof(GetCategory), new { id = category.Id }, category);
        }

        /// <summary>
        /// Update an existing category
        /// </summary>
        [HttpPut("{id}")]
        [Authorize(Roles = "SuperAdmin,OrganizationAdmin")]
        [ProducesResponseType(typeof(ServiceCategoryDto), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<ServiceCategoryDto>> UpdateCategory(Guid id, UpdateServiceCategoryDto updateDto)
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
            var category = await _serviceCategoryService.UpdateCategoryAsync(id, updateDto, userId);

            return Ok(category);
        }

        /// <summary>
        /// Delete a category
        /// </summary>
        [HttpDelete("{id}")]
        [Authorize(Roles = "SuperAdmin,OrganizationAdmin")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> DeleteCategory(Guid id)
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
            var deleted = await _serviceCategoryService.DeleteCategoryAsync(id, userId);

            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}
