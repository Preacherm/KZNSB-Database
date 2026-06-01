using DisabilityServices.Application.DTOs;

namespace DisabilityServices.Application.Interfaces
{
    public interface IServiceTypeService
    {
        Task<List<ServiceTypeDto>> GetAllServiceTypesAsync();
        Task<ServiceTypeDto?> GetServiceTypeByIdAsync(Guid id);
        Task<ServiceTypeDto> CreateServiceTypeAsync(CreateServiceTypeDto createDto, Guid userId);
        Task<ServiceTypeDto> UpdateServiceTypeAsync(Guid id, UpdateServiceTypeDto updateDto, Guid userId);
        Task<bool> DeleteServiceTypeAsync(Guid id, Guid userId);
        Task<List<ServiceCategoryDto>> GetCategoriesByServiceTypeAsync(Guid serviceTypeId);
    }
}
