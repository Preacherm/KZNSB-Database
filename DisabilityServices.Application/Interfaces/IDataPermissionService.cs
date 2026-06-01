using DisabilityServices.Application.DTOs;
using DisabilityServices.Core.Models.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DisabilityServices.Application.Interfaces
{
    public interface IDataPermissionService
    {
        Task<PagedResult<DataPermissionDto>> SearchDataPermissionsAsync(DataPermissionSearchDto searchDto);
        Task<DataPermissionDto?> GetDataPermissionByIdAsync(Guid id);
        Task<DataPermissionDto> CreateDataPermissionAsync(CreateDataPermissionDto createDto, Guid userId);
        Task<DataPermissionDto> UpdateDataPermissionAsync(Guid id, UpdateDataPermissionDto updateDto, Guid userId);
        Task<bool> WithdrawDataPermissionAsync(Guid id, WithdrawDataPermissionDto withdrawDto, Guid userId);
        Task<List<DataPermissionDto>> GetDataPermissionsByPersonAsync(Guid personId);
        Task<List<DataPermissionDto>> GetDataPermissionsByOrganizationAsync(Guid organizationId);
        Task<bool> HasPermissionAsync(Guid personId, string permissionType, List<string> dataCategories, Guid? organizationId = null, Guid? userId = null);
        Task<List<DataPermissionDto>> GetExpiringPermissionsAsync(int daysAhead = 30);
        Task<List<DataPermissionDto>> GetPermissionsRequiringReconfirmationAsync();
        Task<bool> ReconfirmPermissionAsync(Guid id, Guid userId);
    }
}
