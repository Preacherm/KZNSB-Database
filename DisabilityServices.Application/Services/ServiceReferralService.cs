using AutoMapper;
using DisabilityServices.Application.DTOs;
using DisabilityServices.Application.Interfaces;
using DisabilityServices.Core.Entities;
using DisabilityServices.Core.Enums;
using DisabilityServices.Core.Exceptions;
using DisabilityServices.Core.Interfaces;
using DisabilityServices.Core.Interfaces.Services;
using DisabilityServices.Core.Models;
using DisabilityServices.Core.Models.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace DisabilityServices.Application.Services
{
    public class ServiceReferralService : IServiceReferralService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<ServiceReferralService> _logger;
        private readonly IAuditService _auditService;
        private readonly ICurrentUserService _currentUserService;

        public ServiceReferralService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<ServiceReferralService> logger,
            IAuditService auditService,
            ICurrentUserService currentUserService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
            _auditService = auditService;
            _currentUserService = currentUserService;
        }

        public async Task<PagedResult<ServiceReferralDto>> SearchReferralsAsync(ServiceReferralSearchDto searchDto)
        {
            var query = _unitOfWork.ServiceReferrals.AsQueryable()
                .Include(sr => sr.Case)
                    .ThenInclude(c => c.Person)
                .Include(sr => sr.Service)
                    .ThenInclude(s => s.ProviderOrganization)
                .Include(sr => sr.ReceivingOrganization)
                .Include(sr => sr.ReferringOrganization)
                .Include(sr => sr.ReferredBy)
                .AsQueryable();

            // Apply filters
            if (searchDto.CaseId.HasValue)
                query = query.Where(sr => sr.CaseId == searchDto.CaseId.Value);

            if (searchDto.ServiceId.HasValue)
                query = query.Where(sr => sr.ServiceId == searchDto.ServiceId.Value);

            if (searchDto.ReceivingOrganizationId.HasValue)
                query = query.Where(sr =>
                    sr.ReceivingOrganizationId == searchDto.ReceivingOrganizationId.Value ||
                    sr.Service.OrganizationId == searchDto.ReceivingOrganizationId.Value);

            if (!string.IsNullOrWhiteSpace(searchDto.Status))
                query = query.Where(sr => sr.Status == searchDto.Status);

            if (!string.IsNullOrWhiteSpace(searchDto.Priority))
                query = query.Where(sr => sr.Priority == searchDto.Priority);

            if (searchDto.ReferralDateFrom.HasValue)
                query = query.Where(sr => sr.ReferralDate >= searchDto.ReferralDateFrom.Value);

            if (searchDto.ReferralDateTo.HasValue)
                query = query.Where(sr => sr.ReferralDate <= searchDto.ReferralDateTo.Value);

            if (searchDto.OverdueOnly == true)
            {
                var overdueDate = DateTime.UtcNow.AddDays(-30); // Configurable
                query = query.Where(sr =>
                    sr.Status == ReferralStatus.Pending.ToString() &&
                    sr.ReferralDate < overdueDate);
            }

            var totalCount = await query.CountAsync();

            var referrals = await query
                .OrderByDescending(sr => sr.ReferralDate)
                .Skip((searchDto.Page - 1) * searchDto.PageSize)
                .Take(searchDto.PageSize)
                .ToListAsync();

            var referralDtos = _mapper.Map<List<ServiceReferralDto>>(referrals);

            return new PagedResult<ServiceReferralDto>
            {
                Items = referralDtos,
                TotalCount = totalCount,
                Page = searchDto.Page,
                PageSize = searchDto.PageSize
            };
        }

        public async Task<ServiceReferralDto?> GetReferralByIdAsync(Guid id)
        {
            var referral = await _unitOfWork.ServiceReferrals.AsQueryable()
                .Include(sr => sr.Case)
                    .ThenInclude(c => c.Person)
                .Include(sr => sr.Service)
                    .ThenInclude(s => s.ProviderOrganization)
                .Include(sr => sr.ReceivingOrganization)
                .Include(sr => sr.ReferringOrganization)
                .Include(sr => sr.ReferredBy)
                .FirstOrDefaultAsync(sr => sr.Id == id);

            if (referral == null)
                return null;

            await _auditService.LogAsync(
                AuditAction.Read.ToString(),
                "ServiceReferral",
                id,
                $"Service referral for case {referral.Case.CaseNumber} accessed",
                _currentUserService.UserId);

            return _mapper.Map<ServiceReferralDto>(referral);
        }

        public async Task<ServiceReferralDto> CreateReferralAsync(CreateServiceReferralDto createDto, Guid userId)
        {
            // Validate case exists and user has access
            var caseEntity = await _unitOfWork.Cases.AsQueryable()
                .Include(c => c.Person)
                .FirstOrDefaultAsync(c => c.Id == createDto.CaseId);

            if (caseEntity == null)
                throw new NotFoundException($"Case with ID {createDto.CaseId} not found");

            if (caseEntity.Status == CaseStatus.Closed)
            {
                caseEntity.Status = CaseStatus.Open;
                caseEntity.ClosedDate = null;
                caseEntity.UpdatedAt = DateTime.UtcNow;
                caseEntity.UpdatedById = userId;

                await AddCaseActivityAsync(
                    caseEntity,
                    "Case reopened from service referral",
                    "Closed client journey reopened because a new service referral was created.",
                    ActivityType.Referral,
                    userId,
                    null);
            }

            // Validate service exists and is active
            var service = await _unitOfWork.Services.GetByIdAsync(createDto.ServiceId);
            if (service == null)
                throw new NotFoundException($"Service with ID {createDto.ServiceId} not found");

            if (!service.IsActive)
                throw new BusinessException("Cannot refer to inactive service");

            // Check for existing active referral
            var existingReferral = await _unitOfWork.ServiceReferrals.AsQueryable()
                .AnyAsync(sr => sr.CaseId == createDto.CaseId &&
                              sr.ServiceId == createDto.ServiceId &&
                              (sr.Status == ReferralStatus.Pending.ToString() || sr.Status == ReferralStatus.InProgress.ToString()));

            if (existingReferral)
                throw new BusinessException("Active referral already exists for this case and service");

            // Check consent if required
            if (!createDto.ConsentProvided)
                throw new BusinessException("Consent is required for service referral");

            var referral = _mapper.Map<ServiceReferral>(createDto);
            referral.Id = Guid.NewGuid();
            referral.PersonId = caseEntity.PersonId;
            referral.ReferredById = userId;
            referral.ReferringUserId = userId;
            referral.ReferringOrganizationId = caseEntity.OrganizationId;
            referral.ReceivingOrganizationId = createDto.ReceivingOrganizationId == Guid.Empty
                ? service.ProviderOrganizationId
                : createDto.ReceivingOrganizationId;
            referral.ReferralDate = DateTime.UtcNow;
            referral.ReferralNumber = $"EXT-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";
            referral.Status = ReferralStatus.Pending.ToString();
            referral.Urgency = createDto.Urgency;
            referral.ConsentDate = createDto.ConsentProvided ? DateTime.UtcNow : null;
            referral.CreatedAt = DateTime.UtcNow;
            referral.UpdatedAt = DateTime.UtcNow;
            referral.CreatedById = userId;
            referral.UpdatedById = userId;

            await _unitOfWork.ServiceReferrals.AddAsync(referral);
            await AddCaseActivityAsync(
                caseEntity,
                $"Service referral created: {service.Name}",
                createDto.ReferralReason,
                ActivityType.Referral,
                userId,
                referral.Id);
            await _unitOfWork.SaveChangesAsync();

            await _auditService.LogAsync(
                AuditAction.Create.ToString(),
                "ServiceReferral",
                referral.Id,
                $"External transfer created for case {caseEntity.CaseNumber} to service {service.Name}",
                userId);

            _logger.LogInformation(
                "Service referral {ReferralId} created for case {CaseId} by user {UserId}",
                referral.Id, createDto.CaseId, userId);

            return await GetReferralByIdAsync(referral.Id) ??
                throw new InvalidOperationException("Failed to retrieve created referral");
        }

        public async Task<ServiceReferralDto> UpdateReferralAsync(Guid id, UpdateServiceReferralDto updateDto, Guid userId)
        {
            var referral = await _unitOfWork.ServiceReferrals.AsQueryable()
                .Include(sr => sr.Case)
                .Include(sr => sr.Service)
                .FirstOrDefaultAsync(sr => sr.Id == id);

            if (referral == null)
                throw new NotFoundException($"Service referral with ID {id} not found");

            var originalStatus = referral.Status;

            // Update referral properties
            _mapper.Map(updateDto, referral);
            referral.UpdatedAt = DateTime.UtcNow;
            referral.UpdatedById = userId;

            // Auto-set completion date when status becomes completed
            if (updateDto.Status == ReferralStatus.Completed.ToString() && referral.CompletedDate == null)
                referral.CompletedDate = DateTime.UtcNow;

            await AddCaseActivityAsync(
                referral.Case,
                $"Service referral updated: {referral.Service.Name}",
                $"Status changed from {originalStatus} to {updateDto.Status}. {updateDto.Outcome ?? updateDto.Notes ?? string.Empty}".Trim(),
                updateDto.Status == ReferralStatus.Completed.ToString() ? ActivityType.ServiceDelivery : ActivityType.Referral,
                userId,
                referral.Id);

            await _unitOfWork.SaveChangesAsync();

            await _auditService.LogAsync(
                AuditAction.Update.ToString(),
                "ServiceReferral",
                id,
                $"Service referral status changed from {originalStatus} to {updateDto.Status}",
                userId);

            _logger.LogInformation(
                "Service referral {ReferralId} updated by user {UserId}",
                id, userId);

            return await GetReferralByIdAsync(id) ??
                throw new InvalidOperationException("Failed to retrieve updated referral");
        }

        public async Task<bool> CancelReferralAsync(Guid id, Guid userId, string reason)
        {
            var referral = await _unitOfWork.ServiceReferrals.GetByIdAsync(id);
            if (referral == null)
                return false;

            if (referral.Status == ReferralStatus.Completed.ToString() || referral.Status == ReferralStatus.Cancelled.ToString())
                throw new BusinessException("Cannot cancel completed or already cancelled referral");

            referral.Status = ReferralStatus.Cancelled.ToString();
            referral.Notes = string.IsNullOrEmpty(referral.Notes)
                ? $"Cancelled: {reason}"
                : $"{referral.Notes}\nCancelled: {reason}";
            referral.UpdatedAt = DateTime.UtcNow;
            referral.UpdatedById = userId;

            var referralWithCase = await _unitOfWork.ServiceReferrals.AsQueryable()
                .Include(sr => sr.Case)
                .Include(sr => sr.Service)
                .FirstOrDefaultAsync(sr => sr.Id == id);

            if (referralWithCase?.Case != null)
            {
                await AddCaseActivityAsync(
                    referralWithCase.Case,
                    $"Service referral cancelled: {referralWithCase.Service?.Name ?? "Service"}",
                    reason,
                    ActivityType.Referral,
                    userId,
                    id);
            }

            await _unitOfWork.SaveChangesAsync();

            await _auditService.LogAsync(
                AuditAction.Update.ToString(),
                "ServiceReferral",
                id,
                $"Service referral cancelled: {reason}",
                userId);

            return true;
        }

        public async Task<List<ServiceReferralDto>> GetReferralsByCaseAsync(Guid caseId)
        {
            var referrals = await _unitOfWork.ServiceReferrals.AsQueryable()
                .Include(sr => sr.Service)
                    .ThenInclude(s => s.ProviderOrganization)
                .Include(sr => sr.ReceivingOrganization)
                .Include(sr => sr.ReferringOrganization)
                .Include(sr => sr.ReferredBy)
                .Where(sr => sr.CaseId == caseId)
                .OrderByDescending(sr => sr.ReferralDate)
                .ToListAsync();

            return _mapper.Map<List<ServiceReferralDto>>(referrals);
        }

        public async Task<List<ServiceReferralDto>> GetOverdueReferralsAsync()
        {
            var overdueDate = DateTime.UtcNow.AddDays(-30); // Configurable

            var referrals = await _unitOfWork.ServiceReferrals.AsQueryable()
                .Include(sr => sr.Case)
                    .ThenInclude(c => c.Person)
                .Include(sr => sr.Service)
                    .ThenInclude(s => s.ProviderOrganization)
                .Include(sr => sr.ReceivingOrganization)
                .Include(sr => sr.ReferringOrganization)
                .Include(sr => sr.ReferredBy)
                .Where(sr => sr.Status == ReferralStatus.Pending.ToString() && sr.ReferralDate < overdueDate)
                .OrderBy(sr => sr.ReferralDate)
                .ToListAsync();

            return _mapper.Map<List<ServiceReferralDto>>(referrals);
        }

        public async Task<List<ServiceReferralDto>> GetPendingReferralsAsync(Guid? organizationId = null)
        {
            var query = _unitOfWork.ServiceReferrals.AsQueryable()
                .Include(sr => sr.Case)
                    .ThenInclude(c => c.Person)
                .Include(sr => sr.Service)
                    .ThenInclude(s => s.ProviderOrganization)
                .Include(sr => sr.ReceivingOrganization)
                .Include(sr => sr.ReferringOrganization)
                .Include(sr => sr.ReferredBy)
                .Where(sr => sr.Status == ReferralStatus.Pending.ToString());

            if (organizationId.HasValue)
                query = query.Where(sr => sr.Service.OrganizationId == organizationId.Value);

            var referrals = await query
                .OrderBy(sr => sr.ReferralDate)
                .ToListAsync();

            return _mapper.Map<List<ServiceReferralDto>>(referrals);
        }

        public async Task<Dictionary<string, int>> GetReferralStatisticsAsync(Guid? organizationId = null)
        {
            var query = _unitOfWork.ServiceReferrals.AsQueryable();

            if (organizationId.HasValue)
                query = query.Include(sr => sr.Service)
                           .Where(sr => sr.Service.OrganizationId == organizationId.Value);

            var stats = await query
                .GroupBy(sr => sr.Status)
                .Select(g => new { Status = g.Key.ToString(), Count = g.Count() })
                .ToDictionaryAsync(x => x.Status, x => x.Count);

            // Ensure all statuses are represented
            foreach (var status in Enum.GetNames<ReferralStatus>())
            {
                if (!stats.ContainsKey(status))
                    stats[status] = 0;
            }

            return stats;
        }

        private async Task AddCaseActivityAsync(
            Case caseEntity,
            string title,
            string description,
            ActivityType activityType,
            Guid performedById,
            Guid? relatedServiceReferralId)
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
            });
        }
    }
}
