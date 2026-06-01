using AutoMapper;
using DisabilityServices.Application.DTOs;
using DisabilityServices.Application.Interfaces;
using DisabilityServices.Core.Entities;
using DisabilityServices.Core.Exceptions;
using DisabilityServices.Core.Interfaces;
using DisabilityServices.Core.Interfaces.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace DisabilityServices.Application.Services
{
    public class ServiceCategoryService : IServiceCategoryService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<ServiceCategoryService> _logger;
        private readonly IAuditService _auditService;

        public ServiceCategoryService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<ServiceCategoryService> logger,
            IAuditService auditService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
            _auditService = auditService;
        }

        public async Task<List<ServiceCategoryDto>> GetAllCategoriesAsync()
        {
            var categories = await _unitOfWork.ServiceCategories.AsQueryable()
                .Include(sc => sc.ParentCategory)
                .Include(sc => sc.SubCategories)
                .Include(sc => sc.ServiceType)
                .OrderBy(sc => sc.Name)
                .ToListAsync();

            return _mapper.Map<List<ServiceCategoryDto>>(categories);
        }

        public async Task<ServiceCategoryDto?> GetCategoryByIdAsync(Guid id)
        {
            var category = await _unitOfWork.ServiceCategories.AsQueryable()
                .Include(sc => sc.ParentCategory)
                .Include(sc => sc.SubCategories)
                .Include(sc => sc.ServiceType)
                .FirstOrDefaultAsync(sc => sc.Id == id);

            return category == null ? null : _mapper.Map<ServiceCategoryDto>(category);
        }

        public async Task<ServiceCategoryDto> CreateCategoryAsync(CreateServiceCategoryDto createDto, Guid userId)
        {
            // Validate parent category if specified
            if (createDto.ParentCategoryId.HasValue)
            {
                var parentCategory = await _unitOfWork.ServiceCategories.GetByIdAsync(createDto.ParentCategoryId.Value);
                if (parentCategory == null)
                    throw new NotFoundException($"Parent category with ID {createDto.ParentCategoryId.Value} not found");
            }

            var category = _mapper.Map<ServiceCategory>(createDto);
            category.Id = Guid.NewGuid();
            category.CreatedAt = DateTime.UtcNow;
            category.UpdatedAt = DateTime.UtcNow;
            category.CreatedById = userId;
            category.UpdatedById = userId;

            await _unitOfWork.ServiceCategories.AddAsync(category);
            await _unitOfWork.SaveChangesAsync();

            await _auditService.LogAsync(
                Core.Enums.AuditAction.Create.ToString(),
                "ServiceCategory",
                category.Id,
                $"Service category '{category.Name}' created",
                userId);

            return await GetCategoryByIdAsync(category.Id) ??
                throw new InvalidOperationException("Failed to retrieve created category");
        }

        public async Task<ServiceCategoryDto> UpdateCategoryAsync(Guid id, UpdateServiceCategoryDto updateDto, Guid userId)
        {
            var category = await _unitOfWork.ServiceCategories.GetByIdAsync(id);
            if (category == null)
                throw new NotFoundException($"Service category with ID {id} not found");

            // Validate parent category if specified
            if (updateDto.ParentCategoryId.HasValue && updateDto.ParentCategoryId.Value != id)
            {
                var parentCategory = await _unitOfWork.ServiceCategories.GetByIdAsync(updateDto.ParentCategoryId.Value);
                if (parentCategory == null)
                    throw new NotFoundException($"Parent category with ID {updateDto.ParentCategoryId.Value} not found");

                // Check for circular reference
                if (await WouldCreateCircularReferenceAsync(id, updateDto.ParentCategoryId.Value))
                    throw new BusinessException("Cannot set parent category as it would create a circular reference");
            }

            _mapper.Map(updateDto, category);
            category.UpdatedAt = DateTime.UtcNow;
            category.UpdatedById = userId;

            await _unitOfWork.SaveChangesAsync();

            await _auditService.LogAsync(
                Core.Enums.AuditAction.Update.ToString(),
                "ServiceCategory",
                id,
                $"Service category '{category.Name}' updated",
                userId);

            return await GetCategoryByIdAsync(id) ??
                throw new InvalidOperationException("Failed to retrieve updated category");
        }

        public async Task<bool> DeleteCategoryAsync(Guid id, Guid userId)
        {
            var category = await _unitOfWork.ServiceCategories.AsQueryable()
                .Include(sc => sc.Services)
                .Include(sc => sc.SubCategories)
                .FirstOrDefaultAsync(sc => sc.Id == id);

            if (category == null)
                return false;

            // Check if category has services
            if (category.Services.Any())
                throw new BusinessException("Cannot delete category that has associated services");

            // Check if category has subcategories
            if (category.SubCategories.Any())
                throw new BusinessException("Cannot delete category that has subcategories");

            var categoryName = category.Name;

            await _unitOfWork.ServiceCategories.DeleteAsync(id);
            await _unitOfWork.SaveChangesAsync();

            await _auditService.LogAsync(
                Core.Enums.AuditAction.Delete.ToString(),
                "ServiceCategory",
                id,
                $"Service category '{categoryName}' deleted",
                userId);

            return true;
        }

        public async Task<List<ServiceCategoryDto>> GetCategoriesByParentAsync(Guid? parentId)
        {
            var categories = await _unitOfWork.ServiceCategories.AsQueryable()
                .Include(sc => sc.ParentCategory)
                .Include(sc => sc.SubCategories)
                .Where(sc => sc.ParentCategoryId == parentId)
                .OrderBy(sc => sc.Name)
                .ToListAsync();

            return _mapper.Map<List<ServiceCategoryDto>>(categories);
        }

        public async Task<List<ServiceCategoryDto>> GetCategoryHierarchyAsync()
        {
            var allCategories = await _unitOfWork.ServiceCategories.AsQueryable()
                .Include(sc => sc.ParentCategory)
                .Include(sc => sc.SubCategories)
                .ToListAsync();

            var rootCategories = allCategories.Where(sc => sc.ParentCategoryId == null).ToList();
            return _mapper.Map<List<ServiceCategoryDto>>(rootCategories);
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

        private async Task<bool> WouldCreateCircularReferenceAsync(Guid categoryId, Guid proposedParentId)
        {
            var currentId = proposedParentId;
            var visited = new HashSet<Guid> { categoryId };

            while (currentId != Guid.Empty)
            {
                if (visited.Contains(currentId))
                    return true;

                visited.Add(currentId);

                var parent = await _unitOfWork.ServiceCategories.GetByIdAsync(currentId);
                currentId = parent?.ParentCategoryId ?? Guid.Empty;
            }

            return false;
        }
    }
}