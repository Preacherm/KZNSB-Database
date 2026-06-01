using DisabilityServices.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DisabilityServices.Application.DTOs
{
    public class DashboardStatsDto
    {
        public int TotalClients { get; set; }
        public int TotalCases { get; set; }
        public int ActiveCases { get; set; }
        public int OverdueCases { get; set; }
    }

    public class DashboardSummaryDto
    {
        public int TotalPersons { get; set; }
        public int ActiveCases { get; set; }
        public int TotalVisits { get; set; }
        public int ClosedCases { get; set; }
        public int TotalServices { get; set; }
        public int ActiveReferrals { get; set; }
        public int OpenExternalTransfers { get; set; }
        public int CompletedExternalTransfers { get; set; }
        public int OpenInternalReferrals { get; set; }
        public int CompletedInternalReferrals { get; set; }
        public int CollaborativeCases { get; set; }
        public int AchievementsRecorded { get; set; }
        public int CompletedAssessments { get; set; }
        public int OverdueActivities { get; set; }
        public int PendingApprovals { get; set; }
        public int SharedClients { get; set; }

        public List<MonthlyStatDto> CasesByMonth { get; set; } = new();
        public List<CategoryStatDto> ClientsByGender { get; set; } = new();
        public List<CategoryStatDto> ClientsByDisabilityType { get; set; } = new();
        public List<ClientUserAllocationDto> ClientsByUser { get; set; } = new();
        public List<CategoryStatDto> CasesByDisabilityType { get; set; } = new();
        public List<CategoryStatDto> ServicesByType { get; set; } = new();
        public List<CategoryStatDto> ReferralsByStatus { get; set; } = new();
        public List<UserWorkloadDto> UserWorkloads { get; set; } = new();
        public List<OrganizationStatDto> OrganizationStats { get; set; } = new();
    }

    public class MonthlyStatDto
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public string MonthName { get; set; } = string.Empty;
        public int Count { get; set; }
        public decimal? Value { get; set; }
    }

    public class CategoryStatDto
    {
        public string Category { get; set; } = string.Empty;
        public int Count { get; set; }
        public decimal Percentage { get; set; }
        public decimal? Value { get; set; }
    }

    public class ClientUserAllocationDto
    {
        public Guid UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public int ClientCount { get; set; }
        public decimal Percentage { get; set; }
    }

    public class UserWorkloadDto
    {
        public Guid UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public int ActiveCases { get; set; }
        public int PendingTasks { get; set; }
        public int CompletedThisMonth { get; set; }
        public int ParticipantCases { get; set; }
        public int VisitsRecorded { get; set; }
        public int ActionsRecorded { get; set; }
        public int AchievementsRecorded { get; set; }
        public int InternalReferralsSent { get; set; }
        public int InternalReferralsReceived { get; set; }
        public int InternalReferralsCompleted { get; set; }
        public decimal WorkloadScore { get; set; }
    }

    public class OrganizationStatDto
    {
        public Guid OrganizationId { get; set; }
        public string OrganizationName { get; set; } = string.Empty;
        public OrganizationType OrganizationType { get; set; }
        public int ServicesOffered { get; set; }
        public int ActiveReferrals { get; set; }
        public int CompletedReferrals { get; set; }
        public decimal CompletionRate { get; set; }
        public int AverageWaitTime { get; set; }
    }

    public class CaseReportDto
    {
        public Guid CaseId { get; set; }
        public string CaseNumber { get; set; } = string.Empty;
        public string PersonName { get; set; } = string.Empty;
        public DisabilityType PrimaryDisability { get; set; }
        public CaseStatus Status { get; set; }
        public string AssignedSocialWorker { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public DateTime? ClosedDate { get; set; }
        public int DaysOpen { get; set; }
        public int TotalReferrals { get; set; }
        public int CompletedReferrals { get; set; }
        public int ExternalTransfers { get; set; }
        public int CompletedExternalTransfers { get; set; }
        public int TotalAssessments { get; set; }
        public int TotalVisits { get; set; }
        public int TotalCaseActions { get; set; }
        public int AchievementsRecorded { get; set; }
        public int ParticipantCount { get; set; }
        public string Participants { get; set; } = string.Empty;
        public int InternalReferrals { get; set; }
        public int CompletedInternalReferrals { get; set; }
        public int OpenInternalReferrals { get; set; }
        public string LastActivity { get; set; } = string.Empty;
        public DateTime? LastActivityDate { get; set; }
    }

    public class ServiceReportDto
    {
        public Guid ServiceId { get; set; }
        public string ServiceName { get; set; } = string.Empty;
        public Guid? ServiceTypeId { get; set; }
        public string? ServiceTypeName { get; set; }
        public string OrganizationName { get; set; } = string.Empty;
        public Province Province { get; set; }
        public int TotalReferrals { get; set; }
        public int CompletedReferrals { get; set; }
        public int PendingReferrals { get; set; }
        public int CancelledReferrals { get; set; }
        public decimal CompletionRate { get; set; }
        public int AverageProcessingDays { get; set; }
        public int CurrentWaitingList { get; set; }
        public decimal? AverageCost { get; set; }
    }

    public class AssessmentReportDto
    {
        public Guid AssessmentId { get; set; }
        public string AssessmentNumber { get; set; } = string.Empty;
        public string PersonName { get; set; } = string.Empty;
        public AssessmentType AssessmentType { get; set; }
        public AssessmentStatus Status { get; set; }
        public string AssessorName { get; set; } = string.Empty;
        public DateTime ScheduledDate { get; set; }
        public DateTime? CompletedDate { get; set; }
        public DisabilityLevel? DisabilityLevel { get; set; }
        public bool RequiresFollowUp { get; set; }
        public DateTime? NextAssessmentDate { get; set; }
        public string Outcome { get; set; } = string.Empty;
    }

    public class PerformanceMetricsDto
    {
        public string Period { get; set; } = string.Empty;
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }

        // Case Metrics
        public int NewCases { get; set; }
        public int ClosedCases { get; set; }
        public decimal AverageCaseResolutionDays { get; set; }
        public decimal CaseBacklog { get; set; }

        // Service Metrics
        public int ServiceReferrals { get; set; }
        public decimal ServiceCompletionRate { get; set; }
        public decimal AverageServiceWaitTime { get; set; }

        // Assessment Metrics
        public int AssessmentsCompleted { get; set; }
        public decimal AssessmentCompletionRate { get; set; }
        public decimal AverageAssessmentDuration { get; set; }

        // Quality Metrics
        public decimal ClientSatisfactionScore { get; set; }
        public decimal ServiceQualityScore { get; set; }
        public decimal ComplianceScore { get; set; }

        // Resource Metrics
        public decimal StaffUtilization { get; set; }
        public decimal BudgetUtilization { get; set; }
        public decimal ResourceEfficiency { get; set; }
    }

    public class ReportRequestDto
    {
        public string ReportType { get; set; } = string.Empty;
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public List<Guid>? OrganizationIds { get; set; }
        public List<Guid>? UserIds { get; set; }
        public Province? Province { get; set; }
        public DisabilityType? DisabilityType { get; set; }
        public Guid? ServiceTypeId { get; set; }
        public CaseStatus? CaseStatus { get; set; }
        public bool IncludeConfidential { get; set; }
        public string Format { get; set; } = "json"; // json, csv, excel, pdf
        public Dictionary<string, object> Parameters { get; set; } = new();
    }

    public class GeographicStatDto
    {
        public Province Province { get; set; }
        public string ProvinceName { get; set; } = string.Empty;
        public int TotalPersons { get; set; }
        public int ActiveCases { get; set; }
        public int AvailableServices { get; set; }
        public int ServiceProviders { get; set; }
        public decimal ServiceCoverageRatio { get; set; }
        public List<MunicipalityStatDto> Municipalities { get; set; } = new();
    }

    public class MunicipalityStatDto
    {
        public string DistrictName { get; set; } = string.Empty;
        public string MunicipalityName { get; set; } = string.Empty;
        public int Population { get; set; }
        public int PersonsWithDisabilities { get; set; }
        public decimal DisabilityRate { get; set; }
        public int ServiceProviders { get; set; }
        public int ActiveCases { get; set; }
    }

    public class OutcomeReportDto
    {
        public string Period { get; set; } = string.Empty;
        public int TotalCasesReviewed { get; set; }
        public int SuccessfulOutcomes { get; set; }
        public int PartialSuccessOutcomes { get; set; }
        public int UnsuccessfulOutcomes { get; set; }
        public decimal SuccessRate { get; set; }

        public List<OutcomeByCategoryDto> OutcomesByDisability { get; set; } = new();
        public List<OutcomeByCategoryDto> OutcomesByService { get; set; } = new();
        public List<OutcomeByCategoryDto> OutcomesByAge { get; set; } = new();

        public List<string> SuccessFactors { get; set; } = new();
        public List<string> ImprovementAreas { get; set; } = new();
    }

    public class OutcomeByCategoryDto
    {
        public string Category { get; set; } = string.Empty;
        public int TotalCases { get; set; }
        public int SuccessfulCases { get; set; }
        public decimal SuccessRate { get; set; }
        public string Notes { get; set; } = string.Empty;
    }

    public class VisitReportDto
    {
        public Guid VisitId { get; set; }
        public string PersonName { get; set; } = string.Empty;
        public string CaseNumber { get; set; } = string.Empty;
        public string AssistedByName { get; set; } = string.Empty;
        public string? ServiceTypeName { get; set; }
        public DateTime VisitDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? Location { get; set; }
        public string NextAction { get; set; } = string.Empty;
        public DateTime? FollowUpDate { get; set; }
        public DateTime? CompletedDate { get; set; }
        public bool HasAssessmentNotes { get; set; }
        public bool HasResults { get; set; }
    }

    public class VisitStatsDto
    {
        public int TotalVisits { get; set; }
        public int CompletedVisits { get; set; }
        public int ScheduledVisits { get; set; }
        public int CancelledVisits { get; set; }
        public int FollowUpsRequired { get; set; }
        public int ReferralsGenerated { get; set; }
        public List<CategoryStatDto> VisitsByServiceType { get; set; } = new();
        public List<CategoryStatDto> VisitsByNextAction { get; set; } = new();
        public List<CategoryStatDto> VisitsByStatus { get; set; } = new();
        public List<MonthlyStatDto> VisitsByMonth { get; set; } = new();
    }

    public class ComplianceReportDto
    {
        public DateTime ReportDate { get; set; }
        public string ReportPeriod { get; set; } = string.Empty;

        // POPIA Compliance
        public int ConsentRecordsTotal { get; set; }
        public int ConsentRecordsCompliant { get; set; }
        public decimal ConsentComplianceRate { get; set; }

        // Data Retention
        public int RecordsReviewedForRetention { get; set; }
        public int RecordsArchived { get; set; }
        public int RecordsDestroyed { get; set; }

        // Access Controls
        public int UnauthorizedAccessAttempts { get; set; }
        public int DataBreachIncidents { get; set; }
        public int SecurityAuditsCompleted { get; set; }

        // Documentation
        public int CasesWithCompleteDocumentation { get; set; }
        public int TotalActiveCases { get; set; }
        public decimal DocumentationCompleteness { get; set; }

        // Audit Trail
        public int AuditEntriesCreated { get; set; }
        public int AuditReviewsCompleted { get; set; }
        public List<string> ComplianceIssues { get; set; } = new();
        public List<string> RecommendedActions { get; set; } = new();
    }
}
