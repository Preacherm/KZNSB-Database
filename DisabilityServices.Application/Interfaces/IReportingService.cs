using DisabilityServices.Application.DTOs;
using DisabilityServices.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DisabilityServices.Application.Interfaces
{
    public interface IReportingService
    {
        Task<DashboardSummaryDto> GetDashboardSummaryAsync(Guid? organizationId = null, Guid? userId = null);
        Task<List<CaseReportDto>> GetCaseReportAsync(ReportRequestDto request);
        Task<List<ServiceReportDto>> GetServiceReportAsync(ReportRequestDto request);
        Task<List<AssessmentReportDto>> GetAssessmentReportAsync(ReportRequestDto request);
        Task<PerformanceMetricsDto> GetPerformanceMetricsAsync(DateTime fromDate, DateTime toDate, Guid? organizationId = null, Guid? userId = null);
        Task<List<GeographicStatDto>> GetGeographicStatsAsync();
        Task<OutcomeReportDto> GetOutcomeReportAsync(DateTime fromDate, DateTime toDate, Guid? organizationId = null);
        Task<ComplianceReportDto> GetComplianceReportAsync(DateTime fromDate, DateTime toDate);
        Task<byte[]> ExportReportAsync(string reportType, ReportRequestDto request);
        Task<List<UserWorkloadDto>> GetUserWorkloadReportAsync(Guid? organizationId = null, Guid? userId = null);
        Task<List<OrganizationStatDto>> GetOrganizationPerformanceAsync(Guid? organizationId = null);
        Task<VisitStatsDto> GetVisitStatsAsync(DateTime fromDate, DateTime toDate, Guid? organizationId = null, Guid? userId = null);
        Task<List<VisitReportDto>> GetVisitReportAsync(ReportRequestDto request);
    }
}
