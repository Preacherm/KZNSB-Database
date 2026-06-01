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
    public class PersonRepository : IPersonRepository
    {
        private readonly DisabilityServicesDbContext _context;
        private readonly DbSet<Person> _dbSet;

        public PersonRepository(DisabilityServicesDbContext context)
        {
            _context = context;
            _dbSet = context.Set<Person>();
        }

        public IQueryable<Person> Query => _dbSet;

        public IQueryable<Person> AsQueryable()
        {
            return _dbSet;
        }

        public async Task<Person?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(p => p.DisabilityProfiles)
                .Include(p => p.Cases)
                .Include(p => p.DataPermissions)
                .Include(p => p.AssignedWorker)
                .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        }

        public async Task<Person?> GetByIdForUpdateAsync(Guid id, CancellationToken cancellationToken = default)
        {
            // Loads only Person + DisabilityProfiles. No Cases / DataPermissions / AssignedWorker
            // so the change tracker stays clean and those entities cannot accidentally become Modified.
            return await _dbSet
                .Include(p => p.DisabilityProfiles)
                .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        }

        public async Task<IEnumerable<Person>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(p => p.DisabilityProfiles)
                .Include(p => p.Cases.Where(c => c.Status != CaseStatus.Closed))
                .Include(p => p.AssignedWorker)
                .OrderBy(p => p.LastName)
                .ThenBy(p => p.FirstName)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<Person>> FindAsync(Expression<Func<Person, bool>> predicate, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Where(predicate)
                .Include(p => p.DisabilityProfiles)
                .Include(p => p.Cases.Where(c => c.Status != CaseStatus.Closed))
                .ToListAsync(cancellationToken);
        }

        public async Task<Person> AddAsync(Person entity, CancellationToken cancellationToken = default)
        {
            entity.CreatedAt = DateTime.UtcNow;
            entity.UpdatedAt = DateTime.UtcNow;
            await _dbSet.AddAsync(entity, cancellationToken);
            var written = await _context.SaveChangesAsync(cancellationToken);
            return entity;
        }

        public async Task<Person> UpdateAsync(Person entity, CancellationToken cancellationToken = default)
        {
            entity.UpdatedAt = DateTime.UtcNow;

            var entry = _context.Entry(entity);
            if (entry.State == EntityState.Detached)
            {
                // Entity was not loaded via this context – attach and mark all as modified.
                _dbSet.Attach(entity);
                entry.State = EntityState.Modified;
                entry.Property(p => p.IdentityNumber).IsModified = false;
            }
            // If already tracked (Unchanged/Modified), let EF Core's snapshot-based
            // change detection figure out which columns actually changed.
            // This avoids re-encrypting every encrypted column with a new random IV.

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

        public async Task<int> CountAsync(Expression<Func<Person, bool>>? predicate = null, CancellationToken cancellationToken = default)
        {
            if (predicate == null)
                return await _dbSet.CountAsync(cancellationToken);

            return await _dbSet.CountAsync(predicate, cancellationToken);
        }

        // IPersonRepository specific methods
        public async Task<Person?> GetByIdNumberAsync(string idNumber, CancellationToken cancellationToken = default)
        {
            // Using IdentityNumber property to match your entity
            return await _dbSet
                .Include(p => p.DisabilityProfiles)
                .Include(p => p.Cases.Where(c => c.Status != CaseStatus.Closed))
                .FirstOrDefaultAsync(p => p.IdentityNumber == idNumber, cancellationToken);
        }

        public async Task<IEnumerable<Person>> SearchAsync(
     string searchTerm,
     string? province = null,
     string? disabilityType = null,
     bool? hasActiveCases = null,
     Guid? assignedWorkerId = null,
     Guid? organizationId = null,
     CancellationToken cancellationToken = default)
        {
            var query = _dbSet
                .Include(p => p.DisabilityProfiles)
                .Include(p => p.AssignedWorker)
                .Include(p => p.Cases)
                .AsNoTracking()
                .AsQueryable();

            // Scope: specific worker only sees their assigned clients
            if (assignedWorkerId.HasValue)
            {
                query = query.Where(p => p.AssignedWorkerId == assignedWorkerId.Value);
            }
            // Scope: staff users see clients linked to their organization, including
            // clients assigned to other staff members in the same organization.
            else if (organizationId.HasValue)
            {
                query = query.Where(p =>
                    (p.AssignedWorker != null && p.AssignedWorker.OrganizationId == organizationId.Value) ||
                    p.Cases.Any(c => c.OrganizationId == organizationId.Value) ||
                    p.DataPermissions.Any(dp =>
                        dp.OrganizationId == organizationId.Value &&
                        dp.IsActive &&
                        (dp.ExpiryDate == null || dp.ExpiryDate > DateTime.UtcNow)));
            }

            // Text search
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var tokens = searchTerm
                    .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

                foreach (var token in tokens)
                {
                    var pattern = $"%{token}%";
                    query = query.Where(p =>
                        EF.Functions.Like(p.FirstName, pattern) ||
                        EF.Functions.Like(p.LastName, pattern) ||
                        EF.Functions.Like(p.IdentityNumber ?? string.Empty, pattern) ||
                        EF.Functions.Like(p.Email ?? string.Empty, pattern));
                }
            }

            // Province filter
            if (!string.IsNullOrEmpty(province) &&
                Enum.TryParse<Province>(province, out var provinceEnum))
            {
                query = query.Where(p => p.Province == provinceEnum);
            }

            // Disability type filter
            if (!string.IsNullOrEmpty(disabilityType))
            {
                query = query.Where(p =>
                    p.DisabilityProfiles.Any(dp => dp.DisabilityType == disabilityType));
            }

            // Active cases filter
            if (hasActiveCases == true)
            {
                query = query.Where(p => p.Cases.Any(c => c.Status == CaseStatus.Open));
            }
            else if (hasActiveCases == false)
            {
                query = query.Where(p => !p.Cases.Any(c => c.Status == CaseStatus.Open));
            }

            return await query
                .OrderBy(p => p.LastName)
                .ThenBy(p => p.FirstName)
                .ToListAsync(cancellationToken);
        }



        public async Task<IEnumerable<Person>> GetByOrganizationAsync(Guid organizationId, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(p => p.DisabilityProfiles)
                .Include(p => p.DataPermissions)
                .Where(p => p.DataPermissions.Any(dp =>
                    dp.OrganizationId == organizationId &&
                    dp.IsActive &&
                    (dp.ExpiryDate == null || dp.ExpiryDate > DateTime.UtcNow)))
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<Person>> GetByAssignedWorkerAsync(Guid workerId, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(p => p.DisabilityProfiles)
                .Include(p => p.Cases.Where(c => c.Status != CaseStatus.Closed))
                .Include(p => p.AssignedWorker)
                .Where(p => p.AssignedWorkerId == workerId)
                .OrderBy(p => p.LastName)
                .ThenBy(p => p.FirstName)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<Person>> GetByConsentStatusAsync(bool hasConsent, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(p => p.DisabilityProfiles)
                .Where(p => p.ConsentDataSharing == hasConsent)
                .OrderBy(p => p.LastName)
                .ThenBy(p => p.FirstName)
                .ToListAsync(cancellationToken);
        }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            // Detach any ApplicationUser entities that may have been loaded by the
            // Identity middleware into the same DbContext scope. ApplicationUser has a
            // ConcurrencyStamp (from IdentityUser) configured as a concurrency token;
            // if it was modified elsewhere, SaveChanges would fail with
            // DbUpdateConcurrencyException even though Person is the target of the save.
            foreach (var entry in _context.ChangeTracker.Entries<ApplicationUser>().ToList())
            {
                if (entry.State == EntityState.Modified || entry.State == EntityState.Unchanged)
                {
                    entry.State = EntityState.Detached;
                }
            }

            return await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task RemoveDisabilityProfilesAsync(Guid personId, Person person, CancellationToken cancellationToken = default)
        {
            var profilesToRemove = person.DisabilityProfiles.ToList();
            if (profilesToRemove.Any())
            {
                _context.Set<DisabilityProfile>().RemoveRange(profilesToRemove);
                person.DisabilityProfiles.Clear();
            }
        }

        public async Task DeleteDisabilityProfilesByPersonIdAsync(Guid personId, CancellationToken cancellationToken = default)
        {
            // Bypass the EF change tracker entirely. This avoids concurrency conflicts
            // on DELETE operations when the change tracker is in an inconsistent state.
            await _context.Database.ExecuteSqlInterpolatedAsync(
                $"DELETE FROM DisabilityProfiles WHERE PersonId = {personId}",
                cancellationToken);
        }

        public void ClearChangeTracker()
        {
            _context.ChangeTracker.Clear();
        }
    }
}
