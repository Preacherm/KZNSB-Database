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
    [Route("api/service-referrals")]
    [Authorize]
    public class ServiceReferralsController : ControllerBase
    {
        private readonly IServiceReferralService _referralService;
        private readonly ILogger<ServiceReferralsController> _logger;

        public ServiceReferralsController(
            IServiceReferralService referralService,
            ILogger<ServiceReferralsController> logger)
        {
            _referralService = referralService;
            _logger = logger;
        }

        /// <summary>
        /// Search for service referrals with filters
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(PagedResult<ServiceReferralDto>), 200)]
        public async Task<ActionResult<PagedResult<ServiceReferralDto>>> SearchReferrals([FromQuery] ServiceReferralSearchDto searchDto)
        {
            var result = await _referralService.SearchReferralsAsync(searchDto);
            return Ok(result);
        }

        /// <summary>
        /// Get service referral by ID
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ServiceReferralDto), 200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<ServiceReferralDto>> GetReferral(Guid id)
        {
            var referral = await _referralService.GetReferralByIdAsync(id);
            if (referral == null)
                return NotFound();

            return Ok(referral);
        }

        /// <summary>
        /// Create a new service referral
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin,OrganizationAdmin,SocialWorker,ServiceCoordinator")]
        [ProducesResponseType(typeof(ServiceReferralDto), 201)]
        [ProducesResponseType(400)]
        public async Task<ActionResult<ServiceReferralDto>> CreateReferral(CreateServiceReferralDto createDto)
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
            var referral = await _referralService.CreateReferralAsync(createDto, userId);

            return CreatedAtAction(nameof(GetReferral), new { id = referral.Id }, referral);
        }

        /// <summary>
        /// Update a service referral
        /// </summary>
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,OrganizationAdmin,SocialWorker,ServiceCoordinator")]
        [ProducesResponseType(typeof(ServiceReferralDto), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<ServiceReferralDto>> UpdateReferral(Guid id, UpdateServiceReferralDto updateDto)
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
            var referral = await _referralService.UpdateReferralAsync(id, updateDto, userId);

            return Ok(referral);
        }

        /// <summary>
        /// Cancel a service referral
        /// </summary>
        [HttpPost("{id}/cancel")]
        [Authorize(Roles = "Admin,OrganizationAdmin,SocialWorker,ServiceCoordinator")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> CancelReferral(Guid id, [FromBody] CancelServiceReferralDto request)
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
            var cancelled = await _referralService.CancelReferralAsync(id, userId, request.Reason);

            if (!cancelled)
                return NotFound();

            return Ok();
        }

        /// <summary>
        /// Get referrals for a specific case
        /// </summary>
        [HttpGet("case/{caseId}")]
        [ProducesResponseType(typeof(List<ServiceReferralDto>), 200)]
        public async Task<ActionResult<List<ServiceReferralDto>>> GetReferralsByCase(Guid caseId)
        {
            var referrals = await _referralService.GetReferralsByCaseAsync(caseId);
            return Ok(referrals);
        }

        /// <summary>
        /// Get overdue referrals
        /// </summary>
        [HttpGet("overdue")]
        [Authorize(Roles = "Admin,OrganizationAdmin,SocialWorker,ServiceCoordinator")]
        [ProducesResponseType(typeof(List<ServiceReferralDto>), 200)]
        public async Task<ActionResult<List<ServiceReferralDto>>> GetOverdueReferrals()
        {
            var referrals = await _referralService.GetOverdueReferralsAsync();
            return Ok(referrals);
        }

        /// <summary>
        /// Get pending referrals
        /// </summary>
        [HttpGet("pending")]
        [ProducesResponseType(typeof(List<ServiceReferralDto>), 200)]
        public async Task<ActionResult<List<ServiceReferralDto>>> GetPendingReferrals([FromQuery] Guid? organizationId = null)
        {
            var referrals = await _referralService.GetPendingReferralsAsync(organizationId);
            return Ok(referrals);
        }

        /// <summary>
        /// Get referral statistics
        /// </summary>
        [HttpGet("statistics")]
        [Authorize(Roles = "Admin,ServiceCoordinator")]
        [ProducesResponseType(typeof(Dictionary<string, int>), 200)]
        public async Task<ActionResult<Dictionary<string, int>>> GetReferralStatistics([FromQuery] Guid? organizationId = null)
        {
            var stats = await _referralService.GetReferralStatisticsAsync(organizationId);
            return Ok(stats);
        }
    }
}
