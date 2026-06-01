using DisabilityServices.Core.Entities;
using DisabilityServices.Core.Enums;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DisabilityServices.Core.Interfaces.Repositories
{
    public interface IVisitRepository : IRepository<Visit>
    {
        Task<IEnumerable<Visit>> GetByPersonIdAsync(Guid personId, CancellationToken cancellationToken = default);
        Task<IEnumerable<Visit>> GetByCaseIdAsync(Guid caseId, CancellationToken cancellationToken = default);
        Task<IEnumerable<Visit>> GetTodaysVisitsAsync(Guid? workerId = null, CancellationToken cancellationToken = default);
        Task<IEnumerable<Visit>> GetByDateRangeAsync(DateTime from, DateTime to, CancellationToken cancellationToken = default);
        Task<IEnumerable<Visit>> GetByStatusAsync(VisitStatus status, CancellationToken cancellationToken = default);
    }
}
