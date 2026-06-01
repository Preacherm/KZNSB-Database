using DisabilityServices.Core.Entities;
using DisabilityServices.Core.Interfaces.Repositories;
using DisabilityServices.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace DisabilityServices.Infrastructure.Repositories
{
    public class DataPermissionRepository : IDataPermissionRepository
    {
        private readonly DisabilityServicesDbContext _context;
        private readonly DbSet<DataPermission> _dbSet;

        public DataPermissionRepository(DisabilityServicesDbContext context)
        {
            _context = context;
            _dbSet = context.Set<DataPermission>();
        }

        public IQueryable<DataPermission> Query => _dbSet;

        public IQueryable<DataPermission> AsQueryable()
        {
            return _dbSet;
        }

        public async Task<DataPermission?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(dp => dp.Organization)
                .Include(dp => dp.User)
                .FirstOrDefaultAsync(dp => dp.Id == id, cancellationToken);
        }

        public async Task<IEnumerable<DataPermission>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(dp => dp.Organization)
                .Include(dp => dp.User)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<DataPermission>> FindAsync(Expression<Func<DataPermission, bool>> predicate, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Where(predicate)
                .Include(dp => dp.Organization)
                .Include(dp => dp.User)
                .ToListAsync(cancellationToken);
        }

        public async Task<DataPermission> AddAsync(DataPermission entity, CancellationToken cancellationToken = default)
        {
            entity.CreatedAt = DateTime.UtcNow;
            entity.UpdatedAt = DateTime.UtcNow;
            await _dbSet.AddAsync(entity, cancellationToken);
            return entity;
        }

        public async Task<DataPermission> UpdateAsync(DataPermission entity, CancellationToken cancellationToken = default)
        {
            entity.UpdatedAt = DateTime.UtcNow;
            _dbSet.Update(entity);
            return entity;
        }

        public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var entity = await GetByIdAsync(id, cancellationToken);
            if (entity != null)
            {
                _dbSet.Remove(entity);
            }
        }

        public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _dbSet.AnyAsync(e => e.Id == id, cancellationToken);
        }

        public async Task<int> CountAsync(Expression<Func<DataPermission, bool>>? predicate = null, CancellationToken cancellationToken = default)
        {
            if (predicate == null)
                return await _dbSet.CountAsync(cancellationToken);

            return await _dbSet.CountAsync(predicate, cancellationToken);
        }

        // IDataPermissionRepository specific methods
        public async Task<IEnumerable<DataPermission>> GetByPersonIdAsync(Guid personId, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(dp => dp.Organization)
                .Include(dp => dp.User)
                .Where(dp => dp.EntityId == personId) // Using EntityId since there's no PersonId
                .OrderByDescending(dp => dp.GrantedDate)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<DataPermission>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(dp => dp.Organization)
                .Where(dp => dp.UserId == userId && dp.IsActive &&
                           (dp.ExpiryDate == null || dp.ExpiryDate > DateTime.UtcNow))
                .OrderByDescending(dp => dp.GrantedDate)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<DataPermission>> GetByOrganizationIdAsync(Guid organizationId, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(dp => dp.User)
                .Where(dp => dp.OrganizationId == organizationId && dp.IsActive &&
                           (dp.ExpiryDate == null || dp.ExpiryDate > DateTime.UtcNow))
                .OrderByDescending(dp => dp.GrantedDate)
                .ToListAsync(cancellationToken);
        }

        public async Task<bool> HasPermissionAsync(Guid personId, Guid userId, string dataCategory, CancellationToken cancellationToken = default)
        {
            // Check direct user permission - using Permission field instead of DataCategories
            var hasDirectPermission = await _dbSet
                .AnyAsync(dp =>
                    dp.EntityId == personId && // Using EntityId since there's no PersonId
                    dp.UserId == userId &&
                    dp.IsActive &&
                    (dp.ExpiryDate == null || dp.ExpiryDate > DateTime.UtcNow) &&
                    dp.Permission.Contains(dataCategory), cancellationToken); // Using Permission field

            if (hasDirectPermission)
                return true;

            // Check organization-level permission
            var user = await _context.Users.FindAsync(new object[] { userId }, cancellationToken);
            if (user?.OrganizationId == null)
                return false;

            return await _dbSet
                .AnyAsync(dp =>
                    dp.EntityId == personId && // Using EntityId since there's no PersonId
                    dp.OrganizationId == user.OrganizationId &&
                    dp.IsActive &&
                    (dp.ExpiryDate == null || dp.ExpiryDate > DateTime.UtcNow) &&
                    dp.Permission.Contains(dataCategory), cancellationToken); // Using Permission field
        }

        public async Task<IEnumerable<DataPermission>> GetExpiredPermissionsAsync(CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Where(dp => dp.IsActive && dp.ExpiryDate != null && dp.ExpiryDate <= DateTime.UtcNow)
                .ToListAsync(cancellationToken);
        }
    }
}