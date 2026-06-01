using DisabilityServices.Core.Entities;
using DisabilityServices.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace DisabilityServices.Core.Interfaces.Repositories
{
    public interface IApplicationUserRepository
    {
        IQueryable<ApplicationUser> Query { get; }
        Task<ApplicationUser?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<ApplicationUser?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
        Task<ApplicationUser?> GetByUserNameAsync(string userName, CancellationToken cancellationToken = default);
        Task<IEnumerable<ApplicationUser>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<IEnumerable<ApplicationUser>> FindAsync(Expression<Func<ApplicationUser, bool>> predicate, CancellationToken cancellationToken = default);
        Task<ApplicationUser> CreateAsync(ApplicationUser user, string password, CancellationToken cancellationToken = default);
        Task<ApplicationUser> UpdateAsync(ApplicationUser user, CancellationToken cancellationToken = default);
        Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
        Task<int> CountAsync(Expression<Func<ApplicationUser, bool>>? predicate = null, CancellationToken cancellationToken = default);
        Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
        Task<IEnumerable<ApplicationUser>> GetByOrganizationAsync(Guid organizationId, CancellationToken cancellationToken = default);
        Task<IEnumerable<ApplicationUser>> GetByRoleAsync(UserRole role, CancellationToken cancellationToken = default);
    }
}