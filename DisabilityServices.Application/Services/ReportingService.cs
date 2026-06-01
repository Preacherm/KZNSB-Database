using AutoMapper;
using DisabilityServices.Application.DTOs;
using DisabilityServices.Application.Interfaces;
using DisabilityServices.Core.Enums;
using DisabilityServices.Core.Interfaces;
using DisabilityServices.Core.Interfaces.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DisabilityServices.Application.Services
{
    public class ReportingService : IReportingService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<ReportingService> _logger;
        private readonly IAuditService _auditService;
        private readonly ICurrentUserService _currentUserService;

        public ReportingService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<ReportingService> logger,
            IAuditService auditService,
            ICurrentUserService currentUserService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
            _auditService = auditService;
            _currentUserService = currentUserService;
        }

        // ====================================================================
        // Shared query helpers — apply org + user scoping
        // ====================================================================

        private IQueryable<Core.Entities.Case> ScopeCases(IQueryable<Core.Entities.Case> query, Guid? organizationId, Guid? userId)
        {
            if (organizationId.HasValue)
                query = query.Where(c => c.OrganizationId == organizationId.Value);
            if (userId.HasValue)
                query = query.Where(c =>
                    c.PrimaryWorkerId == userId.Value ||
                    c.Participants.Any(p => p.UserId == userId.Value && !p.LeftAt.HasValue));
            return query;
        }

        private IQueryable<Core.Entities.Visit> ScopeVisits(IQueryable<Core.Entities.Visit> query, Guid? organizationId, Guid? userId)
        {
            if (organizationId.HasValue)
                query = query.Include(v => v.Case)
                    .Where(v => v.Case.OrganizationId == organizationId.Value);
            if (userId.HasValue)
                query = query.Include(v => v.Case)
                    .Where(v => v.CreatedById == userId.Value || v.Case.PrimaryWorkerId == userId.Value);
            return query;
        }

        private IQueryable<Core.Entities.Service> ScopeServices(IQueryable<Core.Entities.Service> query, Guid? organizationId)
        {
            if (organizationId.HasValue)
                query = query.Where(s => s.ProviderOrganizationId == organizationId.Value);
            return query;
        }

        private IQueryable<Core.Entities.ServiceReferral> ScopeReferrals(IQueryable<Core.Entities.ServiceReferral> query, Guid? organizationId)
        {
            if (organizationId.HasValue)
                query = query.Include(r => r.Service)
                    .Where(r => r.Service.ProviderOrganizationId == organizationId.Value);
            return query;
        }

        // ====================================================================
        // Dashboard
        // ====================================================================

        public async Task<DashboardSummaryDto> GetDashboardSummaryAsync(Guid? organizationId = null, Guid? userId = null)
        {
            var casesQuery = ScopeCases(_unitOfWork.Cases.AsQueryable(), organizationId, userId);
            var visitsQuery = ScopeVisits(_unitOfWork.Visits.AsQueryable(), organizationId, userId);
            var servicesQuery = ScopeServices(_unitOfWork.Services.AsQueryable(), organizationId);
            var referralsQuery = ScopeReferrals(_unitOfWork.ServiceReferrals.AsQueryable(), organizationId);
            var assessmentsQuery = _unitOfWork.Assessments.AsQueryable();

            // Scope assessments via case
            if (organizationId.HasValue || userId.HasValue)
            {
                assessmentsQuery = assessmentsQuery.Include(a => a.Case);
                if (organizationId.HasValue)
                    assessmentsQuery = assessmentsQuery.Where(a => a.Case != null && a.Case.OrganizationId == organizationId.Value);
                if (userId.HasValue)
                    assessmentsQuery = assessmentsQuery.Where(a => a.Case != null && a.Case.PrimaryWorkerId == userId.Value);
            }

            // Scope persons: count all persons in the organization (matching Org Dashboard logic)
            var personsQuery = _unitOfWork.Persons.AsQueryable();

            if (userId.HasValue)
            {
                // Worker sees persons assigned to them or created by them
                personsQuery = personsQuery.Where(p =>
                    p.AssignedWorkerId == userId.Value ||
                    p.CreatedById == userId.Value);
            }
            else if (organizationId.HasValue)
            {
                // Org admin sees all persons assigned to or created by org workers
                var orgUserIds = await _unitOfWork.Users.Query
                    .Where(u => u.OrganizationId == organizationId.Value && u.IsActive)
                    .Select(u => u.Id)
                    .ToListAsync();

                personsQuery = personsQuery.Where(p =>
                    (p.AssignedWorkerId.HasValue && orgUserIds.Contains(p.AssignedWorkerId.Value)) ||
                    (p.CreatedById.HasValue && orgUserIds.Contains(p.CreatedById.Value)));
            }

            var totalPersons = await personsQuery.CountAsync();

            var summary = new DashboardSummaryDto
            {
                TotalPersons = totalPersons,
                TotalVisits = await visitsQuery.CountAsync(),
                ActiveCases = await casesQuery.CountAsync(c => c.Status == CaseStatus.Open),
                ClosedCases = await casesQuery.CountAsync(c => c.Status == CaseStatus.Closed),
                TotalServices = await servicesQuery.CountAsync(s => s.IsActive),
                ActiveReferrals = await referralsQuery.CountAsync(r => r.Status == nameof(ReferralStatus.Pending)),
                OpenExternalTransfers = await GetOpenExternalTransferCountAsync(organizationId, userId),
                CompletedExternalTransfers = await GetCompletedExternalTransferCountAsync(organizationId, userId),
                OpenInternalReferrals = await GetOpenInternalReferralCountAsync(organizationId, userId),
                CompletedInternalReferrals = await GetCompletedInternalReferralCountAsync(organizationId, userId),
                CollaborativeCases = await casesQuery.CountAsync(c => c.Participants.Count(p => !p.LeftAt.HasValue) > 1),
                AchievementsRecorded = await GetAchievementsRecordedCountAsync(organizationId, userId),
                CompletedAssessments = await assessmentsQuery.CountAsync(a => a.Status == nameof(AssessmentStatus.Completed)),
                OverdueActivities = await GetOverdueActivitiesCountAsync(organizationId, userId),
                PendingApprovals = await GetPendingApprovalsCountAsync(organizationId)
            };

            summary.CasesByMonth = await GetCasesByMonthAsync(organizationId, userId);
            summary.ClientsByGender = await GetClientsByGenderAsync(personsQuery);
            summary.ClientsByDisabilityType = await GetClientsByDisabilityTypeAsync(personsQuery);
            var clientAllocations = await GetClientsByUserAsync(organizationId, userId, personsQuery);
            summary.ClientsByUser = clientAllocations.ClientsByUser;
            summary.SharedClients = clientAllocations.SharedClients;
            summary.CasesByDisabilityType = await GetCasesByDisabilityTypeAsync(organizationId, userId);
            summary.ServicesByType = await GetServicesByTypeAsync(organizationId);
            summary.ReferralsByStatus = await GetReferralsByStatusAsync(organizationId);
            summary.UserWorkloads = await GetUserWorkloadsAsync(organizationId, userId);
            summary.OrganizationStats = await GetOrganizationStatsAsync(organizationId);

            await _auditService.LogAsync(
                "Read",
                "Dashboard",
                Guid.Empty,
                "Dashboard summary accessed",
                _currentUserService.UserId);

            return summary;
        }

        private async Task<List<CategoryStatDto>> GetClientsByGenderAsync(IQueryable<Core.Entities.Person> personsQuery)
        {
            var maleCount = await personsQuery.CountAsync(p => p.Gender == Gender.Male);
            var femaleCount = await personsQuery.CountAsync(p => p.Gender == Gender.Female);
            var totalGenderedClients = maleCount + femaleCount;

            return new List<CategoryStatDto>
            {
                new()
                {
                    Category = nameof(Gender.Male),
                    Count = maleCount,
                    Percentage = CalculatePercentage(maleCount, totalGenderedClients)
                },
                new()
                {
                    Category = nameof(Gender.Female),
                    Count = femaleCount,
                    Percentage = CalculatePercentage(femaleCount, totalGenderedClients)
                }
            };
        }

        private async Task<List<CategoryStatDto>> GetClientsByDisabilityTypeAsync(IQueryable<Core.Entities.Person> personsQuery)
        {
            var clients = await personsQuery
                .Include(p => p.DisabilityProfiles)
                .ToListAsync();

            var disabilityData = clients
                .Select(p =>
                    p.DisabilityProfiles
                        .OrderByDescending(dp => dp.IsPrimary)
                        .ThenBy(dp => dp.CreatedAt)
                        .Select(dp => dp.DisabilityType)
                        .FirstOrDefault()
                    ?? p.PrimaryDisability.ToString()
                    ?? "Unknown")
                .Select(type => string.IsNullOrWhiteSpace(type) ? "Unknown" : type)
                .GroupBy(type => type)
                .Select(g => new { Disability = g.Key, Count = g.Count() })
                .OrderByDescending(d => d.Count)
                .ThenBy(d => d.Disability)
                .ToList();

            var total = disabilityData.Sum(d => d.Count);

            return disabilityData.Select(d => new CategoryStatDto
            {
                Category = d.Disability,
                Count = d.Count,
                Percentage = CalculatePercentage(d.Count, total)
            }).ToList();
        }

        private async Task<(List<ClientUserAllocationDto> ClientsByUser, int SharedClients)> GetClientsByUserAsync(
            Guid? organizationId,
            Guid? userId,
            IQueryable<Core.Entities.Person> personsQuery)
        {
            if (userId.HasValue)
                return (new List<ClientUserAllocationDto>(), 0);

            var usersQuery = _unitOfWork.Users.Query.Where(u => u.IsActive);
            if (organizationId.HasValue)
                usersQuery = usersQuery.Where(u => u.OrganizationId == organizationId.Value);

            var users = await usersQuery
                .Select(u => new
                {
                    u.Id,
                    UserName = (u.FirstName + " " + u.LastName).Trim()
                })
                .ToListAsync();

            var userIds = users.Select(u => u.Id).ToHashSet();
            if (!userIds.Any())
                return (new List<ClientUserAllocationDto>(), 0);

            var pairs = new HashSet<(Guid UserId, Guid PersonId)>();

            var assignedClients = await personsQuery
                .Where(p => p.AssignedWorkerId.HasValue)
                .Select(p => new { UserId = p.AssignedWorkerId!.Value, PersonId = p.Id })
                .ToListAsync();

            foreach (var item in assignedClients)
                AddClientUserPair(pairs, userIds, item.UserId, item.PersonId);

            var casesQuery = ScopeCases(_unitOfWork.Cases.AsQueryable(), organizationId, null);

            var primaryWorkerClients = await casesQuery
                .Select(c => new { UserId = c.PrimaryWorkerId, c.PersonId })
                .ToListAsync();

            foreach (var item in primaryWorkerClients)
                AddClientUserPair(pairs, userIds, item.UserId, item.PersonId);

            var participantClients = await _unitOfWork.CaseParticipants.AsQueryable()
                .Include(p => p.Case)
                .Where(p => !p.LeftAt.HasValue && (!organizationId.HasValue || p.Case.OrganizationId == organizationId.Value))
                .Select(p => new { p.UserId, p.Case.PersonId })
                .ToListAsync();

            foreach (var item in participantClients)
                AddClientUserPair(pairs, userIds, item.UserId, item.PersonId);

            var visitClients = await ScopeVisits(_unitOfWork.Visits.AsQueryable(), organizationId, null)
                .Where(v => v.CreatedById.HasValue)
                .Select(v => new { UserId = v.CreatedById!.Value, v.PersonId })
                .ToListAsync();

            foreach (var item in visitClients)
                AddClientUserPair(pairs, userIds, item.UserId, item.PersonId);

            var activityClients = await _unitOfWork.CaseActivities.AsQueryable()
                .Include(a => a.Case)
                .Where(a => !organizationId.HasValue || a.Case.OrganizationId == organizationId.Value)
                .Select(a => new
                {
                    a.PerformedById,
                    a.CreatedById,
                    a.Case.PersonId
                })
                .ToListAsync();

            foreach (var item in activityClients)
            {
                AddClientUserPair(pairs, userIds, item.PerformedById, item.PersonId);
                if (item.CreatedById.HasValue)
                    AddClientUserPair(pairs, userIds, item.CreatedById.Value, item.PersonId);
            }

            var internalReferralClients = await _unitOfWork.InternalCaseReferrals.AsQueryable()
                .Where(r => !organizationId.HasValue || r.Case.OrganizationId == organizationId.Value)
                .Select(r => new { r.FromUserId, r.ToUserId, r.PersonId })
                .ToListAsync();

            foreach (var item in internalReferralClients)
            {
                AddClientUserPair(pairs, userIds, item.FromUserId, item.PersonId);
                AddClientUserPair(pairs, userIds, item.ToUserId, item.PersonId);
            }

            var serviceReferralClients = await _unitOfWork.ServiceReferrals.AsQueryable()
                .Include(r => r.Case)
                .Where(r => !organizationId.HasValue || r.Case.OrganizationId == organizationId.Value)
                .Select(r => new { UserId = r.ReferredById, r.PersonId })
                .ToListAsync();

            foreach (var item in serviceReferralClients)
                AddClientUserPair(pairs, userIds, item.UserId, item.PersonId);

            var totalAllocatedClientTouches = pairs.Count;
            var sharedClients = pairs
                .GroupBy(p => p.PersonId)
                .Count(g => g.Select(p => p.UserId).Distinct().Count() > 1);

            var clientsByUser = users
                .Select(user => new ClientUserAllocationDto
                {
                    UserId = user.Id,
                    UserName = string.IsNullOrWhiteSpace(user.UserName) ? "Unknown User" : user.UserName,
                    ClientCount = pairs.Count(pair => pair.UserId == user.Id),
                    Percentage = CalculatePercentage(pairs.Count(pair => pair.UserId == user.Id), totalAllocatedClientTouches)
                })
                .Where(item => item.ClientCount > 0)
                .OrderByDescending(item => item.ClientCount)
                .ThenBy(item => item.UserName)
                .Take(8)
                .ToList();

            return (clientsByUser, sharedClients);
        }

        private static void AddClientUserPair(HashSet<(Guid UserId, Guid PersonId)> pairs, HashSet<Guid> userIds, Guid userId, Guid personId)
        {
            if (userIds.Contains(userId))
                pairs.Add((userId, personId));
        }

        // ====================================================================
        // Case Report
        // ====================================================================

        public async Task<List<CaseReportDto>> GetCaseReportAsync(ReportRequestDto request)
        {
            IQueryable<Core.Entities.Case> query = _unitOfWork.Cases.AsQueryable();

            query = query.Where(c => c.CreatedAt >= request.FromDate && c.CreatedAt <= request.ToDate);

            if (request.OrganizationIds?.Any() == true)
                query = query.Where(c => request.OrganizationIds.Contains(c.OrganizationId));

            if (request.UserIds?.Any() == true)
                query = query.Where(c =>
                    request.UserIds.Contains(c.PrimaryWorkerId) ||
                    c.Participants.Any(p => request.UserIds.Contains(p.UserId) && !p.LeftAt.HasValue));

            if (request.Province.HasValue)
                query = query.Where(c => c.Person.Province == request.Province.Value);

            if (request.DisabilityType.HasValue)
                query = query.Where(c => c.Person.PrimaryDisability == request.DisabilityType);

            if (request.CaseStatus.HasValue)
                query = query.Where(c => c.Status == request.CaseStatus.Value);

            var casesWithIncludes = query
                .Include(c => c.Person)
                .Include(c => c.PrimaryWorker)
                .Include(c => c.ServiceReferrals)
                    .ThenInclude(r => r.Service)
                .Include(c => c.Assessments)
                .Include(c => c.CaseActivities)
                .Include(c => c.Visits)
                .Include(c => c.InternalReferrals)
                .Include(c => c.Participants)
                    .ThenInclude(p => p.User);

            var cases = await casesWithIncludes.ToListAsync();

            return cases.Select(c => new CaseReportDto
            {
                CaseId = c.Id,
                CaseNumber = c.CaseNumber,
                PersonName = $"{c.Person.FirstName} {c.Person.LastName}",
                PrimaryDisability = c.Person.PrimaryDisability,
                Status = c.Status,
                AssignedSocialWorker = $"{c.PrimaryWorker.FirstName} {c.PrimaryWorker.LastName}",
                CreatedDate = c.CreatedAt,
                ClosedDate = c.ClosedDate,
                DaysOpen = c.ClosedDate.HasValue
                    ? (int)(c.ClosedDate.Value - c.CreatedAt).TotalDays
                    : (int)(DateTime.UtcNow - c.CreatedAt).TotalDays,
                TotalReferrals = c.ServiceReferrals.Count,
                CompletedReferrals = c.ServiceReferrals.Count(r => r.Status == nameof(ReferralStatus.Completed)),
                ExternalTransfers = c.ServiceReferrals.Count(r => r.Service.ProviderOrganizationId != c.OrganizationId),
                CompletedExternalTransfers = c.ServiceReferrals.Count(r =>
                    r.Service.ProviderOrganizationId != c.OrganizationId &&
                    r.Status == nameof(ReferralStatus.Completed)),
                TotalAssessments = c.Assessments.Count,
                TotalVisits = c.Visits.Count,
                TotalCaseActions = c.CaseActivities.Count,
                AchievementsRecorded = c.CaseActivities.Count(a => a.ActivityType == ActivityType.Achievement.ToString()),
                ParticipantCount = c.Participants.Count(p => !p.LeftAt.HasValue),
                Participants = string.Join(", ", c.Participants
                    .Where(p => !p.LeftAt.HasValue)
                    .OrderBy(p => p.Role)
                    .Select(p => $"{p.User.FirstName} {p.User.LastName}".Trim())
                    .Where(name => !string.IsNullOrWhiteSpace(name))
                    .Distinct()),
                InternalReferrals = c.InternalReferrals.Count,
                CompletedInternalReferrals = c.InternalReferrals.Count(r => r.Status == InternalReferralStatus.Completed),
                OpenInternalReferrals = c.InternalReferrals.Count(r =>
                    r.Status != InternalReferralStatus.Completed &&
                    r.Status != InternalReferralStatus.Cancelled &&
                    r.Status != InternalReferralStatus.ReferredOn),
                LastActivity = c.CaseActivities.OrderByDescending(a => a.ActivityDate).FirstOrDefault()?.Title ?? "No activities",
                LastActivityDate = c.CaseActivities.OrderByDescending(a => a.ActivityDate).FirstOrDefault()?.ActivityDate
            }).ToList();
        }

        // ====================================================================
        // Service Report
        // ====================================================================

        public async Task<List<ServiceReportDto>> GetServiceReportAsync(ReportRequestDto request)
        {
            var startDate = request.FromDate.Date;
            var endDateExclusive = request.ToDate.Date.AddDays(1);

            var referralsQuery = _unitOfWork.ServiceReferrals.AsQueryable()
                .Include(r => r.Service)
                    .ThenInclude(s => s.ServiceType)
                .Include(r => r.Service)
                    .ThenInclude(s => s.ProviderOrganization)
                .Include(r => r.Case)
                    .ThenInclude(c => c.Participants)
                .Where(r => r.ReferralDate >= startDate && r.ReferralDate < endDateExclusive);

            if (request.OrganizationIds?.Any() == true)
                referralsQuery = referralsQuery.Where(r =>
                    request.OrganizationIds.Contains(r.Service.ProviderOrganizationId) ||
                    request.OrganizationIds.Contains(r.Case.OrganizationId) ||
                    (r.ReferringOrganizationId.HasValue && request.OrganizationIds.Contains(r.ReferringOrganizationId.Value)) ||
                    (r.ReceivingOrganizationId.HasValue && request.OrganizationIds.Contains(r.ReceivingOrganizationId.Value)));

            if (request.ServiceTypeId.HasValue)
                referralsQuery = referralsQuery.Where(r => r.Service.ServiceTypeId == request.ServiceTypeId.Value);

            if (request.UserIds?.Any() == true)
                referralsQuery = referralsQuery.Where(r =>
                    request.UserIds.Contains(r.ReferredById) ||
                    (r.ReferringUserId.HasValue && request.UserIds.Contains(r.ReferringUserId.Value)) ||
                    request.UserIds.Contains(r.Case.PrimaryWorkerId) ||
                    r.Case.Participants.Any(p => request.UserIds.Contains(p.UserId) && !p.LeftAt.HasValue));

            var referrals = await referralsQuery.ToListAsync();
            var referralServiceIds = referrals.Select(r => r.ServiceId).Distinct().ToList();

            var servicesQuery = _unitOfWork.Services.AsQueryable()
                .Include(s => s.ServiceType)
                .Include(s => s.ProviderOrganization)
                .Where(s => s.IsActive || referralServiceIds.Contains(s.Id));

            if (request.OrganizationIds?.Any() == true)
                servicesQuery = servicesQuery.Where(s =>
                    request.OrganizationIds.Contains(s.ProviderOrganizationId) ||
                    referralServiceIds.Contains(s.Id));

            if (request.ServiceTypeId.HasValue)
                servicesQuery = servicesQuery.Where(s => s.ServiceTypeId == request.ServiceTypeId.Value);

            if (request.UserIds?.Any() == true)
                servicesQuery = servicesQuery.Where(s => referralServiceIds.Contains(s.Id));

            var services = await servicesQuery.ToListAsync();
            var referralsByService = referrals
                .GroupBy(r => r.ServiceId)
                .ToDictionary(g => g.Key, g => g.ToList());

            return services
                .Select(service =>
                {
                    var serviceReferrals = referralsByService.TryGetValue(service.Id, out var groupedReferrals)
                        ? groupedReferrals
                        : new List<Core.Entities.ServiceReferral>();
                    var completedReferrals = serviceReferrals.Where(r => r.Status == nameof(ReferralStatus.Completed)).ToList();
                    var actionableReferrals = serviceReferrals.Count(r => r.Status != nameof(ReferralStatus.Cancelled));
                    var completedDurations = completedReferrals
                        .Where(r => r.CompletedDate.HasValue)
                        .Select(r => (int)(r.CompletedDate!.Value - r.ReferralDate).TotalDays)
                        .ToList();

                    return new ServiceReportDto
                    {
                        ServiceId = service.Id,
                        ServiceName = service.Name,
                        ServiceTypeId = service.ServiceTypeId,
                        ServiceTypeName = service.ServiceType?.Name,
                        OrganizationName = service.ProviderOrganization?.Name ?? "Unknown",
                        Province = service.ProviderOrganization?.Province ?? Province.KwaZuluNatal,
                        TotalReferrals = serviceReferrals.Count,
                        CompletedReferrals = completedReferrals.Count,
                        PendingReferrals = serviceReferrals.Count(r => r.Status == nameof(ReferralStatus.Pending)),
                        CancelledReferrals = serviceReferrals.Count(r => r.Status == nameof(ReferralStatus.Cancelled)),
                        CompletionRate = actionableReferrals > 0
                            ? (decimal)completedReferrals.Count / actionableReferrals * 100
                            : 0,
                        AverageProcessingDays = completedDurations.Any() ? (int)completedDurations.Average() : 0,
                        CurrentWaitingList = service.CurrentWaitingList,
                        AverageCost = service.Cost
                    };
                })
                .OrderByDescending(s => s.TotalReferrals)
                .ToList();
        }

        // ====================================================================
        // Assessment Report
        // ====================================================================

        public async Task<List<AssessmentReportDto>> GetAssessmentReportAsync(ReportRequestDto request)
        {
            var query = _unitOfWork.Assessments.AsQueryable()
                .Include(a => a.Person)
                .Include(a => a.ConductedBy)
                .Where(a => a.ScheduledDate >= request.FromDate && a.ScheduledDate <= request.ToDate);

            if (request.OrganizationIds?.Any() == true)
                query = query.Include(a => a.Case)
                    .Where(a => a.Case != null && request.OrganizationIds.Contains(a.Case.OrganizationId));

            if (request.UserIds?.Any() == true)
                query = query.Include(a => a.Case)
                    .Where(a => a.Case != null && request.UserIds.Contains(a.Case.PrimaryWorkerId));

            if (request.DisabilityType.HasValue)
                query = query.Where(a => a.Person.PrimaryDisability == request.DisabilityType);

            var assessments = await query.ToListAsync();

            return assessments.Select(a => new AssessmentReportDto
            {
                AssessmentId = a.Id,
                AssessmentNumber = a.AssessmentNumber ?? "",
                PersonName = $"{a.Person.FirstName} {a.Person.LastName}",
                AssessmentType = Enum.TryParse<AssessmentType>(a.AssessmentType, out var aType) ? aType : Core.Enums.AssessmentType.InitialDisabilityAssessment,
                Status = Enum.TryParse<AssessmentStatus>(a.Status, out var status) ? status : AssessmentStatus.Scheduled,
                AssessorName = a.ConductedBy != null ? $"{a.ConductedBy.FirstName} {a.ConductedBy.LastName}" : "Unknown",
                ScheduledDate = a.ScheduledDate,
                CompletedDate = a.CompletedDate,
                DisabilityLevel = Enum.TryParse<DisabilityLevel>(a.DisabilityLevel, out var dl) ? dl : null,
                RequiresFollowUp = a.RequiresFollowUp,
                NextAssessmentDate = a.NextAssessmentDate,
                Outcome = a.Summary ?? ""
            }).ToList();
        }

        // ====================================================================
        // Performance Metrics
        // ====================================================================

        public async Task<PerformanceMetricsDto> GetPerformanceMetricsAsync(DateTime fromDate, DateTime toDate, Guid? organizationId = null, Guid? userId = null)
        {
            var startDate = fromDate.Date;
            var endDateExclusive = toDate.Date.AddDays(1);

            var casesQuery = ScopeCases(_unitOfWork.Cases.AsQueryable(), organizationId, userId);
            var referralsQuery = ScopeReferrals(_unitOfWork.ServiceReferrals.AsQueryable(), organizationId);
            if (userId.HasValue)
            {
                referralsQuery = referralsQuery.Include(r => r.Case)
                    .Where(r => r.ReferredById == userId.Value ||
                                r.ReferringUserId == userId.Value ||
                                r.Case.PrimaryWorkerId == userId.Value ||
                                r.Case.Participants.Any(p => p.UserId == userId.Value && !p.LeftAt.HasValue));
            }

            var visitsQuery = ScopeVisits(_unitOfWork.Visits.AsQueryable(), organizationId, userId);
            var activitiesQuery = _unitOfWork.CaseActivities.AsQueryable();
            var notesQuery = _unitOfWork.CaseNotes.AsQueryable();
            var documentsQuery = _unitOfWork.CaseDocuments.AsQueryable();

            if (organizationId.HasValue || userId.HasValue)
            {
                activitiesQuery = activitiesQuery.Include(a => a.Case);
                notesQuery = notesQuery.Include(n => n.Case);
                documentsQuery = documentsQuery.Include(d => d.Case);

                if (organizationId.HasValue)
                {
                    activitiesQuery = activitiesQuery.Where(a => a.Case.OrganizationId == organizationId.Value);
                    notesQuery = notesQuery.Where(n => n.Case.OrganizationId == organizationId.Value);
                    documentsQuery = documentsQuery.Where(d => d.Case.OrganizationId == organizationId.Value);
                }

                if (userId.HasValue)
                {
                    activitiesQuery = activitiesQuery.Where(a => a.PerformedById == userId.Value || a.CreatedById == userId.Value);
                    notesQuery = notesQuery.Where(n => n.AuthorId == userId.Value || n.CreatedById == userId.Value);
                    documentsQuery = documentsQuery.Where(d => d.UploadedById == userId.Value || d.CreatedById == userId.Value);
                }
            }

            var assessmentsQuery = _unitOfWork.Assessments.AsQueryable();

            if (organizationId.HasValue || userId.HasValue)
            {
                assessmentsQuery = assessmentsQuery.Include(a => a.Case);
                if (organizationId.HasValue)
                    assessmentsQuery = assessmentsQuery.Where(a => a.Case != null && a.Case.OrganizationId == organizationId.Value);
                if (userId.HasValue)
                    assessmentsQuery = assessmentsQuery.Where(a => a.Case != null && a.Case.PrimaryWorkerId == userId.Value);
            }

            var periodCases = await casesQuery
                .Where(c => c.CreatedAt >= startDate && c.CreatedAt < endDateExclusive)
                .ToListAsync();

            var periodClosedCases = await casesQuery
                .Where(c => c.ClosedDate.HasValue && c.ClosedDate.Value >= startDate && c.ClosedDate.Value < endDateExclusive)
                .ToListAsync();

            var activeCases = await casesQuery
                .Where(c => c.Status != CaseStatus.Closed)
                .ToListAsync();

            var periodReferrals = await referralsQuery
                .Where(r => r.ReferralDate >= startDate && r.ReferralDate < endDateExclusive)
                .ToListAsync();

            var periodAssessments = await assessmentsQuery
                .Where(a => a.ScheduledDate >= startDate && a.ScheduledDate < endDateExclusive)
                .ToListAsync();

            var periodCompletedAssessments = await assessmentsQuery
                .Where(a => a.CompletedDate.HasValue && a.CompletedDate.Value >= startDate && a.CompletedDate.Value < endDateExclusive)
                .ToListAsync();

            var periodVisits = await visitsQuery
                .Where(v => v.VisitDate >= startDate && v.VisitDate < endDateExclusive)
                .ToListAsync();

            var periodActivities = await activitiesQuery
                .Where(a => a.ActivityDate >= startDate && a.ActivityDate < endDateExclusive)
                .ToListAsync();

            var periodNotesCount = await notesQuery
                .CountAsync(n => n.CreatedAt >= startDate && n.CreatedAt < endDateExclusive);

            var periodDocumentsCount = await documentsQuery
                .CountAsync(d => d.CreatedAt >= startDate && d.CreatedAt < endDateExclusive);

            var staffQuery = _unitOfWork.Users.Query
                .Where(u => u.IsActive && (
                    u.Role == UserRole.SocialWorker ||
                    u.Role == UserRole.CaseManager ||
                    u.Role == UserRole.ServiceCoordinator));

            if (organizationId.HasValue)
                staffQuery = staffQuery.Where(u => u.OrganizationId == organizationId.Value);
            if (userId.HasValue)
                staffQuery = staffQuery.Where(u => u.Id == userId.Value);

            var staffIds = await staffQuery.Select(u => u.Id).ToListAsync();

            var activeStaffIds = periodVisits
                .Select(v => v.CreatedById)
                .Concat(periodActivities.Select(a => (Guid?)a.PerformedById))
                .Concat(periodReferrals.Select(r => (Guid?)r.ReferredById))
                .Where(id => id.HasValue)
                .Select(id => id!.Value)
                .Distinct()
                .ToList();

            var metrics = new PerformanceMetricsDto
            {
                Period = $"{startDate:yyyy-MM-dd} to {toDate.Date:yyyy-MM-dd}",
                FromDate = startDate,
                ToDate = toDate.Date,
                NewCases = periodCases.Count,
                ClosedCases = periodClosedCases.Count,
                ServiceReferrals = periodReferrals.Count,
                AssessmentsCompleted = periodCompletedAssessments.Count,
                CaseBacklog = activeCases.Count
            };

            metrics.AverageCaseResolutionDays = periodClosedCases.Any()
                ? (decimal)periodClosedCases.Average(c => (c.ClosedDate!.Value - c.OpenedDate).TotalDays)
                : 0;

            var actionableReferrals = periodReferrals
                .Where(r => r.Status != nameof(ReferralStatus.Cancelled) && r.Status != nameof(ReferralStatus.Rejected))
                .ToList();

            metrics.ServiceCompletionRate = actionableReferrals.Any()
                ? (decimal)actionableReferrals.Count(r => r.Status == nameof(ReferralStatus.Completed)) / actionableReferrals.Count * 100
                : 0;

            var completedReferralsWithWait = periodReferrals
                .Where(r => r.Status == nameof(ReferralStatus.Completed))
                .Select(r => new
                {
                    Start = r.ReferralDate,
                    End = r.CompletedDate ?? r.ActualServiceDate
                })
                .Where(r => r.End.HasValue)
                .ToList();

            metrics.AverageServiceWaitTime = completedReferralsWithWait.Any()
                ? (decimal)completedReferralsWithWait.Average(r => (r.End!.Value - r.Start).TotalDays)
                : 0;

            metrics.AssessmentCompletionRate = periodAssessments.Any()
                ? (decimal)periodAssessments.Count(a => a.Status == nameof(AssessmentStatus.Completed)) / periodAssessments.Count * 100
                : 0;

            var completedAssessmentsWithDuration = periodCompletedAssessments
                .Where(a => a.CompletedDate.HasValue && a.ScheduledDate != default)
                .ToList();

            metrics.AverageAssessmentDuration = completedAssessmentsWithDuration.Any()
                ? (decimal)completedAssessmentsWithDuration.Average(a => (a.CompletedDate!.Value - a.ScheduledDate).TotalDays)
                : 0;

            metrics.ClientSatisfactionScore = periodVisits.Any()
                ? (decimal)periodVisits.Count(v => v.Status == VisitStatus.Completed) / periodVisits.Count * 100
                : 0;

            metrics.ServiceQualityScore = activeCases.Any()
                ? (decimal)activeCases.Count(c => periodActivities.Any(a => a.CaseId == c.Id)) / activeCases.Count * 100
                : 0;

            var documentedCaseIds = periodActivities.Select(a => a.CaseId)
                .Concat(await notesQuery.Select(n => n.CaseId).ToListAsync())
                .Concat(await documentsQuery.Select(d => d.CaseId).ToListAsync())
                .Distinct()
                .ToHashSet();

            metrics.ComplianceScore = activeCases.Any()
                ? (decimal)activeCases.Count(c => documentedCaseIds.Contains(c.Id)) / activeCases.Count * 100
                : 0;

            metrics.StaffUtilization = staffIds.Any()
                ? (decimal)activeStaffIds.Count(id => staffIds.Contains(id)) / staffIds.Count * 100
                : 0;

            var activeServices = await ScopeServices(_unitOfWork.Services.AsQueryable(), organizationId)
                .Where(s => s.IsActive)
                .ToListAsync();

            metrics.ResourceEfficiency = activeServices.Any()
                ? (decimal)activeServices.Count(s => !s.Capacity.HasValue || s.CurrentWaitingList < s.Capacity) / activeServices.Count * 100
                : 0;

            metrics.BudgetUtilization = periodNotesCount + periodDocumentsCount + periodActivities.Count;

            return metrics;
        }

        // ====================================================================
        // Visit Stats & Report
        // ====================================================================

        public async Task<VisitStatsDto> GetVisitStatsAsync(DateTime fromDate, DateTime toDate, Guid? organizationId = null, Guid? userId = null)
        {
            var query = _unitOfWork.Visits.AsQueryable()
                .Include(v => v.ServiceType)
                .Where(v => v.VisitDate >= fromDate && v.VisitDate <= toDate);

            query = ScopeVisits(query, organizationId, userId);

            var visits = await query.ToListAsync();

            var stats = new VisitStatsDto
            {
                TotalVisits = visits.Count,
                CompletedVisits = visits.Count(v => v.Status == VisitStatus.Completed),
                ScheduledVisits = visits.Count(v => v.Status == VisitStatus.Scheduled),
                CancelledVisits = visits.Count(v => v.Status == VisitStatus.Cancelled),
                FollowUpsRequired = visits.Count(v => v.NextAction == NextAction.ScheduleFollowUp),
                ReferralsGenerated = visits.Count(v =>
                    v.NextAction == NextAction.ReferToSpecialist ||
                    v.NextAction == NextAction.ReferToStaffMember),
            };

            var totalVisits = visits.Count;

            stats.VisitsByStatus = Enum.GetValues<VisitStatus>()
                .Select(s => new CategoryStatDto
                {
                    Category = s.ToString(),
                    Count = visits.Count(v => v.Status == s),
                    Percentage = totalVisits > 0 ? (decimal)visits.Count(v => v.Status == s) / totalVisits * 100 : 0
                })
                .Where(c => c.Count > 0)
                .ToList();

            stats.VisitsByServiceType = visits
                .GroupBy(v => v.ServiceType?.Name ?? "Unknown")
                .Select(g => new CategoryStatDto
                {
                    Category = g.Key,
                    Count = g.Count(),
                    Percentage = totalVisits > 0 ? (decimal)g.Count() / totalVisits * 100 : 0
                }).ToList();

            stats.VisitsByNextAction = Enum.GetValues<NextAction>()
                .Select(a => new CategoryStatDto
                {
                    Category = a.ToString(),
                    Count = visits.Count(v => v.NextAction == a),
                    Percentage = totalVisits > 0 ? (decimal)visits.Count(v => v.NextAction == a) / totalVisits * 100 : 0
                })
                .Where(c => c.Count > 0)
                .ToList();

            stats.VisitsByMonth = visits
                .GroupBy(v => new { v.VisitDate.Year, v.VisitDate.Month })
                .Select(g => new MonthlyStatDto
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    Count = g.Count(),
                    MonthName = new DateTime(g.Key.Year, g.Key.Month, 1).ToString("MMM yyyy")
                })
                .OrderBy(m => m.Year).ThenBy(m => m.Month)
                .ToList();

            return stats;
        }

        public async Task<List<VisitReportDto>> GetVisitReportAsync(ReportRequestDto request)
        {
            var query = _unitOfWork.Visits.AsQueryable()
                .Include(v => v.Person)
                .Include(v => v.Case)
                .Include(v => v.ServiceType)
                .Include(v => v.CreatedBy)
                .Where(v => v.VisitDate >= request.FromDate && v.VisitDate <= request.ToDate);

            if (request.OrganizationIds?.Any() == true)
                query = query.Where(v => request.OrganizationIds.Contains(v.Case.OrganizationId));

            if (request.UserIds?.Any() == true)
                query = query.Where(v =>
                    (v.CreatedById.HasValue && request.UserIds.Contains(v.CreatedById.Value)) ||
                    request.UserIds.Contains(v.Case.PrimaryWorkerId));

            if (request.ServiceTypeId.HasValue)
                query = query.Where(v => v.ServiceTypeId == request.ServiceTypeId.Value);

            var visits = await query.OrderByDescending(v => v.VisitDate).ToListAsync();

            return visits.Select(v => new VisitReportDto
            {
                VisitId = v.Id,
                PersonName = $"{v.Person.FirstName} {v.Person.LastName}",
                CaseNumber = v.Case.CaseNumber,
                AssistedByName = v.CreatedBy == null ? "Unknown" : $"{v.CreatedBy.FirstName} {v.CreatedBy.LastName}",
                ServiceTypeName = v.ServiceType?.Name,
                VisitDate = v.VisitDate,
                Status = v.Status.ToString(),
                Location = v.Location,
                NextAction = v.NextAction.ToString(),
                FollowUpDate = v.FollowUpDate,
                CompletedDate = v.CompletedDate,
                HasAssessmentNotes = !string.IsNullOrEmpty(v.AssessmentNotes),
                HasResults = !string.IsNullOrEmpty(v.Results)
            }).ToList();
        }

        // ====================================================================
        // Geographic, Outcome, Compliance
        // ====================================================================

        public async Task<List<GeographicStatDto>> GetGeographicStatsAsync()
        {
            var persons = await _unitOfWork.Persons.AsQueryable().ToListAsync();
            var cases = await _unitOfWork.Cases.AsQueryable()
                .Include(c => c.Person)
                .Where(c => c.Status == CaseStatus.Open)
                .ToListAsync();
            var services = await _unitOfWork.Services.AsQueryable()
                .Where(s => s.IsActive)
                .ToListAsync();
            var organizations = await _unitOfWork.Organizations.AsQueryable().ToListAsync();

            var provinces = Enum.GetValues<Province>();
            var stats = new List<GeographicStatDto>();

            foreach (var province in provinces)
            {
                var provinceName = province.ToString();
                var personsInProvince = persons.Where(p => p.Province == province).ToList();
                var activeCasesInProvince = cases.Where(c => c.Person.Province == province).ToList();
                var servicesInProvince = services
                    .Where(s => s.Location != null && s.Location.Contains(provinceName, StringComparison.OrdinalIgnoreCase))
                    .ToList();
                var organizationsInProvince = organizations.Where(o => o.Province == province).ToList();

                stats.Add(new GeographicStatDto
                {
                    Province = province,
                    ProvinceName = provinceName,
                    TotalPersons = personsInProvince.Count,
                    ActiveCases = activeCasesInProvince.Count,
                    AvailableServices = servicesInProvince.Count,
                    ServiceProviders = organizationsInProvince.Count,
                    ServiceCoverageRatio = personsInProvince.Count == 0
                        ? 0
                        : Math.Round((decimal)servicesInProvince.Count / personsInProvince.Count * 100, 2),
                    Municipalities = personsInProvince
                        .Where(p => !string.IsNullOrWhiteSpace(p.Municipality))
                        .GroupBy(p => new
                        {
                            District = string.IsNullOrWhiteSpace(p.District) ? "Unspecified" : p.District.Trim(),
                            Municipality = p.Municipality!.Trim()
                        })
                        .OrderBy(g => g.Key.District)
                        .ThenBy(g => g.Key.Municipality)
                        .Select(g => new MunicipalityStatDto
                        {
                            DistrictName = g.Key.District,
                            MunicipalityName = g.Key.Municipality,
                            Population = g.Count(),
                            PersonsWithDisabilities = g.Count(),
                            DisabilityRate = g.Count() == 0 ? 0 : 100,
                            ServiceProviders = organizationsInProvince.Count(o =>
                                string.Equals((o.District ?? string.Empty).Trim(), g.Key.District, StringComparison.OrdinalIgnoreCase) &&
                                string.Equals((o.Municipality ?? string.Empty).Trim(), g.Key.Municipality, StringComparison.OrdinalIgnoreCase)),
                            ActiveCases = activeCasesInProvince.Count(c =>
                                string.Equals((c.Person.District ?? string.Empty).Trim(), g.Key.District, StringComparison.OrdinalIgnoreCase) &&
                                string.Equals((c.Person.Municipality ?? string.Empty).Trim(), g.Key.Municipality, StringComparison.OrdinalIgnoreCase))
                        })
                        .ToList()
                });
            }

            return stats;
        }

        public async Task<OutcomeReportDto> GetOutcomeReportAsync(DateTime fromDate, DateTime toDate, Guid? organizationId = null)
        {
            var casesQuery = _unitOfWork.Cases.AsQueryable()
                .Include(c => c.Person)
                .Include(c => c.ServiceReferrals)
                .Where(c => c.ClosedDate.HasValue && c.ClosedDate >= fromDate && c.ClosedDate <= toDate);

            if (organizationId.HasValue)
                casesQuery = casesQuery.Where(c => c.OrganizationId == organizationId.Value);

            var closedCases = await casesQuery.ToListAsync();

            var completedReferrals = closedCases
                .SelectMany(c => c.ServiceReferrals)
                .Count(r => r.Status == nameof(ReferralStatus.Completed));
            var totalReferrals = closedCases
                .SelectMany(c => c.ServiceReferrals)
                .Count(r => r.Status != nameof(ReferralStatus.Cancelled));

            return new OutcomeReportDto
            {
                Period = $"{fromDate:yyyy-MM-dd} to {toDate:yyyy-MM-dd}",
                TotalCasesReviewed = closedCases.Count,
                SuccessfulOutcomes = completedReferrals,
                PartialSuccessOutcomes = totalReferrals - completedReferrals,
                UnsuccessfulOutcomes = closedCases.SelectMany(c => c.ServiceReferrals).Count(r => r.Status == nameof(ReferralStatus.Cancelled)),
                SuccessRate = totalReferrals > 0 ? (decimal)completedReferrals / totalReferrals * 100 : 0,
                OutcomesByDisability = closedCases
                    .GroupBy(c => c.Person.PrimaryDisability.ToString())
                    .Select(g => new OutcomeByCategoryDto
                    {
                        Category = g.Key,
                        TotalCases = g.Count(),
                        SuccessfulCases = g.Count(c => c.ServiceReferrals.Any(r => r.Status == nameof(ReferralStatus.Completed))),
                        SuccessRate = g.Any() ? (decimal)g.Count(c => c.ServiceReferrals.Any(r => r.Status == nameof(ReferralStatus.Completed))) / g.Count() * 100 : 0
                    }).ToList()
            };
        }

        public async Task<ComplianceReportDto> GetComplianceReportAsync(DateTime fromDate, DateTime toDate)
        {
            var consents = await _unitOfWork.Consents.GetAllAsync();
            var consentList = consents.ToList();
            var activeCases = await _unitOfWork.Cases.AsQueryable()
                .CountAsync(c => c.Status == CaseStatus.Open);
            var casesWithDocs = await _unitOfWork.CaseDocuments.AsQueryable()
                .Select(cd => cd.CaseId)
                .Distinct()
                .CountAsync();
            var auditCount = await _unitOfWork.AuditLogs.Query
                .CountAsync(a => a.Timestamp >= fromDate && a.Timestamp <= toDate);

            return new ComplianceReportDto
            {
                ReportDate = DateTime.UtcNow,
                ReportPeriod = $"{fromDate:yyyy-MM-dd} to {toDate:yyyy-MM-dd}",
                ConsentRecordsTotal = consentList.Count,
                ConsentRecordsCompliant = consentList.Count(c => c.IsGranted && (!c.ExpiryDate.HasValue || c.ExpiryDate > DateTime.UtcNow)),
                ConsentComplianceRate = consentList.Any()
                    ? (decimal)consentList.Count(c => c.IsGranted) / consentList.Count * 100
                    : 100,
                TotalActiveCases = activeCases,
                CasesWithCompleteDocumentation = casesWithDocs,
                DocumentationCompleteness = activeCases > 0 ? (decimal)casesWithDocs / activeCases * 100 : 100,
                AuditEntriesCreated = auditCount
            };
        }

        public Task<byte[]> ExportReportAsync(string reportType, ReportRequestDto request)
        {
            throw new NotImplementedException("Export functionality requires additional packages. Use JSON format.");
        }

        // ====================================================================
        // Workload & Organization Performance
        // ====================================================================

        public async Task<List<UserWorkloadDto>> GetUserWorkloadReportAsync(Guid? organizationId = null, Guid? userId = null)
        {
            return await GetUserWorkloadsAsync(organizationId, userId);
        }

        public async Task<List<OrganizationStatDto>> GetOrganizationPerformanceAsync(Guid? organizationId = null)
        {
            return await GetOrganizationStatsAsync(organizationId);
        }

        // ====================================================================
        // Private helpers
        // ====================================================================

        private async Task<int> GetOverdueActivitiesCountAsync(Guid? organizationId, Guid? userId = null)
        {
            var today = DateTime.UtcNow.Date;
            var query = _unitOfWork.CaseActivities.AsQueryable()
                .Where(a => a.DueDate.HasValue && a.DueDate.Value.Date < today &&
                           a.Status != nameof(ActivityStatus.Completed));

            if (organizationId.HasValue)
                query = query.Include(a => a.Case)
                           .Where(a => a.Case.OrganizationId == organizationId.Value);

            if (userId.HasValue)
                query = query.Include(a => a.Case)
                           .Where(a => a.Case.PrimaryWorkerId == userId.Value);

            return await query.CountAsync();
        }

        private async Task<int> GetPendingApprovalsCountAsync(Guid? organizationId)
        {
            var caseNotesCount = await _unitOfWork.CaseNotes.AsQueryable()
                .CountAsync(cn => cn.RequiresApproval && !cn.IsApproved);

            var documentsCount = await _unitOfWork.CaseDocuments.AsQueryable()
                .CountAsync(cd => cd.RequiresApproval && !cd.IsApproved);

            return caseNotesCount + documentsCount;
        }

        private async Task<int> GetOpenInternalReferralCountAsync(Guid? organizationId, Guid? userId = null)
        {
            var query = _unitOfWork.InternalCaseReferrals.AsQueryable()
                .Include(r => r.Case)
                .Where(r =>
                    r.Status != InternalReferralStatus.Completed &&
                    r.Status != InternalReferralStatus.Cancelled &&
                    r.Status != InternalReferralStatus.ReferredOn);

            if (organizationId.HasValue)
                query = query.Where(r => r.Case.OrganizationId == organizationId.Value);

            if (userId.HasValue)
                query = query.Where(r => r.FromUserId == userId.Value || r.ToUserId == userId.Value);

            return await query.CountAsync();
        }

        private async Task<int> GetOpenExternalTransferCountAsync(Guid? organizationId, Guid? userId = null)
        {
            var query = _unitOfWork.ServiceReferrals.AsQueryable()
                .Include(r => r.Case)
                .Include(r => r.Service)
                .Where(r =>
                    r.Service.ProviderOrganizationId != r.Case.OrganizationId &&
                    r.Status != nameof(ReferralStatus.Completed) &&
                    r.Status != nameof(ReferralStatus.Cancelled) &&
                    r.Status != nameof(ReferralStatus.Rejected));

            if (organizationId.HasValue)
                query = query.Where(r => r.Case.OrganizationId == organizationId.Value);

            if (userId.HasValue)
                query = query.Where(r =>
                    r.ReferredById == userId.Value ||
                    r.ReferringUserId == userId.Value ||
                    r.Case.PrimaryWorkerId == userId.Value ||
                    r.Case.Participants.Any(p => p.UserId == userId.Value && !p.LeftAt.HasValue));

            return await query.CountAsync();
        }

        private async Task<int> GetCompletedExternalTransferCountAsync(Guid? organizationId, Guid? userId = null)
        {
            var currentMonth = DateTime.UtcNow.Month;
            var currentYear = DateTime.UtcNow.Year;
            var query = _unitOfWork.ServiceReferrals.AsQueryable()
                .Include(r => r.Case)
                .Include(r => r.Service)
                .Where(r =>
                    r.Service.ProviderOrganizationId != r.Case.OrganizationId &&
                    r.Status == nameof(ReferralStatus.Completed) &&
                    r.CompletedDate.HasValue &&
                    r.CompletedDate.Value.Month == currentMonth &&
                    r.CompletedDate.Value.Year == currentYear);

            if (organizationId.HasValue)
                query = query.Where(r => r.Case.OrganizationId == organizationId.Value);

            if (userId.HasValue)
                query = query.Where(r =>
                    r.ReferredById == userId.Value ||
                    r.ReferringUserId == userId.Value ||
                    r.Case.PrimaryWorkerId == userId.Value ||
                    r.Case.Participants.Any(p => p.UserId == userId.Value && !p.LeftAt.HasValue));

            return await query.CountAsync();
        }

        private async Task<int> GetCompletedInternalReferralCountAsync(Guid? organizationId, Guid? userId = null)
        {
            var currentMonth = DateTime.UtcNow.Month;
            var currentYear = DateTime.UtcNow.Year;
            var query = _unitOfWork.InternalCaseReferrals.AsQueryable()
                .Include(r => r.Case)
                .Where(r =>
                    r.Status == InternalReferralStatus.Completed &&
                    r.CompletedAt.HasValue &&
                    r.CompletedAt.Value.Month == currentMonth &&
                    r.CompletedAt.Value.Year == currentYear);

            if (organizationId.HasValue)
                query = query.Where(r => r.Case.OrganizationId == organizationId.Value);

            if (userId.HasValue)
                query = query.Where(r => r.FromUserId == userId.Value || r.ToUserId == userId.Value);

            return await query.CountAsync();
        }

        private async Task<int> GetAchievementsRecordedCountAsync(Guid? organizationId, Guid? userId = null)
        {
            var query = _unitOfWork.CaseActivities.AsQueryable()
                .Include(a => a.Case)
                .Where(a => a.ActivityType == ActivityType.Achievement.ToString());

            if (organizationId.HasValue)
                query = query.Where(a => a.Case.OrganizationId == organizationId.Value);

            if (userId.HasValue)
                query = query.Where(a =>
                    a.PerformedById == userId.Value ||
                    a.CreatedById == userId.Value ||
                    a.Case.PrimaryWorkerId == userId.Value);

            return await query.CountAsync();
        }

        private async Task<List<MonthlyStatDto>> GetCasesByMonthAsync(Guid? organizationId, Guid? userId = null)
        {
            var query = ScopeCases(_unitOfWork.Cases.AsQueryable(), organizationId, userId);

            var monthlyData = await query
                .Where(c => c.CreatedAt >= DateTime.UtcNow.AddMonths(-12))
                .GroupBy(c => new { c.CreatedAt.Year, c.CreatedAt.Month })
                .Select(g => new MonthlyStatDto
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    Count = g.Count()
                })
                .OrderBy(m => m.Year)
                .ThenBy(m => m.Month)
                .ToListAsync();

            foreach (var item in monthlyData)
            {
                item.MonthName = new DateTime(item.Year, item.Month, 1).ToString("MMM yyyy");
            }

            return monthlyData;
        }

        private async Task<List<CategoryStatDto>> GetCasesByDisabilityTypeAsync(Guid? organizationId, Guid? userId = null)
        {
            IQueryable<Core.Entities.Case> query = ScopeCases(_unitOfWork.Cases.AsQueryable(), organizationId, userId);

            var cases = await query.Include(c => c.Person).ToListAsync();

            var disabilityData = cases
                .GroupBy(c => c.Person.PrimaryDisability.ToString())
                .Select(g => new { Disability = g.Key, Count = g.Count() })
                .ToList();

            var total = disabilityData.Sum(d => d.Count);

            return disabilityData.Select(d => new CategoryStatDto
            {
                Category = d.Disability,
                Count = d.Count,
                Percentage = total > 0 ? (decimal)d.Count / total * 100 : 0
            }).ToList();
        }

        private async Task<List<CategoryStatDto>> GetServicesByTypeAsync(Guid? organizationId)
        {
            var query = ScopeServices(_unitOfWork.Services.AsQueryable().Where(s => s.IsActive), organizationId);

            var serviceData = await query
                .Include(s => s.ServiceType)
                .GroupBy(s => s.ServiceType != null ? s.ServiceType.Name : "Unknown")
                .Select(g => new { Type = g.Key, Count = g.Count() })
                .ToListAsync();

            var total = serviceData.Sum(s => s.Count);

            return serviceData.Select(s => new CategoryStatDto
            {
                Category = s.Type ?? "Unknown",
                Count = s.Count,
                Percentage = total > 0 ? (decimal)s.Count / total * 100 : 0
            }).ToList();
        }

        private async Task<List<CategoryStatDto>> GetReferralsByStatusAsync(Guid? organizationId)
        {
            var query = ScopeReferrals(_unitOfWork.ServiceReferrals.AsQueryable(), organizationId);

            var referralData = await query
                .GroupBy(r => r.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToListAsync();

            var total = referralData.Sum(r => r.Count);

            return referralData.Select(r => new CategoryStatDto
            {
                Category = r.Status ?? "Unknown",
                Count = r.Count,
                Percentage = total > 0 ? (decimal)r.Count / total * 100 : 0
            }).ToList();
        }

        private async Task<List<UserWorkloadDto>> GetUserWorkloadsAsync(Guid? organizationId, Guid? userId = null)
        {
            var query = _unitOfWork.Users.Query
                .Where(u =>
                    u.Role == UserRole.SocialWorker ||
                    u.Role == UserRole.CaseManager ||
                    u.Role == UserRole.ServiceCoordinator);

            if (organizationId.HasValue)
                query = query.Where(u => u.OrganizationId == organizationId.Value);

            // If specific user, only return their workload
            if (userId.HasValue)
                query = query.Where(u => u.Id == userId.Value);

            var users = await query.ToListAsync();

            var userWorkloads = new List<UserWorkloadDto>();

            foreach (var user in users)
            {
                var activeCasesCount = await _unitOfWork.Cases.AsQueryable()
                    .CountAsync(c =>
                        c.Status == CaseStatus.Open &&
                        (c.PrimaryWorkerId == user.Id || c.Participants.Any(p => p.UserId == user.Id && !p.LeftAt.HasValue)));

                var participantCases = await _unitOfWork.CaseParticipants.AsQueryable()
                    .CountAsync(p => p.UserId == user.Id && !p.LeftAt.HasValue);

                var completedThisMonth = await _unitOfWork.Cases.AsQueryable()
                    .CountAsync(c => c.PrimaryWorkerId == user.Id &&
                        c.Status == CaseStatus.Closed &&
                        c.ClosedDate.HasValue &&
                        c.ClosedDate.Value.Month == DateTime.UtcNow.Month &&
                        c.ClosedDate.Value.Year == DateTime.UtcNow.Year);

                var pendingVisits = await _unitOfWork.Visits.AsQueryable()
                    .Include(v => v.Case)
                    .CountAsync(v => (v.CreatedById == user.Id || v.Case.PrimaryWorkerId == user.Id) &&
                        (v.Status == VisitStatus.Scheduled || v.Status == VisitStatus.InProgress));

                var visitsRecorded = await _unitOfWork.Visits.AsQueryable()
                    .CountAsync(v => v.CreatedById == user.Id);

                var actionsRecorded = await _unitOfWork.CaseActivities.AsQueryable()
                    .CountAsync(a => a.PerformedById == user.Id || a.CreatedById == user.Id);

                var achievementsRecorded = await _unitOfWork.CaseActivities.AsQueryable()
                    .CountAsync(a =>
                        (a.PerformedById == user.Id || a.CreatedById == user.Id) &&
                        a.ActivityType == ActivityType.Achievement.ToString());

                var internalReferralsSent = await _unitOfWork.InternalCaseReferrals.AsQueryable()
                    .CountAsync(r => r.FromUserId == user.Id);

                var internalReferralsReceived = await _unitOfWork.InternalCaseReferrals.AsQueryable()
                    .CountAsync(r => r.ToUserId == user.Id &&
                        r.Status != InternalReferralStatus.Completed &&
                        r.Status != InternalReferralStatus.Cancelled &&
                        r.Status != InternalReferralStatus.ReferredOn);

                var internalReferralsCompleted = await _unitOfWork.InternalCaseReferrals.AsQueryable()
                    .CountAsync(r => r.ToUserId == user.Id && r.Status == InternalReferralStatus.Completed);

                userWorkloads.Add(new UserWorkloadDto
                {
                    UserId = user.Id,
                    UserName = $"{user.FirstName} {user.LastName}",
                    Role = user.Role.ToString(),
                    ActiveCases = activeCasesCount,
                    PendingTasks = pendingVisits,
                    CompletedThisMonth = completedThisMonth,
                    ParticipantCases = participantCases,
                    VisitsRecorded = visitsRecorded,
                    ActionsRecorded = actionsRecorded,
                    AchievementsRecorded = achievementsRecorded,
                    InternalReferralsSent = internalReferralsSent,
                    InternalReferralsReceived = internalReferralsReceived,
                    InternalReferralsCompleted = internalReferralsCompleted,
                    WorkloadScore = activeCasesCount * 10 + pendingVisits * 5 + internalReferralsReceived * 3
                });
            }

            return userWorkloads;
        }

        private async Task<List<OrganizationStatDto>> GetOrganizationStatsAsync(Guid? organizationId = null)
        {
            IQueryable<Core.Entities.Organization> query = _unitOfWork.Organizations.AsQueryable()
                .Include(o => o.Services)
                    .ThenInclude(s => s.ServiceReferrals);

            if (organizationId.HasValue)
                query = query.Where(o => o.Id == organizationId.Value);

            var organizations = await query.ToListAsync();

            return organizations.Select(o => new OrganizationStatDto
            {
                OrganizationId = o.Id,
                OrganizationName = o.Name,
                OrganizationType = o.OrganizationType,
                ServicesOffered = o.Services.Count(s => s.IsActive),
                ActiveReferrals = o.Services.SelectMany(s => s.ServiceReferrals)
                    .Count(r => r.Status == nameof(ReferralStatus.Pending)),
                CompletedReferrals = o.Services.SelectMany(s => s.ServiceReferrals)
                    .Count(r => r.Status == nameof(ReferralStatus.Completed)),
                CompletionRate = CalculateCompletionRate(o.Services.SelectMany(s => s.ServiceReferrals).ToList()),
                AverageWaitTime = 0
            }).ToList();
        }

        private static decimal CalculateCompletionRate(List<Core.Entities.ServiceReferral> referrals)
        {
            if (!referrals.Any()) return 0;

            var completed = referrals.Count(r => r.Status == nameof(ReferralStatus.Completed));
            var total = referrals.Count(r => r.Status != nameof(ReferralStatus.Cancelled));

            return total > 0 ? (decimal)completed / total * 100 : 0;
        }

        private static decimal CalculatePercentage(int value, int total)
        {
            return total > 0 ? (decimal)value / total * 100 : 0;
        }
    }
}
