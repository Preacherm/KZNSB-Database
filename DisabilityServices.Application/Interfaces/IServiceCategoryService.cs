using DisabilityServices.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DisabilityServices.Application.Interfaces
{
    public interface IServiceCategoryService
    {
        Task<List<ServiceCategoryDto>> GetAllCategoriesAsync();
        Task<ServiceCategoryDto?> GetCategoryByIdAsync(Guid id);
        Task<ServiceCategoryDto> CreateCategoryAsync(CreateServiceCategoryDto createDto, Guid userId);
        Task<ServiceCategoryDto> UpdateCategoryAsync(Guid id, UpdateServiceCategoryDto updateDto, Guid userId);
        Task<bool> DeleteCategoryAsync(Guid id, Guid userId);
        Task<List<ServiceCategoryDto>> GetCategoriesByParentAsync(Guid? parentId);
        Task<List<ServiceCategoryDto>> GetCategoryHierarchyAsync();
        Task<List<ServiceCategoryDto>> GetCategoriesByServiceTypeAsync(Guid serviceTypeId);
    }
}
