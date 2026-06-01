using DisabilityServices.Core.Entities;
using DisabilityServices.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DisabilityServices.Core.Interfaces.Repositories
{
    public interface IOrganizationRepository : IRepository<Organization>
    {
        Task<IEnumerable<Organization>> GetByTypeAsync(OrganizationType type, CancellationToken cancellationToken = default);
        Task<IEnumerable<Organization>> GetByProvinceAsync(string province, CancellationToken cancellationToken = default);
        Task<Organization?> GetByRegistrationNumberAsync(string registrationNumber, CancellationToken cancellationToken = default);
        Task<IEnumerable<Organization>> GetActiveOrganizationsAsync(CancellationToken cancellationToken = default);
    }
}
