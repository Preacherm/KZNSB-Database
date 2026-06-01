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
    public class ConsentRepository : IConsentRepository
    {
        private readonly DisabilityServicesDbContext _context;
        private readonly DbSet<Consent> _dbSet;

        public ConsentRepository(DisabilityServicesDbContext context)
        {
            _context = context;
            _dbSet = context.Set<Consent>();
        }

        // ✅ OPTION 2A: If Consent inherits from BaseEntity with IsDeleted
        public IQueryable<Consent> Query => _dbSet.Where(x => !x.IsDeleted);

        // ✅ OPTION 2B: If Consent does NOT have IsDeleted property
        // public IQueryable<Consent> Query => _dbSet;

        public async Task<Consent?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            // ✅ OPTION 2A: If Consent has IsDeleted
            return await _dbSet.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, cancellationToken);

            // ✅ OPTION 2B: If Consent does NOT have IsDeleted
            // return await _dbSet.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        }

        public async Task<IEnumerable<Consent>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            // ✅ OPTION 2A: If Consent has IsDeleted
            return await _dbSet.Where(x => !x.IsDeleted).ToListAsync(cancellationToken);

            // ✅ OPTION 2B: If Consent does NOT have IsDeleted
            // return await _dbSet.ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<Consent>> FindAsync(Expression<Func<Consent, bool>> predicate, CancellationToken cancellationToken = default)
        {
            // ✅ OPTION 2A: If Consent has IsDeleted
            return await _dbSet.Where(predicate).Where(x => !x.IsDeleted).ToListAsync(cancellationToken);

            // ✅ OPTION 2B: If Consent does NOT have IsDeleted
            // return await _dbSet.Where(predicate).ToListAsync(cancellationToken);
        }

        public async Task<Consent> AddAsync(Consent consent, CancellationToken cancellationToken = default)
        {
            consent.CreatedAt = DateTime.UtcNow;
            consent.UpdatedAt = DateTime.UtcNow;
            await _dbSet.AddAsync(consent, cancellationToken);
            return consent;
        }

        public Task<Consent> UpdateAsync(Consent consent, CancellationToken cancellationToken = default)
        {
            consent.UpdatedAt = DateTime.UtcNow;
            _dbSet.Update(consent);
            return Task.FromResult(consent);
        }

        public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var consent = await GetByIdAsync(id, cancellationToken);
            if (consent != null)
            {
                // ✅ OPTION 2A: If Consent has IsDeleted (soft delete)
                consent.IsDeleted = true;
                consent.UpdatedAt = DateTime.UtcNow;
                await UpdateAsync(consent, cancellationToken);
            }
        }

        public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
        {
            // ✅ OPTION 2A: If Consent has IsDeleted
            return await _dbSet.AnyAsync(x => x.Id == id && !x.IsDeleted, cancellationToken);
        }

        public async Task<IEnumerable<Consent>> GetByPersonAsync(Guid personId, CancellationToken cancellationToken = default)
        {
            // ✅ OPTION 2A: If Consent has IsDeleted
            return await _dbSet
                .Where(x => x.PersonId == personId && !x.IsDeleted)
                .OrderByDescending(x => x.ConsentDate)
                .ToListAsync(cancellationToken);
        }

        public async Task<Consent?> GetActiveConsentAsync(Guid personId, string purpose, CancellationToken cancellationToken = default)
        {
            // ✅ OPTION 2A: If Consent has IsDeleted
            return await _dbSet
                .Where(x => x.PersonId == personId &&
                           x.Purpose == purpose &&
                           x.IsActive &&
                           x.IsGranted &&
                           !x.IsDeleted &&
                           (x.ExpiryDate == null || x.ExpiryDate > DateTime.UtcNow))
                .OrderByDescending(x => x.ConsentDate)
                .FirstOrDefaultAsync(cancellationToken);
        }
    }
}