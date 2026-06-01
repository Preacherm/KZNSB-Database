using DisabilityServices.Application.DTOs;
using DisabilityServices.Application.Interfaces;
using DisabilityServices.Core.Models.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DisabilityServices.API.Controllers
{
    [ApiController]
    [Route("api/case-notes")]
    [Authorize]
    public class CaseNotesController : ControllerBase
    {
        private readonly ICaseNoteService _caseNoteService;
        private readonly ILogger<CaseNotesController> _logger;

        public CaseNotesController(ICaseNoteService caseNoteService, ILogger<CaseNotesController> logger)
        {
            _caseNoteService = caseNoteService;
            _logger = logger;
        }

        /// <summary>
        /// Search case notes with filters
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(PagedResult<CaseNoteDto>), 200)]
        public async Task<ActionResult<PagedResult<CaseNoteDto>>> SearchCaseNotes([FromQuery] CaseNoteSearchDto searchDto)
        {
            var result = await _caseNoteService.SearchCaseNotesAsync(searchDto);
            return Ok(result);
        }

        /// <summary>
        /// Get case note by ID
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(CaseNoteDto), 200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<CaseNoteDto>> GetCaseNote(Guid id)
        {
            var caseNote = await _caseNoteService.GetCaseNoteByIdAsync(id);
            if (caseNote == null)
                return NotFound();

            return Ok(caseNote);
        }

        /// <summary>
        /// Create a new case note
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(CaseNoteDto), 201)]
        [ProducesResponseType(400)]
        public async Task<ActionResult<CaseNoteDto>> CreateCaseNote(CreateCaseNoteDto createDto)
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
            var caseNote = await _caseNoteService.CreateCaseNoteAsync(createDto, userId);

            return CreatedAtAction(nameof(GetCaseNote), new { id = caseNote.Id }, caseNote);
        }

        /// <summary>
        /// Update a case note
        /// </summary>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(CaseNoteDto), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<CaseNoteDto>> UpdateCaseNote(Guid id, UpdateCaseNoteDto updateDto)
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
            var caseNote = await _caseNoteService.UpdateCaseNoteAsync(id, updateDto, userId);

            return Ok(caseNote);
        }

        /// <summary>
        /// Delete a case note
        /// </summary>
        [HttpDelete("{id}")]
        [Authorize(Roles = "SuperAdmin,OrganizationAdmin,Supervisor,SocialWorker,CaseManager")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> DeleteCaseNote(Guid id)
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
            var deleted = await _caseNoteService.DeleteCaseNoteAsync(id, userId);

            if (!deleted)
                return NotFound();

            return NoContent();
        }

        /// <summary>
        /// Get case notes for a specific case
        /// </summary>
        [HttpGet("case/{caseId}")]
        [ProducesResponseType(typeof(List<CaseNoteDto>), 200)]
        public async Task<ActionResult<List<CaseNoteDto>>> GetCaseNotesByCase(Guid caseId)
        {
            var caseNotes = await _caseNoteService.GetCaseNotesByCaseAsync(caseId);
            return Ok(caseNotes);
        }

        /// <summary>
        /// Approve a case note
        /// </summary>
        [HttpPost("{id}/approve")]
        [Authorize(Roles = "SuperAdmin,OrganizationAdmin,Supervisor,SocialWorker")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> ApproveCaseNote(Guid id)
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
            var approved = await _caseNoteService.ApproveCaseNoteAsync(id, userId);

            if (!approved)
                return NotFound();

            return Ok();
        }

        /// <summary>
        /// Reject a case note
        /// </summary>
        [HttpPost("{id}/reject")]
        [Authorize(Roles = "SuperAdmin,OrganizationAdmin,Supervisor,SocialWorker")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> RejectCaseNote(Guid id, [FromBody] string reason)
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
            var rejected = await _caseNoteService.RejectCaseNoteAsync(id, userId, reason);

            if (!rejected)
                return NotFound();

            return Ok();
        }

        /// <summary>
        /// Get pending approvals
        /// </summary>
        [HttpGet("pending-approvals")]
        [Authorize(Roles = "SuperAdmin,OrganizationAdmin,Supervisor,SocialWorker")]
        [ProducesResponseType(typeof(List<CaseNoteDto>), 200)]
        public async Task<ActionResult<List<CaseNoteDto>>> GetPendingApprovals()
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
            var pendingNotes = await _caseNoteService.GetPendingApprovalsAsync(userId);
            return Ok(pendingNotes);
        }

        /// <summary>
        /// Get overdue follow-ups
        /// </summary>
        [HttpGet("overdue-followups")]
        [ProducesResponseType(typeof(List<CaseNoteDto>), 200)]
        public async Task<ActionResult<List<CaseNoteDto>>> GetOverdueFollowUps()
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
            var overdueNotes = await _caseNoteService.GetOverdueFollowUpsAsync(userId);
            return Ok(overdueNotes);
        }

        /// <summary>
        /// Complete a follow-up
        /// </summary>
        [HttpPost("{id}/complete-followup")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> CompleteFollowUp(Guid id)
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
            var completed = await _caseNoteService.CompleteFollowUpAsync(id, userId);

            if (!completed)
                return NotFound();

            return Ok();
        }

        // Comment endpoints
        /// <summary>
        /// Add a comment to a case note
        /// </summary>
        [HttpPost("{caseNoteId}/comments")]
        [ProducesResponseType(typeof(CaseNoteCommentDto), 201)]
        public async Task<ActionResult<CaseNoteCommentDto>> AddComment(Guid caseNoteId, CreateCaseNoteCommentDto createDto)
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
            var comment = await _caseNoteService.AddCommentAsync(caseNoteId, createDto, userId);

            return Created("", comment);
        }

        /// <summary>
        /// Update a comment
        /// </summary>
        [HttpPut("comments/{commentId}")]
        [ProducesResponseType(typeof(CaseNoteCommentDto), 200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<CaseNoteCommentDto>> UpdateComment(Guid commentId, UpdateCaseNoteCommentDto updateDto)
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
            var comment = await _caseNoteService.UpdateCommentAsync(commentId, updateDto, userId);

            return Ok(comment);
        }

        /// <summary>
        /// Delete a comment
        /// </summary>
        [HttpDelete("comments/{commentId}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> DeleteComment(Guid commentId)
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
            var deleted = await _caseNoteService.DeleteCommentAsync(commentId, userId);

            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}
