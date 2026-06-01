using DisabilityServices.Core.Entities;
using DisabilityServices.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DisabilityServices.Core.Interfaces.Repositories
{
    public interface ICaseRepository : IRepository<Case>
    {
        Task<IEnumerable<Case>> GetByPersonIdAsync(Guid personId, CancellationToken cancellationToken = default);
        Task<IEnumerable<Case>> GetByWorkerIdAsync(Guid workerId, CancellationToken cancellationToken = default);
        Task<IEnumerable<Case>> GetByOrganizationIdAsync(Guid organizationId, CancellationToken cancellationToken = default);
        Task<IEnumerable<Case>> GetByStatusAsync(CaseStatus status, CancellationToken cancellationToken = default);
        Task<IEnumerable<Case>> GetOverdueCasesAsync(DateTime cutoffDate, CancellationToken cancellationToken = default);
    }
}
