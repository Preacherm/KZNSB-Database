using DisabilityServices.Core.Entities;
using DisabilityServices.Core.Enums;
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
    public class ServiceRepository : IServiceRepository
    {
        private readonly DisabilityServicesDbContext _context;
        private readonly DbSet<Service> _dbSet;

        public ServiceRepository(DisabilityServicesDbContext context)
        {
            _context = context;
            _dbSet = context.Set<Service>();
        }

        public IQueryable<Service> Query => _dbSet.Where(s => s.IsActive);

        public IQueryable<Service> AsQueryable()
        {
            return _dbSet.Where(s => s.IsActive);
        }

        public async Task<Service?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(s => s.Category)
                .Include(s => s.ProviderOrganization)
                .FirstOrDefaultAsync(s => s.Id == id && s.IsActive, cancellationToken);
        }

        public async Task<IEnumerable<Service>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Where(s => s.IsActive)
                .Include(s => s.Category)
                .Include(s => s.ProviderOrganization)
                .OrderBy(s => s.Name)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<Service>> FindAsync(Expression<Func<Service, bool>> predicate, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Where(predicate)
                .Where(s => s.IsActive)
                .Include(s => s.Category)
                .Include(s => s.ProviderOrganization)
                .ToListAsync(cancellationToken);
        }

        public async Task<Service> AddAsync(Service entity, CancellationToken cancellationToken = default)
        {
            entity.CreatedAt = DateTime.UtcNow;
            entity.UpdatedAt = DateTime.UtcNow;
            entity.IsActive = true;
            await _dbSet.AddAsync(entity, cancellationToken);
            return entity;
        }

        public async Task<Service> UpdateAsync(Service entity, CancellationToken cancellationToken = default)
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
                entity.IsActive = false;
                entity.UpdatedAt = DateTime.UtcNow;
                await UpdateAsync(entity, cancellationToken);
            }
        }

        public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _dbSet.AnyAsync(e => e.Id == id && e.IsActive, cancellationToken);
        }

        public async Task<int> CountAsync(Expression<Func<Service, bool>>? predicate = null, CancellationToken cancellationToken = default)
        {
            if (predicate == null)
                return await _dbSet.CountAsync(s => s.IsActive, cancellationToken);

            return await _dbSet.Where(predicate).CountAsync(s => s.IsActive, cancellationToken);
        }

        // IServiceRepository specific methods
        public async Task<IEnumerable<Service>> GetByOrganizationAsync(Guid organizationId, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(s => s.Category)
                .Where(s => s.ProviderOrganizationId == organizationId && s.IsActive)
                .OrderBy(s => s.Name)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<Service>> GetByCategoryAsync(Guid categoryId, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(s => s.ProviderOrganization)
                .Where(s => s.CategoryId == categoryId && s.IsActive)
                .OrderBy(s => s.Name)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<Service>> SearchServicesAsync(string searchTerm, string? province = null, CancellationToken cancellationToken = default)
        {
            var query = _dbSet
                .Include(s => s.Category)
                .Include(s => s.ProviderOrganization)
                .Where(s => s.IsActive)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(s =>
                    EF.Functions.Contains(s.Name, searchTerm) ||
                    EF.Functions.Contains(s.Description!, searchTerm));
            }

            if (!string.IsNullOrEmpty(province))
            {
                // Handle Province enum conversion if Organization.Province is an enum
                if (Enum.TryParse<Province>(province, out var provinceEnum))
                {
                    query = query.Where(s => s.ProviderOrganization.Province == provinceEnum);
                }
            }

            return await query
                .OrderBy(s => s.Name)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<Service>> GetAvailableServicesAsync(string province, CancellationToken cancellationToken = default)
        {
            var query = _dbSet
                .Include(s => s.Category)
                .Include(s => s.ProviderOrganization)
                .Where(s => s.IsActive)
                .AsQueryable();

            if (!string.IsNullOrEmpty(province))
            {
                // Handle Province enum conversion if Organization.Province is an enum
                if (Enum.TryParse<Province>(province, out var provinceEnum))
                {
                    query = query.Where(s => s.ProviderOrganization.Province == provinceEnum);
                }
            }

            return await query
                .OrderBy(s => s.Category!.Name)
                .ThenBy(s => s.Name)
                .ToListAsync(cancellationToken);
        }
    }
}