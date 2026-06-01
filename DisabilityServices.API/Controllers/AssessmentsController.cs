using DisabilityServices.Application.DTOs;
using DisabilityServices.Application.Interfaces;
using DisabilityServices.Core.Models.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DisabilityServices.API.Controllers
{
    [ApiController]
    [Route("api/assessments")]
    [Authorize]
    public class AssessmentsController : ControllerBase
    {
        private readonly IAssessmentService _assessmentService;

        public AssessmentsController(IAssessmentService assessmentService)
        {
            _assessmentService = assessmentService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(PagedResult<AssessmentDto>), 200)]
        public async Task<ActionResult<PagedResult<AssessmentDto>>> SearchAssessments([FromQuery] AssessmentSearchDto searchDto)
        {
            var result = await _assessmentService.SearchAssessmentsAsync(searchDto);
            return Ok(result);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(AssessmentDto), 200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<AssessmentDto>> GetAssessment(Guid id)
        {
            var assessment = await _assessmentService.GetAssessmentByIdAsync(id);
            return assessment == null ? NotFound() : Ok(assessment);
        }

        [HttpPost]
        [ProducesResponseType(typeof(AssessmentDto), 201)]
        [ProducesResponseType(400)]
        public async Task<ActionResult<AssessmentDto>> CreateAssessment(CreateAssessmentDto createDto)
        {
            var userId = GetUserId();
            var assessment = await _assessmentService.CreateAssessmentAsync(createDto, userId);
            return CreatedAtAction(nameof(GetAssessment), new { id = assessment.Id }, assessment);
        }

        [HttpPut("{id}")]
        [ProducesResponseType(typeof(AssessmentDto), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<AssessmentDto>> UpdateAssessment(Guid id, UpdateAssessmentDto updateDto)
        {
            var userId = GetUserId();
            var assessment = await _assessmentService.UpdateAssessmentAsync(id, updateDto, userId);
            return Ok(assessment);
        }

        [HttpGet("case/{caseId}")]
        [ProducesResponseType(typeof(List<AssessmentDto>), 200)]
        public async Task<ActionResult<List<AssessmentDto>>> GetAssessmentsByCase(Guid caseId)
        {
            var assessments = await _assessmentService.GetAssessmentsByCaseAsync(caseId);
            return Ok(assessments);
        }

        [HttpGet("person/{personId}")]
        [ProducesResponseType(typeof(List<AssessmentDto>), 200)]
        public async Task<ActionResult<List<AssessmentDto>>> GetAssessmentsByPerson(Guid personId)
        {
            var assessments = await _assessmentService.GetAssessmentsByPersonAsync(personId);
            return Ok(assessments);
        }

        [HttpPost("{id}/cancel")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> CancelAssessment(Guid id, [FromBody] string reason)
        {
            var cancelled = await _assessmentService.CancelAssessmentAsync(id, GetUserId(), reason);
            return cancelled ? Ok() : NotFound();
        }

        [HttpPost("{id}/reschedule")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> RescheduleAssessment(Guid id, [FromBody] DateTime newDate)
        {
            var rescheduled = await _assessmentService.RescheduleAssessmentAsync(id, newDate, GetUserId());
            return rescheduled ? Ok() : NotFound();
        }

        private Guid GetUserId()
        {
            return Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
        }
    }
}
