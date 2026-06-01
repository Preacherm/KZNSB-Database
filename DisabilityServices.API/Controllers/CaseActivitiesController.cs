using DisabilityServices.Application.DTOs;
using DisabilityServices.Application.Interfaces;
using DisabilityServices.Core.Models.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DisabilityServices.API.Controllers
{
    [ApiController]
    [Route("api/case-activities")]
    [Authorize]
    public class CaseActivitiesController : ControllerBase
    {
        private readonly ICaseActivityService _activityService;
        private readonly ILogger<CaseActivitiesController> _logger;

        public CaseActivitiesController(ICaseActivityService activityService, ILogger<CaseActivitiesController> logger)
        {
            _activityService = activityService;
            _logger = logger;
        }

        /// <summary>
        /// Search case activities with filters
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(PagedResult<CaseActivityDto>), 200)]
        public async Task<ActionResult<PagedResult<CaseActivityDto>>> SearchCaseActivities([FromQuery] CaseActivitySearchDto searchDto)
        {
            var result = await _activityService.SearchCaseActivitiesAsync(searchDto);
            return Ok(result);
        }

        /// <summary>
        /// Get case activity by ID
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(CaseActivityDto), 200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<CaseActivityDto>> GetCaseActivity(Guid id)
        {
            var activity = await _activityService.GetCaseActivityByIdAsync(id);
            if (activity == null)
                return NotFound();

            return Ok(activity);
        }

        /// <summary>
        /// Create a new case activity
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(CaseActivityDto), 201)]
        [ProducesResponseType(400)]
        public async Task<ActionResult<CaseActivityDto>> CreateCaseActivity(CreateCaseActivityDto createDto)
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
            var activity = await _activityService.CreateCaseActivityAsync(createDto, userId);

            return CreatedAtAction(nameof(GetCaseActivity), new { id = activity.Id }, activity);
        }

        /// <summary>
        /// Update a case activity
        /// </summary>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(CaseActivityDto), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<CaseActivityDto>> UpdateCaseActivity(Guid id, UpdateCaseActivityDto updateDto)
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
            var activity = await _activityService.UpdateCaseActivityAsync(id, updateDto, userId);

            return Ok(activity);
        }

        /// <summary>
        /// Delete a case activity
        /// </summary>
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,SocialWorker")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> DeleteCaseActivity(Guid id)
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
            var deleted = await _activityService.DeleteCaseActivityAsync(id, userId);

            if (!deleted)
                return NotFound();

            return NoContent();
        }

        /// <summary>
        /// Get activities for a specific case
        /// </summary>
        [HttpGet("case/{caseId}")]
        [ProducesResponseType(typeof(List<CaseActivityDto>), 200)]
        public async Task<ActionResult<List<CaseActivityDto>>> GetActivitiesByCase(Guid caseId)
        {
            var activities = await _activityService.GetActivitiesByCaseAsync(caseId);
            return Ok(activities);
        }

        /// <summary>
        /// Get upcoming activities
        /// </summary>
        [HttpGet("upcoming")]
        [ProducesResponseType(typeof(List<CaseActivityDto>), 200)]
        public async Task<ActionResult<List<CaseActivityDto>>> GetUpcomingActivities()
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
            var activities = await _activityService.GetUpcomingActivitiesAsync(userId);
            return Ok(activities);
        }

        /// <summary>
        /// Get overdue activities
        /// </summary>
        [HttpGet("overdue")]
        [ProducesResponseType(typeof(List<CaseActivityDto>), 200)]
        public async Task<ActionResult<List<CaseActivityDto>>> GetOverdueActivities()
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
            var activities = await _activityService.GetOverdueActivitiesAsync(userId);
            return Ok(activities);
        }

        /// <summary>
        /// Complete an activity
        /// </summary>
        [HttpPost("{id}/complete")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> CompleteActivity(Guid id, [FromBody] string outcome)
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
            var completed = await _activityService.CompleteActivityAsync(id, outcome, userId);

            if (!completed)
                return NotFound();

            return Ok();
        }

        /// <summary>
        /// Get documentation summary for a case
        /// </summary>
        [HttpGet("case/{caseId}/summary")]
        [ProducesResponseType(typeof(CaseDocumentationSummaryDto), 200)]
        public async Task<ActionResult<CaseDocumentationSummaryDto>> GetDocumentationSummary(Guid caseId)
        {
            var summary = await _activityService.GetDocumentationSummaryAsync(caseId);
            return Ok(summary);
        }
    }
}