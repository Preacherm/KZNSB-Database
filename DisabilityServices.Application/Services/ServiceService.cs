using AutoMapper;
using DisabilityServices.Application.DTOs;
using DisabilityServices.Application.Interfaces;
using DisabilityServices.Core.Entities;
using DisabilityServices.Core.Enums;  // Province, AuditAction, ReferralStatus
using DisabilityServices.Core.Exceptions;
using DisabilityServices.Core.Interfaces.Services;
using DisabilityServices.Core.Models.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DisabilityServices.Application.Services
{
    public class ServiceService : IServiceService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<ServiceService> _logger;
        private readonly IAuditService _auditService;
        private readonly ICurrentUserService _currentUserService;

        public ServiceService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<ServiceService> logger,
            IAuditService auditService,
            ICurrentUserService currentUserService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
            _auditService = auditService;
            _currentUserService = currentUserService;
        }

        public async Task<PagedResult<ServiceDto>> SearchServicesAsync(ServiceSearchDto searchDto)
        {
            var query = _unitOfWork.Services.AsQueryable()
                .Include(s => s.ProviderOrganization)
                .Include(s => s.ServiceType)
                .Include(s => s.Category)
                .Include(s => s.ServiceEligibilities)
                .AsQueryable();

            // Apply filters
            if (!string.IsNullOrWhiteSpace(searchDto.SearchTerm))
            {
                var searchTerm = searchDto.SearchTerm.ToLower();
                query = query.Where(s =>
                    s.Name.ToLower().Contains(searchTerm) ||
                    s.Description.ToLower().Contains(searchTerm) ||
                    s.Organization.Name.ToLower().Contains(searchTerm));
            }

            if (searchDto.ServiceTypeId.HasValue)
                query = query.Where(s => s.ServiceTypeId == searchDto.ServiceTypeId.Value);

            if (searchDto.CategoryId.HasValue)
                query = query.Where(s => s.CategoryId == searchDto.CategoryId.Value);

            if (searchDto.ProviderOrganizationId.HasValue)
                query = query.Where(s => s.ProviderOrganizationId == searchDto.ProviderOrganizationId.Value);

            if (!string.IsNullOrWhiteSpace(searchDto.Province) &&
                Enum.TryParse<Province>(searchDto.Province, true, out var provinceEnum))
            {
                query = query.Where(s => s.Organization.Province == provinceEnum);
            }

            if (searchDto.IsActive.HasValue)
                query = query.Where(s => s.IsActive == searchDto.IsActive.Value);

            if (searchDto.MaxCost.HasValue)
                query = query.Where(s => !s.Cost.HasValue || s.Cost <= searchDto.MaxCost.Value);

            if (searchDto.AvailableNow == true)
                query = query.Where(s => s.CurrentWaitingList < 50); // Configurable threshold

            var totalCount = await query.CountAsync();

            var services = await query
                .OrderBy(s => s.Name)
                .Skip((searchDto.Page - 1) * searchDto.PageSize)
                .Take(searchDto.PageSize)
                .ToListAsync();

            var serviceDtos = _mapper.Map<List<ServiceDto>>(services);

            return new PagedResult<ServiceDto>
            {
                Items = serviceDtos,
                TotalCount = totalCount,
                Page = searchDto.Page,
                PageSize = searchDto.PageSize
            };
        }

        public async Task<ServiceDto?> GetServiceByIdAsync(Guid id)
        {
            var service = await _unitOfWork.Services.AsQueryable()
                .Include(s => s.ProviderOrganization)
                .Include(s => s.ServiceType)
                .Include(s => s.Category)
                .Include(s => s.ServiceEligibilities)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (service == null)
                return null;

            await _auditService.LogAsync(
                AuditAction.Read.ToString(),
                "Service",
                id,
                $"Service '{service.Name}' accessed",
                _currentUserService.UserId);

            return _mapper.Map<ServiceDto>(service);
        }

        public async Task<ServiceDto> CreateServiceAsync(CreateServiceDto createDto, Guid userId)
        {
            // Validate organization exists and user has access
            var organization = await _unitOfWork.Organizations.GetByIdAsync(createDto.OrganizationId);
            if (organization == null)
                throw new NotFoundException($"Organization with ID {createDto.OrganizationId} not found");

            var service = _mapper.Map<Service>(createDto);
            service.Id = Guid.NewGuid();
            service.CreatedAt = DateTime.UtcNow;
            service.UpdatedAt = DateTime.UtcNow;
            service.CreatedById = userId;
            service.UpdatedById = userId;

            // Add eligibilities
            foreach (var eligibilityDto in createDto.Eligibilities)
            {
                var eligibility = _mapper.Map<ServiceEligibility>(eligibilityDto);
                eligibility.Id = Guid.NewGuid();
                eligibility.ServiceId = service.Id;
                eligibility.CreatedAt = DateTime.UtcNow;
                eligibility.CreatedById = userId;
                service.ServiceEligibilities.Add(eligibility);
            }

            await _unitOfWork.Services.AddAsync(service);
            await _unitOfWork.SaveChangesAsync();

            await _auditService.LogAsync(
                AuditAction.Create.ToString(),
                "Service",
                service.Id,
                $"Service '{service.Name}' created",
                userId);

            _logger.LogInformation("Service {ServiceId} created by user {UserId}", service.Id, userId);

            return await GetServiceByIdAsync(service.Id) ?? throw new InvalidOperationException("Failed to retrieve created service");
        }

        public async Task<ServiceDto> UpdateServiceAsync(Guid id, UpdateServiceDto updateDto, Guid userId)
        {
            var service = await _unitOfWork.Services.AsQueryable()
                .Include(s => s.ServiceEligibilities)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (service == null)
                throw new NotFoundException($"Service with ID {id} not found");

            var originalName = service.Name;

            // Update service properties
            _mapper.Map(updateDto, service);
            service.UpdatedAt = DateTime.UtcNow;
            service.UpdatedById = userId;

            // Update eligibilities
            service.ServiceEligibilities.Clear();
            foreach (var eligibilityDto in updateDto.Eligibilities)
            {
                var eligibility = _mapper.Map<ServiceEligibility>(eligibilityDto);
                if (eligibility.Id == Guid.Empty)
                    eligibility.Id = Guid.NewGuid();
                eligibility.ServiceId = service.Id;
                eligibility.CreatedAt = DateTime.UtcNow;
                eligibility.CreatedById = userId;
                service.ServiceEligibilities.Add(eligibility);
            }

            await _unitOfWork.SaveChangesAsync();

            await _auditService.LogAsync(
                AuditAction.Update.ToString(),
                "Service",
                id,
                $"Service '{originalName}' updated",
                userId);

            _logger.LogInformation("Service {ServiceId} updated by user {UserId}", id, userId);

            return await GetServiceByIdAsync(id) ?? throw new InvalidOperationException("Failed to retrieve updated service");
        }

        public async Task<bool> DeleteServiceAsync(Guid id, Guid userId)
        {
            var service = await _unitOfWork.Services.GetByIdAsync(id);
            if (service == null)
                return false;

            // Check if service has active referrals
            var hasActiveReferrals = await _unitOfWork.ServiceReferrals.AsQueryable()
                .AnyAsync(sr => sr.ServiceId == id &&
                    (sr.Status == ReferralStatus.Pending.ToString() || sr.Status == ReferralStatus.InProgress.ToString()));

            if (hasActiveReferrals)
                throw new BusinessException("Cannot delete service with active referrals");

            var serviceName = service.Name;

            await _unitOfWork.Services.DeleteAsync(id);
            await _unitOfWork.SaveChangesAsync();

            await _auditService.LogAsync(
                AuditAction.Delete.ToString(),
                "Service",
                id,
                $"Service '{serviceName}' deleted",
                userId);

            _logger.LogInformation("Service {ServiceId} deleted by user {UserId}", id, userId);

            return true;
        }

        public async Task<List<ServiceDto>> GetServicesByOrganizationAsync(Guid organizationId)
        {
            var services = await _unitOfWork.Services.AsQueryable()
                .Include(s => s.ProviderOrganization)
                .Include(s => s.ServiceType)
                .Include(s => s.Category)
                .Include(s => s.ServiceEligibilities)
                .Where(s => s.OrganizationId == organizationId && s.IsActive)
                .OrderBy(s => s.Name)
                .ToListAsync();

            return _mapper.Map<List<ServiceDto>>(services);
        }

        public async Task<List<ServiceDto>> GetAvailableServicesAsync(Guid personId)
        {
            // This would need person's disability type and other criteria
            // For now, return all active services
            var services = await _unitOfWork.Services.AsQueryable()
                .Include(s => s.ProviderOrganization)
                .Include(s => s.ServiceType)
                .Include(s => s.Category)
                .Include(s => s.ServiceEligibilities)
                .Where(s => s.IsActive)
                .OrderBy(s => s.Name)
                .ToListAsync();

            return _mapper.Map<List<ServiceDto>>(services);
        }

        public async Task<bool> UpdateWaitingListAsync(Guid serviceId, int newCount)
        {
            var service = await _unitOfWork.Services.GetByIdAsync(serviceId);
            if (service == null)
                return false;

            service.CurrentWaitingList = newCount;
            service.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.SaveChangesAsync();

            return true;
        }
    }
}
