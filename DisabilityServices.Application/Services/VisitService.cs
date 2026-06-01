using AutoMapper;
using DisabilityServices.Application.DTOs;
using DisabilityServices.Application.Interfaces;
using DisabilityServices.Core.Entities;
using DisabilityServices.Core.Enums;
using DisabilityServices.Core.Interfaces;
using DisabilityServices.Core.Interfaces.Repositories;
using DisabilityServices.Core.Interfaces.Services;
using DisabilityServices.Core.Models.Common;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DisabilityServices.Application.Services
{
    public class VisitService : IVisitService
    {
        private readonly IVisitRepository _visitRepository;
        private readonly IPersonRepository _personRepository;
        private readonly ICaseRepository _caseRepository;
        private readonly IServiceRepository _serviceRepository;
        private readonly IAuditService _auditService;
        private readonly IMapper _mapper;
        private readonly ILogger<VisitService> _logger;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IUnitOfWork _unitOfWork;

        public VisitService(
            IVisitRepository visitRepository,
            IPersonRepository personRepository,
            ICaseRepository caseRepository,
            IServiceRepository serviceRepository,
            IAuditService auditService,
            IMapper mapper,
            ILogger<VisitService> logger,
            UserManager<ApplicationUser> userManager,
            IUnitOfWork unitOfWork)
        {
            _visitRepository = visitRepository;
            _personRepository = personRepository;
            _caseRepository = caseRepository;
            _serviceRepository = serviceRepository;
            _auditService = auditService;
            _mapper = mapper;
            _logger = logger;
            _userManager = userManager;
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// The simplified "one form" visit creation.
        /// Auto-creates Person (if new), Case (if none exists), ServiceReferral, and Visit.
        /// </summary>
        public async Task<QuickVisitResultDto> QuickCreateAsync(
            QuickVisitRequest request,
            Guid currentUserId,
            CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("QuickCreate visit started by user {UserId}", currentUserId);

            var result = new QuickVisitResultDto();

            // Get the current user for organization context
            var currentUser = await _userManager.FindByIdAsync(currentUserId.ToString());
            if (currentUser == null)
                throw new UnauthorizedAccessException("Current user not found");

            if (!currentUser.OrganizationId.HasValue)
                throw new InvalidOperationException("Current user must belong to an organization");

            // =====================================================================
            // Step 1: Resolve or create Person
            // =====================================================================
            Person person;

            if (request.IsNewPerson)
            {
                if (string.IsNullOrWhiteSpace(request.FirstName) || string.IsNullOrWhiteSpace(request.LastName))
                    throw new ArgumentException("First name and last name are required for new clients");

                person = new Person
                {
                    FirstName = request.FirstName.Trim(),
                    LastName = request.LastName.Trim(),
                    PhoneNumber = request.Phone?.Trim(),
                    Email = request.Email?.Trim(),
                    IdentityNumber = request.IdNumber?.Trim() ?? string.Empty,
                    AssignedWorkerId = currentUserId,
                    CreatedById = currentUserId,
                    UpdatedById = currentUserId
                };

                person = await _personRepository.AddAsync(person, cancellationToken);
                result.PersonWasCreated = true;

                _logger.LogInformation("Auto-created person {PersonId}: {Name}", person.Id, $"{person.FirstName} {person.LastName}");
            }
            else
            {
                if (!request.PersonId.HasValue)
                    throw new ArgumentException("Person ID is required for existing clients");

                person = await _personRepository.GetByIdAsync(request.PersonId.Value, cancellationToken)
                    ?? throw new ArgumentException("Client not found");
            }

            result.PersonId = person.Id;
            result.PersonName = $"{person.FirstName} {person.LastName}";

            // =====================================================================
            // Step 2: Find or create Case
            // =====================================================================
            Case caseEntity;
            var existingCases = (await _caseRepository.GetByPersonIdAsync(person.Id, cancellationToken))
                .OrderByDescending(c => c.OpenedDate)
                .ThenByDescending(c => c.CreatedAt)
                .ToList();
            var activeCase = existingCases.FirstOrDefault(c => c.Status != CaseStatus.Closed);
            var closedCase = activeCase == null ? existingCases.FirstOrDefault() : null;

            if (activeCase != null)
            {
                caseEntity = activeCase;
                result.CaseWasCreated = false;
                _logger.LogInformation("Using existing case {CaseId} for person {PersonId}", caseEntity.Id, person.Id);
            }
            else if (closedCase != null)
            {
                caseEntity = closedCase;
                caseEntity.Status = CaseStatus.Open;
                caseEntity.ClosedDate = null;
                caseEntity.UpdatedById = currentUserId;
                caseEntity.UpdatedAt = DateTime.UtcNow;
                await _caseRepository.UpdateAsync(caseEntity, cancellationToken);
                result.CaseWasCreated = false;

                await AddCaseActivityAsync(
                    caseEntity,
                    "Case reopened from visit",
                    "Closed client journey reopened because a new assistance visit was recorded.",
                    ActivityType.OfficeVisit,
                    currentUserId,
                    null,
                    cancellationToken);

                _logger.LogInformation("Reopened existing case {CaseId} for person {PersonId}", caseEntity.Id, person.Id);
            }
            else
            {
                var personName = $"{person.FirstName} {person.LastName}";
                caseEntity = new Case
                {
                    PersonId = person.Id,
                    PrimaryWorkerId = currentUserId,
                    OrganizationId = currentUser.OrganizationId.Value,
                    CaseNumber = $"CASE-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..5].ToUpper()}",
                    Title = $"{personName} - Services Case",
                    Description = $"Case for {personName}, created from visit on {DateTime.Today:dd MMM yyyy}",
                    Status = CaseStatus.Open,
                    Priority = Priority.Medium,
                    OpenedDate = DateTime.Today,
                    CreatedById = currentUserId,
                    UpdatedById = currentUserId
                };

                caseEntity = await _caseRepository.AddAsync(caseEntity, cancellationToken);
                result.CaseWasCreated = true;

                _logger.LogInformation("Auto-created case {CaseId} for person {PersonId}", caseEntity.Id, person.Id);

                await AddCaseActivityAsync(
                    caseEntity,
                    "Case opened from visit",
                    "Client journey opened automatically from a recorded assistance visit.",
                    ActivityType.OfficeVisit,
                    currentUserId,
                    null,
                    cancellationToken);
            }

            result.CaseId = caseEntity.Id;
            result.CaseNumber = caseEntity.CaseNumber;

            await EnsureVisitParticipantAsync(caseEntity.Id, currentUserId, cancellationToken);

            // =====================================================================
            // Step 3: Find matching Service and optionally create ServiceReferral
            // =====================================================================
            Guid? serviceReferralId = null;

            Service? matchingService;

            if (request.ServiceId.HasValue)
            {
                matchingService = await _unitOfWork.Services.AsQueryable()
                    .FirstOrDefaultAsync(s => s.Id == request.ServiceId.Value && s.IsActive, cancellationToken);

                if (matchingService == null)
                    throw new ArgumentException("Selected service was not found or is inactive");
            }
            else
            {
                // Backward compatibility for older clients: find a service matching the selected service type.
                var services = await _serviceRepository.FindAsync(
                    s => s.ServiceTypeId == request.ServiceTypeId && s.IsActive,
                    cancellationToken);
                matchingService = services.FirstOrDefault();
            }

            var selectedServiceTypeId = matchingService?.ServiceTypeId ?? request.ServiceTypeId;

            if (matchingService != null)
            {
                // Create a service referral automatically
                var referral = new ServiceReferral
                {
                    Id = Guid.NewGuid(),
                    PersonId = person.Id,
                    ServiceId = matchingService.Id,
                    CaseId = caseEntity.Id,
                    ReferredById = currentUserId,
                    ReferralDate = DateTime.UtcNow,
                    Status = "Completed",
                    Priority = "Medium",
                    Urgency = "Normal",
                    ReferralReason = $"Client visit - {request.AssessmentNotes ?? "Service provided"}",
                    ConsentProvided = true,
                    ConsentDate = DateTime.UtcNow,
                    ActualServiceDate = request.VisitDate,
                    Outcome = request.Results,
                    ReceivingOrganizationId = currentUser.OrganizationId.Value,
                    ReferringOrganizationId = currentUser.OrganizationId.Value,
                    ReferringUserId = currentUserId,
                    CreatedById = currentUserId,
                    UpdatedById = currentUserId
                };

                await _unitOfWork.ServiceReferrals.AddAsync(referral, cancellationToken);
                serviceReferralId = referral.Id;

                await AddCaseActivityAsync(
                    caseEntity,
                    $"Service recorded: {matchingService.Name}",
                    request.AssessmentNotes ?? "Service recorded from client assistance visit.",
                    ActivityType.ServiceDelivery,
                    currentUserId,
                    referral.Id,
                    cancellationToken);

                _logger.LogInformation("Auto-created service referral for service {ServiceId}", matchingService.Id);
            }

            result.ServiceReferralId = serviceReferralId;

            // =====================================================================
            // Step 4: Create Visit record
            // =====================================================================
            var nextAction = Enum.TryParse<NextAction>(request.NextAction, out var parsedAction)
                ? parsedAction : NextAction.None;

            var visit = new Visit
            {
                PersonId = person.Id,
                CaseId = caseEntity.Id,
                ServiceId = matchingService?.Id,
                ServiceTypeId = selectedServiceTypeId,
                ServiceReferralId = serviceReferralId,
                VisitDate = request.VisitDate,
                Status = VisitStatus.Completed,
                Location = request.Location?.Trim(),
                AssessmentNotes = request.AssessmentNotes?.Trim(),
                Results = request.Results?.Trim(),
                NextAction = nextAction,
                ReferralNotes = request.ReferralNotes?.Trim(),
                FollowUpDate = request.FollowUpDate,
                CompletedDate = DateTime.UtcNow,
                CreatedById = currentUserId,
                UpdatedById = currentUserId
            };

            try
            {
                var createdVisit = await _visitRepository.AddAsync(visit, cancellationToken);

                // Reload with includes for the response
                var fullVisit = await _visitRepository.GetByIdAsync(createdVisit.Id, cancellationToken);
                result.Visit = _mapper.Map<VisitDto>(fullVisit);

                await _auditService.LogAsync(
                    "QUICK_CREATE_VISIT", "Visits", createdVisit.Id, currentUserId, person.Id,
                    null, createdVisit, null, null, cancellationToken);

                await AddCaseActivityAsync(
                    caseEntity,
                    $"Visit recorded: {request.VisitDate:dd MMM yyyy}",
                    request.Results ?? request.AssessmentNotes ?? "Client assistance visit recorded.",
                    ActivityType.OfficeVisit,
                    currentUserId,
                    serviceReferralId,
                    cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                _logger.LogInformation("QuickCreate visit completed: Visit {VisitId}, Person {PersonId}, Case {CaseId}",
                    createdVisit.Id, person.Id, caseEntity.Id);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "QuickCreate visit failed for person {PersonId} and case {CaseId}", person.Id, caseEntity.Id);
                throw;
            }
        }

        private async Task EnsureVisitParticipantAsync(Guid caseId, Guid userId, CancellationToken cancellationToken)
        {
            var existingParticipant = await _unitOfWork.CaseParticipants.AsQueryable()
                .FirstOrDefaultAsync(p => p.CaseId == caseId && p.UserId == userId, cancellationToken);

            if (existingParticipant != null)
            {
                if (existingParticipant.LeftAt.HasValue)
                {
                    existingParticipant.LeftAt = null;
                    existingParticipant.UpdatedById = userId;
                    await _unitOfWork.CaseParticipants.UpdateAsync(existingParticipant, cancellationToken);
                    await _unitOfWork.SaveChangesAsync(cancellationToken);
                }

                return;
            }

            await _unitOfWork.CaseParticipants.AddAsync(new CaseParticipant
            {
                CaseId = caseId,
                UserId = userId,
                Role = CaseParticipantRole.Collaborator,
                Notes = "Recorded client assistance",
                CreatedById = userId,
                UpdatedById = userId
            }, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        private async Task AddCaseActivityAsync(
            Case caseEntity,
            string title,
            string description,
            ActivityType activityType,
            Guid performedById,
            Guid? relatedServiceReferralId,
            CancellationToken cancellationToken)
        {
            await _unitOfWork.CaseActivities.AddAsync(new CaseActivity
            {
                CaseId = caseEntity.Id,
                ActivityType = activityType.ToString(),
                Title = title,
                Description = description,
                ActivityDate = DateTime.UtcNow,
                CompletedDate = DateTime.UtcNow,
                Status = ActivityStatus.Completed.ToString(),
                Priority = ActivityPriority.Normal.ToString(),
                PerformedById = performedById,
                RelatedPersonId = caseEntity.PersonId,
                RelatedServiceReferralId = relatedServiceReferralId,
                CreatedById = performedById,
                UpdatedById = performedById
            }, cancellationToken);
        }

        public async Task<VisitDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var visit = await _visitRepository.GetByIdAsync(id, cancellationToken);
            if (visit == null) return null;
            return _mapper.Map<VisitDto>(visit);
        }

        public async Task<PagedResult<VisitSummaryDto>> SearchVisitsAsync(
            VisitSearchRequest request,
            Guid currentUserId,
            CancellationToken cancellationToken = default)
        {
            IEnumerable<Visit> visits;

            if (request.CaseId.HasValue)
            {
                visits = await _visitRepository.GetByCaseIdAsync(request.CaseId.Value, cancellationToken);
            }
            else if (request.PersonId.HasValue)
            {
                visits = await _visitRepository.GetByPersonIdAsync(request.PersonId.Value, cancellationToken);
            }
            else if (request.DateFrom.HasValue && request.DateTo.HasValue)
            {
                visits = await _visitRepository.GetByDateRangeAsync(request.DateFrom.Value, request.DateTo.Value, cancellationToken);
            }
            else
            {
                visits = await _visitRepository.GetAllAsync(cancellationToken);
            }

            // Apply filters
            if (!string.IsNullOrEmpty(request.Status) && Enum.TryParse<VisitStatus>(request.Status, out var statusEnum))
            {
                visits = visits.Where(v => v.Status == statusEnum);
            }

            if (request.ServiceTypeId.HasValue)
            {
                visits = visits.Where(v => v.ServiceTypeId == request.ServiceTypeId.Value);
            }

            if (!string.IsNullOrEmpty(request.SearchTerm))
            {
                visits = visits.Where(v =>
                    (v.Person?.FirstName?.Contains(request.SearchTerm, StringComparison.OrdinalIgnoreCase) == true) ||
                    (v.Person?.LastName?.Contains(request.SearchTerm, StringComparison.OrdinalIgnoreCase) == true) ||
                    (v.Location?.Contains(request.SearchTerm, StringComparison.OrdinalIgnoreCase) == true));
            }

            var visitsList = visits.ToList();
            var totalCount = visitsList.Count;

            var pagedVisits = visitsList
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToList();

            return new PagedResult<VisitSummaryDto>
            {
                Items = _mapper.Map<List<VisitSummaryDto>>(pagedVisits),
                TotalCount = totalCount,
                Page = request.Page,
                PageSize = request.PageSize
            };
        }

        public async Task<IEnumerable<VisitSummaryDto>> GetTodaysVisitsAsync(
            Guid currentUserId,
            CancellationToken cancellationToken = default)
        {
            var visits = await _visitRepository.GetTodaysVisitsAsync(currentUserId, cancellationToken);
            return _mapper.Map<IEnumerable<VisitSummaryDto>>(visits);
        }

        public async Task<IEnumerable<VisitSummaryDto>> GetByPersonIdAsync(
            Guid personId,
            CancellationToken cancellationToken = default)
        {
            var visits = await _visitRepository.GetByPersonIdAsync(personId, cancellationToken);
            return _mapper.Map<IEnumerable<VisitSummaryDto>>(visits);
        }

        public async Task<VisitDto?> UpdateAsync(
            Guid id,
            UpdateVisitRequest request,
            Guid currentUserId,
            CancellationToken cancellationToken = default)
        {
            var visit = await _visitRepository.GetByIdAsync(id, cancellationToken);
            if (visit == null) return null;

            if (!string.IsNullOrEmpty(request.Status) && Enum.TryParse<VisitStatus>(request.Status, out var status))
            {
                visit.Status = status;
                if (status == VisitStatus.Completed && !visit.CompletedDate.HasValue)
                    visit.CompletedDate = DateTime.UtcNow;
            }

            if (request.AssessmentNotes != null)
                visit.AssessmentNotes = request.AssessmentNotes;

            if (request.Results != null)
                visit.Results = request.Results;

            if (!string.IsNullOrEmpty(request.NextAction) && Enum.TryParse<NextAction>(request.NextAction, out var nextAction))
                visit.NextAction = nextAction;

            if (request.ReferralNotes != null)
                visit.ReferralNotes = request.ReferralNotes;

            if (request.FollowUpDate.HasValue)
                visit.FollowUpDate = request.FollowUpDate;

            if (request.CompletedDate.HasValue)
                visit.CompletedDate = request.CompletedDate;

            visit.UpdatedById = currentUserId;

            var updated = await _visitRepository.UpdateAsync(visit, cancellationToken);
            var fullVisit = await _visitRepository.GetByIdAsync(updated.Id, cancellationToken);
            return _mapper.Map<VisitDto>(fullVisit);
        }
    }
}
