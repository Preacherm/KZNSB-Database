using DisabilityServices.Application.DTOs;
using DisabilityServices.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DisabilityServices.API.Controllers
{
    [ApiController]
    [Route("api/reports")]
    [Authorize]
    public class ReportsController : ControllerBase
    {
        private readonly IReportingService _reportingService;
        private readonly ICurrentUserService _currentUserService;
        private readonly ILogger<ReportsController> _logger;

        public ReportsController(
            IReportingService reportingService,
            ICurrentUserService currentUserService,
            ILogger<ReportsController> logger)
        {
            _reportingService = reportingService;
            _currentUserService = currentUserService;
            _logger = logger;
        }

        /// <summary>
        /// Resolves organization and user scoping based on role:
        /// - SuperAdmin: no filter
        /// - Admin without an organization: no filter
        /// - OrganizationAdmin/Admin with an organization: filter by their organization
        /// - SocialWorker/CaseManager/etc.: filter by their organization AND their userId
        /// </summary>
        private (Guid? OrganizationId, Guid? UserId) GetUserScope()
        {
            var role = _currentUserService.Role;
            var orgId = _currentUserService.OrganizationId;
            var userId = _currentUserService.UserId;

            if (role == "SuperAdmin")
                return (null, null); // Sees everything

            if (role == "Admin" && !orgId.HasValue)
                return (null, null); // Global admin sees everything

            if (role == "OrganizationAdmin" || role == "Supervisor" || role == "Admin")
                return (orgId, null); // Sees all in their organization

            // SocialWorker, CaseManager, ServiceCoordinator, Assessor - sees only their own data
            return (orgId, userId);
        }

        /// <summary>
        /// Applies user scope to a ReportRequestDto
        /// </summary>
        private void ApplyScope(ReportRequestDto request)
        {
            var (orgId, userId) = GetUserScope();

            if (orgId.HasValue)
                request.OrganizationIds = new List<Guid> { orgId.Value };

            if (userId.HasValue)
                request.UserIds = new List<Guid> { userId.Value };
        }

        [HttpGet("dashboard")]
        [ProducesResponseType(typeof(DashboardSummaryDto), 200)]
        public async Task<ActionResult<DashboardSummaryDto>> GetDashboardSummary([FromQuery] Guid? workerId = null)
        {
            var (orgId, userId) = GetUserScope();

            // Org admins can filter by a specific worker within their org
            if (workerId.HasValue && userId == null)
            {
                userId = workerId;
            }

            var summary = await _reportingService.GetDashboardSummaryAsync(orgId, userId);
            return Ok(summary);
        }

        [HttpPost("cases")]
        [ProducesResponseType(typeof(List<CaseReportDto>), 200)]
        public async Task<ActionResult<List<CaseReportDto>>> GetCaseReport(ReportRequestDto request)
        {
            ApplyScope(request);
            var report = await _reportingService.GetCaseReportAsync(request);
            return Ok(report);
        }

        [HttpPost("services")]
        [ProducesResponseType(typeof(List<ServiceReportDto>), 200)]
        public async Task<ActionResult<List<ServiceReportDto>>> GetServiceReport(ReportRequestDto request)
        {
            ApplyScope(request);
            var report = await _reportingService.GetServiceReportAsync(request);
            return Ok(report);
        }

        [HttpPost("assessments")]
        [ProducesResponseType(typeof(List<AssessmentReportDto>), 200)]
        public async Task<ActionResult<List<AssessmentReportDto>>> GetAssessmentReport(ReportRequestDto request)
        {
            ApplyScope(request);
            var report = await _reportingService.GetAssessmentReportAsync(request);
            return Ok(report);
        }

        [HttpGet("performance")]
        [ProducesResponseType(typeof(PerformanceMetricsDto), 200)]
        public async Task<ActionResult<PerformanceMetricsDto>> GetPerformanceMetrics(
            [FromQuery] DateTime fromDate,
            [FromQuery] DateTime toDate)
        {
            var (orgId, userId) = GetUserScope();
            var metrics = await _reportingService.GetPerformanceMetricsAsync(fromDate, toDate, orgId, userId);
            return Ok(metrics);
        }

        [HttpGet("geographic")]
        [Authorize(Roles = "SuperAdmin,OrganizationAdmin,Supervisor,SocialWorker")]
        [ProducesResponseType(typeof(List<GeographicStatDto>), 200)]
        public async Task<ActionResult<List<GeographicStatDto>>> GetGeographicStats()
        {
            var stats = await _reportingService.GetGeographicStatsAsync();
            return Ok(stats);
        }

        [HttpGet("outcomes")]
        [Authorize(Roles = "SuperAdmin,OrganizationAdmin,Supervisor,SocialWorker")]
        [ProducesResponseType(typeof(OutcomeReportDto), 200)]
        public async Task<ActionResult<OutcomeReportDto>> GetOutcomeReport(
            [FromQuery] DateTime fromDate,
            [FromQuery] DateTime toDate)
        {
            var (orgId, _) = GetUserScope();
            var report = await _reportingService.GetOutcomeReportAsync(fromDate, toDate, orgId);
            return Ok(report);
        }

        [HttpGet("compliance")]
        [Authorize(Roles = "SuperAdmin")]
        [ProducesResponseType(typeof(ComplianceReportDto), 200)]
        public async Task<ActionResult<ComplianceReportDto>> GetComplianceReport(
            [FromQuery] DateTime fromDate,
            [FromQuery] DateTime toDate)
        {
            var report = await _reportingService.GetComplianceReportAsync(fromDate, toDate);
            return Ok(report);
        }

        [HttpGet("workload")]
        [ProducesResponseType(typeof(List<UserWorkloadDto>), 200)]
        public async Task<ActionResult<List<UserWorkloadDto>>> GetUserWorkloadReport()
        {
            var (orgId, userId) = GetUserScope();
            var report = await _reportingService.GetUserWorkloadReportAsync(orgId, userId);
            return Ok(report);
        }

        [HttpGet("organizations")]
        [ProducesResponseType(typeof(List<OrganizationStatDto>), 200)]
        public async Task<ActionResult<List<OrganizationStatDto>>> GetOrganizationPerformance()
        {
            var (orgId, _) = GetUserScope();
            var report = await _reportingService.GetOrganizationPerformanceAsync(orgId);
            return Ok(report);
        }

        [HttpGet("visits/stats")]
        [ProducesResponseType(typeof(VisitStatsDto), 200)]
        public async Task<ActionResult<VisitStatsDto>> GetVisitStats(
            [FromQuery] DateTime fromDate,
            [FromQuery] DateTime toDate)
        {
            var (orgId, userId) = GetUserScope();
            var stats = await _reportingService.GetVisitStatsAsync(fromDate, toDate, orgId, userId);
            return Ok(stats);
        }

        [HttpPost("visits")]
        [ProducesResponseType(typeof(List<VisitReportDto>), 200)]
        public async Task<ActionResult<List<VisitReportDto>>> GetVisitReport(ReportRequestDto request)
        {
            ApplyScope(request);
            var report = await _reportingService.GetVisitReportAsync(request);
            return Ok(report);
        }

        [HttpPost("export/{reportType}")]
        [Authorize(Roles = "SuperAdmin,OrganizationAdmin,Supervisor,SocialWorker")]
        [ProducesResponseType(typeof(FileContentResult), 200)]
        public async Task<IActionResult> ExportReport(string reportType, ReportRequestDto request)
        {
            ApplyScope(request);
            var reportData = await _reportingService.ExportReportAsync(reportType, request);

            var contentType = request.Format.ToLower() switch
            {
                "csv" => "text/csv",
                "excel" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "pdf" => "application/pdf",
                _ => "application/octet-stream"
            };

            var fileName = $"{reportType}_{DateTime.UtcNow:yyyyMMdd_HHmmss}.{request.Format}";
            return File(reportData, contentType, fileName);
        }

        [HttpGet("my-stats")]
        [ProducesResponseType(typeof(UserWorkloadDto), 200)]
        public async Task<ActionResult<UserWorkloadDto>> GetMyStats()
        {
            var userId = _currentUserService.UserId;
            var orgId = _currentUserService.OrganizationId;

            var workloads = await _reportingService.GetUserWorkloadReportAsync(orgId, userId);
            var myWorkload = workloads.FirstOrDefault();

            if (myWorkload == null)
            {
                myWorkload = new UserWorkloadDto
                {
                    UserId = userId ?? Guid.Empty,
                    UserName = _currentUserService.UserName ?? "Unknown",
                    Role = _currentUserService.Role ?? "Unknown",
                    ActiveCases = 0,
                    PendingTasks = 0,
                    CompletedThisMonth = 0,
                    WorkloadScore = 0
                };
            }

            return Ok(myWorkload);
        }

        [HttpGet("metadata")]
        [ProducesResponseType(typeof(object), 200)]
        public IActionResult GetReportMetadata()
        {
            var metadata = new
            {
                ReportTypes = new[]
                {
                    new { Value = "cases", Label = "Case Report", Description = "Detailed case information and statistics" },
                    new { Value = "services", Label = "Service Report", Description = "Service utilization and performance" },
                    new { Value = "assessments", Label = "Assessment Report", Description = "Assessment outcomes and metrics" },
                    new { Value = "performance", Label = "Performance Report", Description = "Key performance indicators" },
                    new { Value = "geographic", Label = "Geographic Report", Description = "Regional statistics and coverage" },
                    new { Value = "outcomes", Label = "Outcome Report", Description = "Success rates and outcomes analysis" },
                    new { Value = "compliance", Label = "Compliance Report", Description = "Regulatory compliance metrics" }
                },
                ExportFormats = new[]
                {
                    new { Value = "json", Label = "JSON", ContentType = "application/json" },
                    new { Value = "csv", Label = "CSV", ContentType = "text/csv" },
                    new { Value = "excel", Label = "Excel", ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" },
                    new { Value = "pdf", Label = "PDF", ContentType = "application/pdf" }
                },
                FilterOptions = new
                {
                    DisabilityTypes = new[]
                    {
                        "Blind",
                        "PartiallySighted",
                        "PartiallyBlind",
                        "Deaf",
                        "PhysicallyDisabled",
                        "Autism",
                        "BlindAndDeaf",
                        "IntellectualImpairment",
                        "Other"
                    },
                    ServiceTypes = Array.Empty<string>(),
                    CaseStatuses = Enum.GetNames<Core.Enums.CaseStatus>(),
                    Provinces = Enum.GetNames<Core.Enums.Province>(),
                    UserRoles = Enum.GetNames<Core.Enums.UserRole>()
                },
                DateRangePresets = new[]
                {
                    new { Value = "today", Label = "Today", Days = 0 },
                    new { Value = "week", Label = "This Week", Days = 7 },
                    new { Value = "month", Label = "This Month", Days = 30 },
                    new { Value = "quarter", Label = "This Quarter", Days = 90 },
                    new { Value = "year", Label = "This Year", Days = 365 }
                }
            };

            return Ok(metadata);
        }

        [HttpPost("schedule")]
        [Authorize(Roles = "SuperAdmin,OrganizationAdmin,Supervisor,SocialWorker")]
        [ProducesResponseType(200)]
        public IActionResult ScheduleReport([FromBody] object scheduleRequest)
        {
            _logger.LogInformation("Report scheduled by user {UserId}", _currentUserService.UserId);
            return Ok(new { Message = "Report scheduled successfully", ScheduleId = Guid.NewGuid() });
        }

        [HttpGet("scheduled")]
        [Authorize(Roles = "SuperAdmin,OrganizationAdmin,Supervisor,SocialWorker")]
        [ProducesResponseType(typeof(object[]), 200)]
        public IActionResult GetScheduledReports()
        {
            return Ok(Array.Empty<object>());
        }

        [HttpDelete("scheduled/{scheduleId}")]
        [Authorize(Roles = "SuperAdmin,OrganizationAdmin,Supervisor,SocialWorker")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public IActionResult CancelScheduledReport(Guid scheduleId)
        {
            _logger.LogInformation("Scheduled report {ScheduleId} cancelled by user {UserId}",
                scheduleId, _currentUserService.UserId);
            return NoContent();
        }
    }
}
