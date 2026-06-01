using AutoMapper;
using DisabilityServices.Application.DTOs;
using DisabilityServices.Application.DTOs.Request;
using DisabilityServices.Application.Interfaces;
using DisabilityServices.Core.Entities;
using DisabilityServices.Core.Enums;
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
    public class CaseService : ICaseService
    {
        private readonly ICaseRepository _caseRepository;
        private readonly IPersonRepository _personRepository;
        private readonly IServiceRepository _serviceRepository;
        private readonly IAuditService _auditService;
        private readonly IMapper _mapper;
        private readonly ILogger<CaseService> _logger;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IUnitOfWork _unitOfWork;

        public CaseService(
            ICaseRepository caseRepository,
            IPersonRepository personRepository,
            IServiceRepository serviceRepository,
            IAuditService auditService,
            IMapper mapper,
            ILogger<CaseService> logger,
            UserManager<ApplicationUser> userManager,
            IUnitOfWork unitOfWork)
        {
            _caseRepository = caseRepository;
            _personRepository = personRepository;
            _serviceRepository = serviceRepository;
            _auditService = auditService;
            _mapper = mapper;
            _logger = logger;
            _userManager = userManager;
            _unitOfWork = unitOfWork;
        }

        public async Task<PagedResult<CaseDto>> GetCasesForUserAsync(
            Guid userId,
            CaseSearchRequest request,
            CancellationToken cancellationToken = default)
        {
            IEnumerable<Case> cases;
            var currentUser = await _userManager.FindByIdAsync(userId.ToString());

            if (currentUser == null || !currentUser.IsActive)
            {
                throw new UnauthorizedAccessException("Current user was not found or is inactive.");
            }

            var isSuperAdmin = currentUser.Role == UserRole.SuperAdmin;
            var isGlobalAdmin = currentUser.Role == UserRole.Admin && !currentUser.OrganizationId.HasValue;
            var isOrganizationAdmin =
                currentUser.Role == UserRole.OrganizationAdmin ||
                (currentUser.Role == UserRole.Admin && currentUser.OrganizationId.HasValue);

            if ((isSuperAdmin || isGlobalAdmin) && request.OrganizationId.HasValue)
            {
                cases = await _caseRepository.GetByOrganizationIdAsync(request.OrganizationId.Value, cancellationToken);
            }
            else if (isSuperAdmin || isGlobalAdmin)
            {
                cases = await _caseRepository.GetAllAsync(cancellationToken);
            }
            else if (isOrganizationAdmin && currentUser.OrganizationId.HasValue)
            {
                if (request.OrganizationId.HasValue && request.OrganizationId.Value != currentUser.OrganizationId.Value)
                {
                    cases = Enumerable.Empty<Case>();
                }
                else
                {
                    cases = await _caseRepository.GetByOrganizationIdAsync(currentUser.OrganizationId.Value, cancellationToken);
                }
            }
            else
            {
                cases = await _caseRepository.GetByWorkerIdAsync(userId, cancellationToken);
            }

            if (request.PersonId.HasValue)
            {
                cases = cases.Where(c => c.PersonId == request.PersonId.Value);
            }

            if (request.WorkerId.HasValue)
            {
                cases = cases.Where(c => IsWorkerInvolved(c, request.WorkerId.Value));
            }

            // Apply filters
            if (request.Status.HasValue)
            {
                var statusEnum = Enum.Parse<CaseStatus>(request.Status.ToString()!, true);
                cases = cases.Where(c => c.Status == statusEnum);
            }

            if (request.Priority.HasValue)
            {
                var priorityEnum = Enum.Parse<Priority>(request.Priority.ToString()!, true);
                cases = cases.Where(c => c.Priority == priorityEnum);
            }

            if (request.OpenedDateFrom.HasValue)
            {
                cases = cases.Where(c => c.OpenedDate >= request.OpenedDateFrom.Value);
            }

            if (request.OpenedDateTo.HasValue)
            {
                cases = cases.Where(c => c.OpenedDate <= request.OpenedDateTo.Value);
            }

            // Apply search term
            if (!string.IsNullOrEmpty(request.SearchTerm))
            {
                cases = cases.Where(c =>
                    c.CaseNumber.Contains(request.SearchTerm, StringComparison.OrdinalIgnoreCase) ||
                    c.Title.Contains(request.SearchTerm, StringComparison.OrdinalIgnoreCase) ||
                    c.CaseSummary?.Contains(request.SearchTerm, StringComparison.OrdinalIgnoreCase) == true ||
                    c.Person.FirstName.Contains(request.SearchTerm, StringComparison.OrdinalIgnoreCase) ||
                    c.Person.LastName.Contains(request.SearchTerm, StringComparison.OrdinalIgnoreCase));
            }

            var casesList = cases.ToList();
            var totalCount = casesList.Count;

            // Apply pagination
            var pagedCases = casesList
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToList();

            var caseDtos = _mapper.Map<List<CaseDto>>(pagedCases);

            return new PagedResult<CaseDto>
            {
                Items = caseDtos,
                TotalCount = totalCount,
                Page = request.Page,
                PageSize = request.PageSize
            };
        }

        public async Task<CaseDto?> GetCaseByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var caseEntity = await _caseRepository.GetByIdAsync(id, cancellationToken);
            if (caseEntity == null)
                return null;

            return _mapper.Map<CaseDto>(caseEntity);
        }

        public async Task<CaseDto> CreateCaseAsync(
            CreateCaseRequest request,
            Guid currentUserId,
            CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Resolving single case journey for person: {PersonId}", request.PersonId);

            // Verify person exists
            var person = await _personRepository.GetByIdAsync(request.PersonId, cancellationToken);
            if (person == null)
                throw new ArgumentException("Person not found", nameof(request.PersonId));

            // ✅ NEW: Get the PrimaryWorker to extract their OrganizationId
            _logger.LogInformation("Fetching primary worker: {PrimaryWorkerId}", request.PrimaryWorkerId);
            var primaryWorker = await _userManager.FindByIdAsync(request.PrimaryWorkerId.ToString());
            if (primaryWorker == null)
            {
                _logger.LogError("Primary worker not found: {PrimaryWorkerId}", request.PrimaryWorkerId);
                throw new ArgumentException("Primary worker not found", nameof(request.PrimaryWorkerId));
            }

            // ✅ NEW: Validate that PrimaryWorker has an OrganizationId
            if (!primaryWorker.OrganizationId.HasValue)
            {
                _logger.LogError("Primary worker {PrimaryWorkerId} has no organization assigned", request.PrimaryWorkerId);
                throw new ArgumentException(
                    "Primary worker must belong to an organization",
                    nameof(request.PrimaryWorkerId));
            }

            _logger.LogInformation(
                "Primary worker organization: {OrganizationId}",
                primaryWorker.OrganizationId.Value);

            var existingCases = (await _caseRepository.GetByPersonIdAsync(request.PersonId, cancellationToken))
                .OrderByDescending(c => c.OpenedDate)
                .ThenByDescending(c => c.CreatedAt)
                .ToList();

            var existingCase = existingCases.FirstOrDefault(c => c.Status != CaseStatus.Closed)
                ?? existingCases.FirstOrDefault();

            if (existingCase != null)
            {
                var wasClosed = existingCase.Status == CaseStatus.Closed;

                if (wasClosed)
                {
                    existingCase.Status = CaseStatus.Open;
                    existingCase.ClosedDate = null;
                    existingCase.UpdatedById = currentUserId;
                    existingCase.UpdatedAt = DateTime.UtcNow;
                    await _caseRepository.UpdateAsync(existingCase, cancellationToken);
                }

                await EnsureCaseParticipantAsync(existingCase.Id, currentUserId, CaseParticipantRole.Collaborator, "Continued client journey", cancellationToken);
                await EnsureCaseParticipantAsync(existingCase.Id, request.PrimaryWorkerId, CaseParticipantRole.PrimaryWorker, "Primary worker", cancellationToken);
                await AddCaseActivityAsync(
                    existingCase,
                    wasClosed ? "Case reopened" : "Case reused",
                    wasClosed
                        ? "Closed client journey reopened instead of creating a duplicate case."
                        : "Existing client journey reused instead of creating a duplicate case.",
                    ActivityType.Administrative,
                    currentUserId,
                    null,
                    cancellationToken);

                await _unitOfWork.SaveChangesAsync(cancellationToken);

                await _auditService.LogAsync(
                    wasClosed ? "REOPEN_EXISTING_CASE" : "REUSE_EXISTING_CASE",
                    "Cases",
                    existingCase.Id,
                    currentUserId,
                    existingCase.PersonId,
                    null,
                    new { Reason = "Single case per client journey", RequestedTitle = request.Title },
                    null,
                    null,
                    cancellationToken);

                _logger.LogInformation(
                    "Reused existing case {CaseId} for person {PersonId}. WasClosed: {WasClosed}",
                    existingCase.Id,
                    request.PersonId,
                    wasClosed);

                return _mapper.Map<CaseDto>(existingCase);
            }

            // Map request to Case entity
            var caseEntity = _mapper.Map<Case>(request);

            // Generate unique CaseNumber (format: CASE-YYYYMMDD-XXXXX)
            caseEntity.CaseNumber = $"CASE-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..5].ToUpper()}";

            // ✅ NEW: Set OrganizationId from the PrimaryWorker
            caseEntity.OrganizationId = primaryWorker.OrganizationId.Value;

            // Set audit properties
            caseEntity.CreatedById = currentUserId;
            caseEntity.UpdatedById = currentUserId;

            _logger.LogInformation(
                "Saving case to database - OrganizationId: {OrganizationId}, PersonId: {PersonId}",
                caseEntity.OrganizationId,
                caseEntity.PersonId);

            var createdCase = await _caseRepository.AddAsync(caseEntity, cancellationToken);

            await EnsureCaseParticipantAsync(createdCase.Id, currentUserId, CaseParticipantRole.Creator, "Created case", cancellationToken);

            if (request.PrimaryWorkerId != currentUserId)
                await EnsureCaseParticipantAsync(createdCase.Id, request.PrimaryWorkerId, CaseParticipantRole.PrimaryWorker, "Primary worker", cancellationToken);

            await AddCaseActivityAsync(
                createdCase,
                "Case opened",
                "Client journey opened.",
                ActivityType.Administrative,
                currentUserId,
                null,
                cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // Log audit trail
            await _auditService.LogAsync(
                "CREATE",
                "Cases",
                createdCase.Id,
                currentUserId,
                request.PersonId,
                null,
                createdCase,
                null,
                null,
                cancellationToken);

            _logger.LogInformation(
                "Case created successfully: {CaseId} with OrganizationId: {OrganizationId}",
                createdCase.Id,
                createdCase.OrganizationId);

            return _mapper.Map<CaseDto>(createdCase);
        }

        public async Task<CaseDto?> UpdateCaseAsync(
            Guid id,
            UpdateCaseRequest request,
            Guid currentUserId,
            CancellationToken cancellationToken = default)
        {
            var existingCase = await _caseRepository.GetByIdAsync(id, cancellationToken);
            if (existingCase == null)
                return null;

            var oldValues = _mapper.Map<CaseDto>(existingCase);

            // Update properties
            if (request.PrimaryWorkerId.HasValue)
                existingCase.PrimaryWorkerId = request.PrimaryWorkerId.Value;

            if (!string.IsNullOrWhiteSpace(request.Title))
                existingCase.Title = request.Title.Trim();

            if (request.Description != null)
                existingCase.Description = request.Description;

            if (!string.IsNullOrEmpty(request.Status))
                existingCase.Status = Enum.Parse<CaseStatus>(request.Status, true);

            if (!string.IsNullOrEmpty(request.Priority))
                existingCase.Priority = Enum.Parse<Priority>(request.Priority, true);

            if (request.CaseSummary != null)
                existingCase.CaseSummary = request.CaseSummary;

            if (request.Goals != null)
                existingCase.Goals = string.Join(",", request.Goals);

            existingCase.UpdatedById = currentUserId; // Fixed: Use Guid instead of string
            existingCase.UpdatedAt = DateTime.UtcNow; // Set update time

            var updatedCase = await _caseRepository.UpdateAsync(existingCase, cancellationToken);

            await _auditService.LogAsync(
                "UPDATE", "Cases", updatedCase.Id, currentUserId, updatedCase.PersonId,
                oldValues, updatedCase, null, null, cancellationToken);

            await AddCaseActivityAsync(
                updatedCase,
                "Case updated",
                "Case details were updated.",
                ActivityType.Administrative,
                currentUserId,
                null,
                cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Case updated successfully: {CaseId}", updatedCase.Id);

            return _mapper.Map<CaseDto>(updatedCase);
        }

        public async Task<ServiceReferralDto> CreateReferralAsync(
            Guid caseId,
            CreateServiceReferralRequest request,
            Guid currentUserId,
            CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Creating referral for case: {CaseId} to service: {ServiceId}",
                caseId, request.ServiceId);

            // Verify case exists
            var caseEntity = await _caseRepository.GetByIdAsync(caseId, cancellationToken);
            if (caseEntity == null)
                throw new ArgumentException("Case not found", nameof(caseId));

            if (caseEntity.Status == CaseStatus.Closed)
            {
                caseEntity.Status = CaseStatus.Open;
                caseEntity.ClosedDate = null;
                caseEntity.UpdatedById = currentUserId;
                caseEntity.UpdatedAt = DateTime.UtcNow;
            }

            // Verify service exists
            var service = await _serviceRepository.GetByIdAsync(request.ServiceId, cancellationToken);
            if (service == null)
                throw new ArgumentException("Service not found", nameof(request.ServiceId));

            var referral = _mapper.Map<ServiceReferral>(request);
            referral.CaseId = caseId;
            referral.PersonId = caseEntity.PersonId; // Fixed: Add PersonId
            referral.ReferredById = currentUserId; // Fixed: Use correct property name
            referral.CreatedById = currentUserId; // Fixed: Use Guid instead of string
            referral.UpdatedById = currentUserId; // Fixed: Use Guid instead of string
            referral.CreatedAt = DateTime.UtcNow;
            referral.UpdatedAt = DateTime.UtcNow;

            // Add referral to case using correct collection name
            caseEntity.ServiceReferrals.Add(referral); // Fixed: Use ServiceReferrals instead of Referrals
            await _caseRepository.UpdateAsync(caseEntity, cancellationToken);

            await AddCaseActivityAsync(
                caseEntity,
                $"Service referral added: {service.Name}",
                request.Notes ?? "Service referral recorded on the client journey.",
                ActivityType.Referral,
                currentUserId,
                referral.Id,
                cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            await _auditService.LogAsync(
                "CREATE_REFERRAL", "ServiceReferrals", referral.Id, currentUserId, caseEntity.PersonId,
                null, referral, null, null, cancellationToken);

            _logger.LogInformation("Referral created successfully: {ReferralId}", referral.Id);

            return _mapper.Map<ServiceReferralDto>(referral);
        }

        public async Task CloseCaseAsync(
            Guid id,
            string reason,
            Guid currentUserId,
            CancellationToken cancellationToken = default)
        {
            var caseEntity = await _caseRepository.GetByIdAsync(id, cancellationToken);
            if (caseEntity == null)
                throw new ArgumentException("Case not found", nameof(id));

            var hasOpenInternalReferrals = _unitOfWork.InternalCaseReferrals.AsQueryable()
                .Any(r =>
                    r.CaseId == id &&
                    r.Status != InternalReferralStatus.Completed &&
                    r.Status != InternalReferralStatus.Cancelled);

            if (hasOpenInternalReferrals)
                throw new InvalidOperationException("This case still has open internal referrals. Complete or cancel them before closing the case.");

            var hasOpenServiceReferrals = _unitOfWork.ServiceReferrals.AsQueryable()
                .Any(r =>
                    r.CaseId == id &&
                    r.Status != "Completed" &&
                    r.Status != "Cancelled" &&
                    r.Status != "Rejected");

            if (hasOpenServiceReferrals)
                throw new InvalidOperationException("This case still has open service referrals. Complete, cancel, or reject them before closing the case.");

            caseEntity.Status = CaseStatus.Closed;
            caseEntity.ClosedDate = DateTime.UtcNow;
            caseEntity.UpdatedById = currentUserId; // Fixed: Use Guid instead of string
            caseEntity.UpdatedAt = DateTime.UtcNow; // Set update time

            await _caseRepository.UpdateAsync(caseEntity, cancellationToken);

            await AddCaseActivityAsync(
                caseEntity,
                "Case closed",
                string.IsNullOrWhiteSpace(reason) ? "Client journey closed." : reason,
                ActivityType.Administrative,
                currentUserId,
                null,
                cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            await _auditService.LogAsync(
                "CLOSE_CASE", "Cases", id, currentUserId, caseEntity.PersonId,
                null, new { Reason = reason }, null, null, cancellationToken);

            _logger.LogInformation("Case closed: {CaseId}, Reason: {Reason}", id, reason);
        }

        public async Task ReopenCaseAsync(
            Guid id,
            string reason,
            Guid currentUserId,
            CancellationToken cancellationToken = default)
        {
            var caseEntity = await _caseRepository.GetByIdAsync(id, cancellationToken);
            if (caseEntity == null)
                throw new ArgumentException("Case not found", nameof(id));

            if (caseEntity.Status != CaseStatus.Closed)
                throw new InvalidOperationException("Only closed cases can be reopened.");

            caseEntity.Status = CaseStatus.Open;
            caseEntity.ClosedDate = null;
            caseEntity.UpdatedById = currentUserId;
            caseEntity.UpdatedAt = DateTime.UtcNow;

            await _caseRepository.UpdateAsync(caseEntity, cancellationToken);

            await AddCaseActivityAsync(
                caseEntity,
                "Case reopened",
                string.IsNullOrWhiteSpace(reason) ? "Client journey reopened." : reason,
                ActivityType.Administrative,
                currentUserId,
                null,
                cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            await _auditService.LogAsync(
                "REOPEN_CASE", "Cases", id, currentUserId, caseEntity.PersonId,
                null, new { Reason = reason }, null, null, cancellationToken);

            _logger.LogInformation("Case reopened: {CaseId}, Reason: {Reason}", id, reason);
        }

        public async Task<IEnumerable<CaseDto>> GetOverdueCasesAsync(
            int daysSinceUpdate,
            CancellationToken cancellationToken = default)
        {
            var cutoffDate = DateTime.UtcNow.AddDays(-daysSinceUpdate);
            var overdueCases = await _caseRepository.GetOverdueCasesAsync(cutoffDate, cancellationToken);

            return _mapper.Map<IEnumerable<CaseDto>>(overdueCases);
        }

        public async Task<DashboardStatsDto> GetDashboardStatsAsync(
            Guid userId,
            string userRole,
            Guid? organizationId,
            CancellationToken cancellationToken = default)
        {
            IEnumerable<Case> cases;
            int totalClients;

            if ((userRole == "OrganizationAdmin" || userRole == "SuperAdmin") && organizationId.HasValue)
            {
                // Admin sees all cases in the organization
                cases = await _caseRepository.GetByOrganizationIdAsync(organizationId.Value, cancellationToken);

                // Count all clients assigned to workers in this organization
                var orgUserIds = _userManager.Users
                    .Where(u => u.OrganizationId == organizationId.Value && u.IsActive)
                    .Select(u => u.Id)
                    .ToHashSet();

                var allPersons = await _personRepository.GetAllAsync(cancellationToken);
                totalClients = allPersons.Count(p =>
                    (p.AssignedWorkerId.HasValue && orgUserIds.Contains(p.AssignedWorkerId.Value)) ||
                    (p.CreatedById.HasValue && orgUserIds.Contains(p.CreatedById.Value)));
            }
            else
            {
                // Worker sees only their assigned cases
                cases = await _caseRepository.GetByWorkerIdAsync(userId, cancellationToken);

                // Count clients assigned to this worker
                var assignedPersons = await _personRepository.GetByAssignedWorkerAsync(userId, cancellationToken);
                totalClients = assignedPersons.Count();
            }

            var casesList = cases.ToList();

            return new DashboardStatsDto
            {
                TotalClients = totalClients,
                TotalCases = casesList.Count,
                ActiveCases = casesList.Count(c => c.Status != CaseStatus.Closed),
                OverdueCases = casesList.Count(c =>
                    c.Status != CaseStatus.Closed &&
                    c.UpdatedAt < DateTime.UtcNow.AddDays(-30))
            };
        }

        private async Task EnsureCaseParticipantAsync(
            Guid caseId,
            Guid userId,
            CaseParticipantRole role,
            string notes,
            CancellationToken cancellationToken)
        {
            var participant = await _unitOfWork.CaseParticipants.AsQueryable()
                .FirstOrDefaultAsync(p => p.CaseId == caseId && p.UserId == userId, cancellationToken);

            if (participant != null)
            {
                if (participant.LeftAt.HasValue)
                    participant.LeftAt = null;

                if ((int)role < (int)participant.Role)
                    participant.Role = role;

                participant.Notes = string.IsNullOrWhiteSpace(participant.Notes) ? notes : participant.Notes;
                participant.UpdatedById = userId;
                await _unitOfWork.CaseParticipants.UpdateAsync(participant, cancellationToken);
                return;
            }

            await _unitOfWork.CaseParticipants.AddAsync(new CaseParticipant
            {
                CaseId = caseId,
                UserId = userId,
                Role = role,
                Notes = notes,
                CreatedById = userId,
                UpdatedById = userId
            }, cancellationToken);
        }

        private static bool IsWorkerInvolved(Case caseEntity, Guid workerId)
        {
            return caseEntity.PrimaryWorkerId == workerId ||
                caseEntity.Participants.Any(p => p.UserId == workerId && !p.LeftAt.HasValue) ||
                caseEntity.CaseActivities.Any(a => a.PerformedById == workerId || a.CreatedById == workerId) ||
                caseEntity.InternalReferrals.Any(r => r.ToUserId == workerId || r.FromUserId == workerId);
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
    }
}
