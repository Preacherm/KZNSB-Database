using DisabilityServices.Application.DTOs;
using DisabilityServices.Application.DTOs.Request;
using DisabilityServices.Application.Interfaces;
using DisabilityServices.Core.Interfaces.Services;
using DisabilityServices.Core.Models.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DisabilityServices.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CasesController : ControllerBase
    {
        private readonly ICaseService _caseService;
        private readonly ILogger<CasesController> _logger;

        public CasesController(ICaseService caseService, ILogger<CasesController> logger)
        {
            _caseService = caseService;
            _logger = logger;
        }

        /// <summary>
        /// Get cases for the current user
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(PagedResult<CaseDto>), 200)]
        public async Task<ActionResult<PagedResult<CaseDto>>> GetCases(
            [FromQuery] CaseSearchRequest request,
            CancellationToken cancellationToken = default)
        {
            var currentUserId = GetCurrentUserId();
            var cases = await _caseService.GetCasesForUserAsync(currentUserId, request, cancellationToken);
            return Ok(cases);
        }

        /// <summary>
        /// Get a specific case by ID
        /// </summary>
        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(CaseDto), 200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<CaseDto>> GetCase(Guid id, CancellationToken cancellationToken = default)
        {
            var caseDto = await _caseService.GetCaseByIdAsync(id, cancellationToken);
            if (caseDto == null)
                return NotFound();

            return Ok(caseDto);
        }

        /// <summary>
        /// Create a new case
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(CaseDto), 201)]
        [ProducesResponseType(400)]
        public async Task<ActionResult<CaseDto>> CreateCase(
            CreateCaseRequest request,
            CancellationToken cancellationToken = default)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var currentUserId = GetCurrentUserId();
                var caseDto = await _caseService.CreateCaseAsync(request, currentUserId, cancellationToken);

                _logger.LogInformation("Case created: {CaseId} by {UserId}", caseDto.Id, currentUserId);

                return CreatedAtAction(nameof(GetCase), new { id = caseDto.Id }, caseDto);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        /// <summary>
        /// Update an existing case
        /// </summary>
        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(CaseDto), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<CaseDto>> UpdateCase(
            Guid id,
            UpdateCaseRequest request,
            CancellationToken cancellationToken = default)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var currentUserId = GetCurrentUserId();
            var caseDto = await _caseService.UpdateCaseAsync(id, request, currentUserId, cancellationToken);

            if (caseDto == null)
                return NotFound();

            return Ok(caseDto);
        }

        /// <summary>
        /// Create a service referral for a case
        /// </summary>
        [HttpPost("{caseId:guid}/referrals")]
        [ProducesResponseType(typeof(ServiceReferralDto), 201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<ServiceReferralDto>> CreateReferral(
            Guid caseId,
            CreateServiceReferralRequest request,
            CancellationToken cancellationToken = default)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var currentUserId = GetCurrentUserId();
            var referral = await _caseService.CreateReferralAsync(caseId, request, currentUserId, cancellationToken);

            return CreatedAtAction(nameof(GetCase), new { id = caseId }, referral);
        }

        /// <summary>
        /// Close a case
        /// </summary>
        [HttpPost("{id:guid}/close")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> CloseCase(
            Guid id,
            [FromBody] CloseCaseRequest request,
            CancellationToken cancellationToken = default)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var currentUserId = GetCurrentUserId();
            try
            {
                await _caseService.CloseCaseAsync(id, request.Reason, currentUserId, cancellationToken);
            }
            catch (ArgumentException ex)
            {
                return NotFound(new { Message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }

            return Ok(new { Message = "Case closed successfully" });
        }

        /// <summary>
        /// Reopen a closed case
        /// </summary>
        [HttpPost("{id:guid}/reopen")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> ReopenCase(
            Guid id,
            [FromBody] ReopenCaseRequest request,
            CancellationToken cancellationToken = default)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var currentUserId = GetCurrentUserId();
            try
            {
                await _caseService.ReopenCaseAsync(id, request.Reason, currentUserId, cancellationToken);
            }
            catch (ArgumentException ex)
            {
                return NotFound(new { Message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }

            return Ok(new { Message = "Case reopened successfully" });
        }

        /// <summary>
        /// Get dashboard statistics (client count, case counts) scoped by user role
        /// </summary>
        [HttpGet("dashboard-stats")]
        [ProducesResponseType(typeof(DashboardStatsDto), 200)]
        public async Task<ActionResult<DashboardStatsDto>> GetDashboardStats(
            CancellationToken cancellationToken = default)
        {
            var userId = GetCurrentUserId();
            var userRole = User.FindFirst(ClaimTypes.Role)?.Value ?? "";

            Guid? organizationId = null;
            var orgClaim = User.FindFirst("OrganizationId")?.Value;
            if (!string.IsNullOrEmpty(orgClaim) && Guid.TryParse(orgClaim, out var orgId))
            {
                organizationId = orgId;
            }

            var stats = await _caseService.GetDashboardStatsAsync(userId, userRole, organizationId, cancellationToken);
            return Ok(stats);
        }

        /// <summary>
        /// Get overdue cases
        /// </summary>
        [HttpGet("overdue")]
        [Authorize(Roles = "SuperAdmin,OrganizationAdmin,SocialWorker")]
        [ProducesResponseType(typeof(IEnumerable<CaseDto>), 200)]
        public async Task<ActionResult<IEnumerable<CaseDto>>> GetOverdueCases(
            [FromQuery] int daysSinceUpdate = 30,
            CancellationToken cancellationToken = default)
        {
            var overdueCases = await _caseService.GetOverdueCasesAsync(daysSinceUpdate, cancellationToken);
            return Ok(overdueCases);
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

    public class CloseCaseRequest
    {
        public string Reason { get; set; } = string.Empty;
    }

    public class ReopenCaseRequest
    {
        public string Reason { get; set; } = string.Empty;
    }
}
