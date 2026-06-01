using DisabilityServices.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection.Metadata;
using System.Threading.Tasks;

namespace DisabilityServices.Core.Interfaces.Repositories
{
    public interface IConsentRepository
    {
        IQueryable<Consent> Query { get; }
        Task<Consent?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<IEnumerable<Consent>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<IEnumerable<Consent>> FindAsync(Expression<Func<Consent, bool>> predicate, CancellationToken cancellationToken = default);
        Task<Consent> AddAsync(Consent consent, CancellationToken cancellationToken = default);
        Task<Consent> UpdateAsync(Consent consent, CancellationToken cancellationToken = default);
        Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
        Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
        Task<IEnumerable<Consent>> GetByPersonAsync(Guid personId, CancellationToken cancellationToken = default);
        Task<Consent?> GetActiveConsentAsync(Guid personId, string purpose, CancellationToken cancellationToken = default);
    }
}