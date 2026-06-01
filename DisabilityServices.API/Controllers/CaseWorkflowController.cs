using DisabilityServices.Application.DTOs;
using DisabilityServices.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DisabilityServices.API.Controllers
{
    [ApiController]
    [Authorize]
    public class CaseWorkflowController : ControllerBase
    {
        private readonly ICaseWorkflowService _caseWorkflowService;

        public CaseWorkflowController(ICaseWorkflowService caseWorkflowService)
        {
            _caseWorkflowService = caseWorkflowService;
        }

        [HttpPost("api/cases/{caseId:guid}/actions")]
        [ProducesResponseType(typeof(CaseActivityDto), 201)]
        public async Task<ActionResult<CaseActivityDto>> AddCaseAction(
            Guid caseId,
            CreateCaseActionDto request,
            CancellationToken cancellationToken)
        {
            var result = await _caseWorkflowService.AddCaseActionAsync(
                caseId,
                request,
                GetCurrentUserId(),
                cancellationToken);

            return CreatedAtAction(
                nameof(CaseActivitiesController.GetCaseActivity),
                "CaseActivities",
                new { id = result.Id },
                result);
        }

        [HttpPost("api/cases/{caseId:guid}/internal-referrals")]
        [ProducesResponseType(typeof(InternalCaseReferralDto), 201)]
        public async Task<ActionResult<InternalCaseReferralDto>> CreateInternalReferral(
            Guid caseId,
            CreateInternalCaseReferralDto request,
            CancellationToken cancellationToken)
        {
            var result = await _caseWorkflowService.CreateInternalReferralAsync(
                caseId,
                request,
                GetCurrentUserId(),
                cancellationToken);

            return CreatedAtAction(nameof(GetCaseInternalReferrals), new { caseId }, result);
        }

        [HttpGet("api/cases/{caseId:guid}/internal-referrals")]
        [ProducesResponseType(typeof(IEnumerable<InternalCaseReferralDto>), 200)]
        public async Task<ActionResult<IEnumerable<InternalCaseReferralDto>>> GetCaseInternalReferrals(
            Guid caseId,
            CancellationToken cancellationToken)
        {
            var result = await _caseWorkflowService.GetCaseInternalReferralsAsync(caseId, cancellationToken);
            return Ok(result);
        }

        [HttpGet("api/cases/{caseId:guid}/participants")]
        [ProducesResponseType(typeof(IEnumerable<CaseParticipantDto>), 200)]
        public async Task<ActionResult<IEnumerable<CaseParticipantDto>>> GetCaseParticipants(
            Guid caseId,
            CancellationToken cancellationToken)
        {
            var result = await _caseWorkflowService.GetCaseParticipantsAsync(caseId, cancellationToken);
            return Ok(result);
        }

        [HttpGet("api/internal-referrals/my")]
        [ProducesResponseType(typeof(IEnumerable<InternalCaseReferralDto>), 200)]
        public async Task<ActionResult<IEnumerable<InternalCaseReferralDto>>> GetMyInternalReferrals(
            CancellationToken cancellationToken)
        {
            var result = await _caseWorkflowService.GetMyInternalReferralsAsync(GetCurrentUserId(), cancellationToken);
            return Ok(result);
        }

        [HttpPut("api/internal-referrals/{id:guid}/status")]
        [ProducesResponseType(typeof(InternalCaseReferralDto), 200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<InternalCaseReferralDto>> UpdateInternalReferralStatus(
            Guid id,
            UpdateInternalReferralStatusDto request,
            CancellationToken cancellationToken)
        {
            var result = await _caseWorkflowService.UpdateInternalReferralStatusAsync(
                id,
                request,
                GetCurrentUserId(),
                cancellationToken);

            return result == null ? NotFound() : Ok(result);
        }

        [HttpPost("api/internal-referrals/{id:guid}/complete")]
        [ProducesResponseType(typeof(InternalCaseReferralDto), 200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<InternalCaseReferralDto>> CompleteInternalReferral(
            Guid id,
            CompleteInternalCaseReferralDto request,
            CancellationToken cancellationToken)
        {
            var result = await _caseWorkflowService.CompleteInternalReferralAsync(
                id,
                request,
                GetCurrentUserId(),
                cancellationToken);

            return result == null ? NotFound() : Ok(result);
        }

        [HttpPost("api/internal-referrals/{id:guid}/refer-on")]
        [ProducesResponseType(typeof(InternalCaseReferralDto), 201)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<InternalCaseReferralDto>> ReferOn(
            Guid id,
            CreateInternalCaseReferralDto request,
            CancellationToken cancellationToken)
        {
            var existing = (await _caseWorkflowService.GetMyInternalReferralsAsync(GetCurrentUserId(), cancellationToken))
                .FirstOrDefault(r => r.Id == id);

            if (existing == null)
                return NotFound();

            request.ParentReferralId = id;
            var result = await _caseWorkflowService.CreateInternalReferralAsync(
                existing.CaseId,
                request,
                GetCurrentUserId(),
                cancellationToken);

            await _caseWorkflowService.UpdateInternalReferralStatusAsync(
                id,
                new UpdateInternalReferralStatusDto { Status = Core.Enums.InternalReferralStatus.ReferredOn },
                GetCurrentUserId(),
                cancellationToken);

            return CreatedAtAction(nameof(GetCaseInternalReferrals), new { caseId = existing.CaseId }, result);
        }

        [HttpGet("api/notifications")]
        [ProducesResponseType(typeof(IEnumerable<UserNotificationDto>), 200)]
        public async Task<ActionResult<IEnumerable<UserNotificationDto>>> GetNotifications(
            [FromQuery] bool unreadOnly = false,
            CancellationToken cancellationToken = default)
        {
            var result = await _caseWorkflowService.GetNotificationsAsync(
                GetCurrentUserId(),
                unreadOnly,
                cancellationToken);

            return Ok(result);
        }

        [HttpPost("api/notifications/{id:guid}/read")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> MarkNotificationRead(Guid id, CancellationToken cancellationToken)
        {
            var updated = await _caseWorkflowService.MarkNotificationReadAsync(
                id,
                GetCurrentUserId(),
                cancellationToken);

            return updated ? NoContent() : NotFound();
        }

        private Guid GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
                throw new UnauthorizedAccessException("Invalid user ID in token");

            return userId;
        }
    }
}
