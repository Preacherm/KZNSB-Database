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
    public class CaseRepository : ICaseRepository
    {
        private readonly DisabilityServicesDbContext _context;
        private readonly DbSet<Case> _dbSet;

        public CaseRepository(DisabilityServicesDbContext context)
        {
            _context = context;
            _dbSet = context.Set<Case>();
        }

        public IQueryable<Case> Query => _dbSet;

        public IQueryable<Case> AsQueryable()
        {
            return _dbSet;
        }

        public async Task<Case?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(c => c.Person)
                .Include(c => c.PrimaryWorker)
                .Include(c => c.Organization)
                .Include(c => c.ServiceReferrals)
                    .ThenInclude(r => r.Service)
                .Include(c => c.Assessments)
                .Include(c => c.CaseNotes)
                    .ThenInclude(n => n.Author)
                .Include(c => c.CaseDocuments)
                .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
        }

        public async Task<IEnumerable<Case>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(c => c.Person)
                .Include(c => c.PrimaryWorker)
                .Include(c => c.Organization)
                .Include(c => c.ServiceReferrals)
                .Include(c => c.CaseNotes)
                .Include(c => c.CaseDocuments)
                .Include(c => c.Assessments)
                .Include(c => c.Participants)
                .Include(c => c.CaseActivities)
                .Include(c => c.InternalReferrals)
                .OrderByDescending(c => c.UpdatedAt)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<Case>> FindAsync(Expression<Func<Case, bool>> predicate, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Where(predicate)
                .Include(c => c.Person)
                .Include(c => c.PrimaryWorker)
                .Include(c => c.Organization)
                .ToListAsync(cancellationToken);
        }

        public async Task<Case> AddAsync(Case entity, CancellationToken cancellationToken = default)
        {
            entity.CreatedAt = DateTime.UtcNow;
            entity.UpdatedAt = DateTime.UtcNow;
            await _dbSet.AddAsync(entity, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
            return entity;
        }

        public async Task<Case> UpdateAsync(Case entity, CancellationToken cancellationToken = default)
        {
            entity.UpdatedAt = DateTime.UtcNow;
            _dbSet.Update(entity);
            await _context.SaveChangesAsync(cancellationToken);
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

        public async Task<int> CountAsync(Expression<Func<Case, bool>>? predicate = null, CancellationToken cancellationToken = default)
        {
            if (predicate == null)
                return await _dbSet.CountAsync(cancellationToken);

            return await _dbSet.CountAsync(predicate, cancellationToken);
        }

        // ICaseRepository specific methods
        public async Task<IEnumerable<Case>> GetByPersonIdAsync(Guid personId, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(c => c.Person)
                .Include(c => c.PrimaryWorker)
                .Include(c => c.Organization)
                .Include(c => c.ServiceReferrals)
                .Include(c => c.CaseNotes)
                .Include(c => c.CaseDocuments)
                .Include(c => c.Assessments)
                .Include(c => c.Participants)
                .Include(c => c.CaseActivities)
                .Include(c => c.InternalReferrals)
                .Where(c => c.PersonId == personId)
                .OrderByDescending(c => c.OpenedDate)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<Case>> GetByWorkerIdAsync(Guid workerId, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(c => c.Person)
                .Include(c => c.PrimaryWorker)
                .Include(c => c.Organization)
                .Include(c => c.ServiceReferrals)
                .Include(c => c.CaseNotes)
                .Include(c => c.CaseDocuments)
                .Include(c => c.Assessments)
                .Include(c => c.Participants)
                .Include(c => c.CaseActivities)
                .Include(c => c.InternalReferrals)
                .Where(c =>
                    c.PrimaryWorkerId == workerId ||
                    c.Participants.Any(p => p.UserId == workerId && !p.LeftAt.HasValue) ||
                    c.CaseActivities.Any(a => a.PerformedById == workerId || a.CreatedById == workerId) ||
                    c.InternalReferrals.Any(r => r.ToUserId == workerId || r.FromUserId == workerId))
                .OrderByDescending(c => c.UpdatedAt)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<Case>> GetByOrganizationIdAsync(Guid organizationId, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(c => c.Person)
                .Include(c => c.PrimaryWorker)
                .Include(c => c.Organization)
                .Include(c => c.ServiceReferrals)
                .Include(c => c.CaseNotes)
                .Include(c => c.CaseDocuments)
                .Include(c => c.Assessments)
                .Include(c => c.Participants)
                .Include(c => c.CaseActivities)
                .Include(c => c.InternalReferrals)
                .Where(c => c.OrganizationId == organizationId)
                .OrderByDescending(c => c.UpdatedAt)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<Case>> GetByStatusAsync(CaseStatus status, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(c => c.Person)
                .Include(c => c.PrimaryWorker)
                .Include(c => c.Organization)
                .Where(c => c.Status == status)
                .OrderByDescending(c => c.UpdatedAt)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<Case>> GetOverdueCasesAsync(DateTime cutoffDate, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(c => c.Person)
                .Include(c => c.PrimaryWorker)
                .Include(c => c.Organization)
                .Where(c => c.Status == CaseStatus.Open && c.UpdatedAt < cutoffDate)
                .OrderBy(c => c.UpdatedAt)
                .ToListAsync(cancellationToken);
        }
    }
}
