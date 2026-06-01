using AutoMapper;
using DisabilityServices.Application.DTOs;
using DisabilityServices.Application.Interfaces;
using DisabilityServices.Core.Entities;
using DisabilityServices.Core.Exceptions;
using DisabilityServices.Core.Interfaces.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace DisabilityServices.Application.Services
{
    public class ServiceTypeService : IServiceTypeService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<ServiceTypeService> _logger;
        private readonly IAuditService _auditService;

        public ServiceTypeService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<ServiceTypeService> logger,
            IAuditService auditService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
            _auditService = auditService;
        }

        public async Task<List<ServiceTypeDto>> GetAllServiceTypesAsync()
        {
            var serviceTypes = await _unitOfWork.ServiceTypes.AsQueryable()
                .Include(st => st.Categories.Where(c => c.IsActive))
                .Include(st => st.Services)
                .OrderBy(st => st.DisplayOrder)
                .ThenBy(st => st.Name)
                .ToListAsync();

            return _mapper.Map<List<ServiceTypeDto>>(serviceTypes);
        }

        public async Task<ServiceTypeDto?> GetServiceTypeByIdAsync(Guid id)
        {
            var serviceType = await _unitOfWork.ServiceTypes.AsQueryable()
                .Include(st => st.Categories.Where(c => c.IsActive))
                .Include(st => st.Services)
                .FirstOrDefaultAsync(st => st.Id == id);

            return serviceType == null ? null : _mapper.Map<ServiceTypeDto>(serviceType);
        }

        public async Task<ServiceTypeDto> CreateServiceTypeAsync(CreateServiceTypeDto createDto, Guid userId)
        {
            // Check for duplicate name
            var existingType = await _unitOfWork.ServiceTypes.AsQueryable()
                .FirstOrDefaultAsync(st => st.Name == createDto.Name);
            if (existingType != null)
                throw new BusinessException($"A service type with the name '{createDto.Name}' already exists");

            var serviceType = _mapper.Map<ServiceType>(createDto);
            serviceType.Id = Guid.NewGuid();
            serviceType.CreatedAt = DateTime.UtcNow;
            serviceType.UpdatedAt = DateTime.UtcNow;
            serviceType.CreatedById = userId;
            serviceType.UpdatedById = userId;

            await _unitOfWork.ServiceTypes.AddAsync(serviceType);
            await _unitOfWork.SaveChangesAsync();

            await _auditService.LogAsync(
                Core.Enums.AuditAction.Create.ToString(),
                "ServiceType",
                serviceType.Id,
                $"Service type '{serviceType.Name}' created",
                userId);

            _logger.LogInformation("Service type {ServiceTypeId} created by user {UserId}", serviceType.Id, userId);

            return await GetServiceTypeByIdAsync(serviceType.Id) ??
                throw new InvalidOperationException("Failed to retrieve created service type");
        }

        public async Task<ServiceTypeDto> UpdateServiceTypeAsync(Guid id, UpdateServiceTypeDto updateDto, Guid userId)
        {
            var serviceType = await _unitOfWork.ServiceTypes.GetByIdAsync(id);
            if (serviceType == null)
                throw new NotFoundException($"Service type with ID {id} not found");

            // Check for duplicate name (excluding current)
            var existingType = await _unitOfWork.ServiceTypes.AsQueryable()
                .FirstOrDefaultAsync(st => st.Name == updateDto.Name && st.Id != id);
            if (existingType != null)
                throw new BusinessException($"A service type with the name '{updateDto.Name}' already exists");

            _mapper.Map(updateDto, serviceType);
            serviceType.UpdatedAt = DateTime.UtcNow;
            serviceType.UpdatedById = userId;

            await _unitOfWork.SaveChangesAsync();

            await _auditService.LogAsync(
                Core.Enums.AuditAction.Update.ToString(),
                "ServiceType",
                id,
                $"Service type '{serviceType.Name}' updated",
                userId);

            _logger.LogInformation("Service type {ServiceTypeId} updated by user {UserId}", id, userId);

            return await GetServiceTypeByIdAsync(id) ??
                throw new InvalidOperationException("Failed to retrieve updated service type");
        }

        public async Task<bool> DeleteServiceTypeAsync(Guid id, Guid userId)
        {
            var serviceType = await _unitOfWork.ServiceTypes.AsQueryable()
                .Include(st => st.Categories)
                .Include(st => st.Services)
                .FirstOrDefaultAsync(st => st.Id == id);

            if (serviceType == null)
                return false;

            if (serviceType.Services.Any(s => s.IsActive))
                throw new BusinessException("Cannot delete service type that has associated services");

            if (serviceType.Categories.Any())
                throw new BusinessException("Cannot delete service type that has associated categories. Remove categories first.");

            var typeName = serviceType.Name;

            await _unitOfWork.ServiceTypes.DeleteAsync(id);
            await _unitOfWork.SaveChangesAsync();

            await _auditService.LogAsync(
                Core.Enums.AuditAction.Delete.ToString(),
                "ServiceType",
                id,
                $"Service type '{typeName}' deleted",
                userId);

            _logger.LogInformation("Service type {ServiceTypeId} deleted by user {UserId}", id, userId);

            return true;
        }

        public async Task<List<ServiceCategoryDto>> GetCategoriesByServiceTypeAsync(Guid serviceTypeId)
        {
            var categories = await _unitOfWork.ServiceCategories.AsQueryable()
                .Include(sc => sc.ServiceType)
                .Where(sc => sc.ServiceTypeId == serviceTypeId && sc.IsActive)
                .OrderBy(sc => sc.DisplayOrder)
                .ThenBy(sc => sc.Name)
                .ToListAsync();

            return _mapper.Map<List<ServiceCategoryDto>>(categories);
        }
    }
}
