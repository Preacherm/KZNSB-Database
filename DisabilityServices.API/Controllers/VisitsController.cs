using DisabilityServices.Application.DTOs;
using DisabilityServices.Application.Interfaces;
using DisabilityServices.Core.Models.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DisabilityServices.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class VisitsController : ControllerBase
    {
        private readonly IVisitService _visitService;
        private readonly ILogger<VisitsController> _logger;

        public VisitsController(IVisitService visitService, ILogger<VisitsController> logger)
        {
            _visitService = visitService;
            _logger = logger;
        }

        /// <summary>
        /// Quick create a visit — the simplified "one form" flow.
        /// Auto-creates Person (if new), Case, ServiceReferral, and Visit.
        /// </summary>
        [HttpPost("quick-create")]
        [ProducesResponseType(typeof(QuickVisitResultDto), 201)]
        [ProducesResponseType(400)]
        public async Task<ActionResult<QuickVisitResultDto>> QuickCreate(
            QuickVisitRequest request,
            CancellationToken cancellationToken = default)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var currentUserId = GetCurrentUserId();
                var result = await _visitService.QuickCreateAsync(request, currentUserId, cancellationToken);

                _logger.LogInformation("Quick visit created: {VisitId} by {UserId}", result.Visit.Id, currentUserId);

                return CreatedAtAction(nameof(GetVisit), new { id = result.Visit.Id }, result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Search visits with filtering and pagination
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(PagedResult<VisitSummaryDto>), 200)]
        public async Task<ActionResult<PagedResult<VisitSummaryDto>>> SearchVisits(
            [FromQuery] VisitSearchRequest request,
            CancellationToken cancellationToken = default)
        {
            var currentUserId = GetCurrentUserId();
            var visits = await _visitService.SearchVisitsAsync(request, currentUserId, cancellationToken);
            return Ok(visits);
        }

        /// <summary>
        /// Get a specific visit by ID
        /// </summary>
        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(VisitDto), 200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<VisitDto>> GetVisit(Guid id, CancellationToken cancellationToken = default)
        {
            var visit = await _visitService.GetByIdAsync(id, cancellationToken);
            if (visit == null)
                return NotFound();
            return Ok(visit);
        }

        /// <summary>
        /// Get today's visits for the current user
        /// </summary>
        [HttpGet("today")]
        [ProducesResponseType(typeof(IEnumerable<VisitSummaryDto>), 200)]
        public async Task<ActionResult<IEnumerable<VisitSummaryDto>>> GetTodaysVisits(
            CancellationToken cancellationToken = default)
        {
            var currentUserId = GetCurrentUserId();
            var visits = await _visitService.GetTodaysVisitsAsync(currentUserId, cancellationToken);
            return Ok(visits);
        }

        /// <summary>
        /// Get all visits for a specific person (client timeline)
        /// </summary>
        [HttpGet("person/{personId:guid}")]
        [ProducesResponseType(typeof(IEnumerable<VisitSummaryDto>), 200)]
        public async Task<ActionResult<IEnumerable<VisitSummaryDto>>> GetPersonVisits(
            Guid personId,
            CancellationToken cancellationToken = default)
        {
            var visits = await _visitService.GetByPersonIdAsync(personId, cancellationToken);
            return Ok(visits);
        }

        /// <summary>
        /// Update an existing visit
        /// </summary>
        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(VisitDto), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<VisitDto>> UpdateVisit(
            Guid id,
            UpdateVisitRequest request,
            CancellationToken cancellationToken = default)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var currentUserId = GetCurrentUserId();
            var visit = await _visitService.UpdateAsync(id, request, currentUserId, cancellationToken);

            if (visit == null)
                return NotFound();

            return Ok(visit);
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
