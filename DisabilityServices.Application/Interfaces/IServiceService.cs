using DisabilityServices.Application.DTOs;
using DisabilityServices.Core.Models.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DisabilityServices.Application.Interfaces
{
    public interface IServiceService
    {
        Task<PagedResult<ServiceDto>> SearchServicesAsync(ServiceSearchDto searchDto);
        Task<ServiceDto?> GetServiceByIdAsync(Guid id);
        Task<ServiceDto> CreateServiceAsync(CreateServiceDto createDto, Guid userId);
        Task<ServiceDto> UpdateServiceAsync(Guid id, UpdateServiceDto updateDto, Guid userId);
        Task<bool> DeleteServiceAsync(Guid id, Guid userId);
        Task<List<ServiceDto>> GetServicesByOrganizationAsync(Guid organizationId);
        Task<List<ServiceDto>> GetAvailableServicesAsync(Guid personId);
        Task<bool> UpdateWaitingListAsync(Guid serviceId, int newCount);
    }
}
