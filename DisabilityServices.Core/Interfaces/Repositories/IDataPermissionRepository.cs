using DisabilityServices.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DisabilityServices.Core.Interfaces.Repositories
{
    public interface IDataPermissionRepository : IRepository<DataPermission>
    {
        Task<IEnumerable<DataPermission>> GetByPersonIdAsync(Guid personId, CancellationToken cancellationToken = default);
        Task<IEnumerable<DataPermission>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
        Task<IEnumerable<DataPermission>> GetByOrganizationIdAsync(Guid organizationId, CancellationToken cancellationToken = default);
        Task<bool> HasPermissionAsync(Guid personId, Guid userId, string dataCategory, CancellationToken cancellationToken = default);
        Task<IEnumerable<DataPermission>> GetExpiredPermissionsAsync(CancellationToken cancellationToken = default);
    }
}
