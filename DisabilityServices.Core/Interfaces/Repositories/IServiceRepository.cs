using DisabilityServices.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DisabilityServices.Core.Interfaces.Repositories
{
    public interface IServiceRepository : IRepository<Service>
    {
        Task<IEnumerable<Service>> GetByOrganizationAsync(Guid organizationId, CancellationToken cancellationToken = default);
        Task<IEnumerable<Service>> GetByCategoryAsync(Guid categoryId, CancellationToken cancellationToken = default);
        Task<IEnumerable<Service>> SearchServicesAsync(string searchTerm, string? province = null,
            CancellationToken cancellationToken = default);
        Task<IEnumerable<Service>> GetAvailableServicesAsync(string province,
            CancellationToken cancellationToken = default);
    }
}
