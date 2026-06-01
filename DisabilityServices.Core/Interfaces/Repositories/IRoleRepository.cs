using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DisabilityServices.Core.Interfaces.Repositories
{
    public interface IRoleRepository
    {
        IQueryable<IdentityRole<Guid>> Query { get; }
        Task<IdentityRole<Guid>?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<IdentityRole<Guid>?> GetByNameAsync(string name, CancellationToken cancellationToken = default);
        Task<IEnumerable<IdentityRole<Guid>>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<IdentityRole<Guid>> CreateAsync(IdentityRole<Guid> role, CancellationToken cancellationToken = default);
        Task<IdentityRole<Guid>> UpdateAsync(IdentityRole<Guid> role, CancellationToken cancellationToken = default);
        Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
        Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
    }
}