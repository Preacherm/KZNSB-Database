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
    public class VisitRepository : IVisitRepository
    {
        private readonly DisabilityServicesDbContext _context;
        private readonly DbSet<Visit> _dbSet;

        public VisitRepository(DisabilityServicesDbContext context)
        {
            _context = context;
            _dbSet = context.Set<Visit>();
        }

        public IQueryable<Visit> AsQueryable()
        {
            return _dbSet;
        }

        public async Task<Visit?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(v => v.Person)
                .Include(v => v.Case)
                .Include(v => v.Service)
                .Include(v => v.ServiceType)
                .Include(v => v.ServiceReferral)
                .FirstOrDefaultAsync(v => v.Id == id, cancellationToken);
        }

        public async Task<IEnumerable<Visit>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(v => v.Person)
                .Include(v => v.ServiceType)
                .OrderByDescending(v => v.VisitDate)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<Visit>> FindAsync(Expression<Func<Visit, bool>> predicate, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Where(predicate)
                .Include(v => v.Person)
                .Include(v => v.ServiceType)
                .OrderByDescending(v => v.VisitDate)
                .ToListAsync(cancellationToken);
        }

        public async Task<Visit> AddAsync(Visit entity, CancellationToken cancellationToken = default)
        {
            entity.CreatedAt = DateTime.UtcNow;
            entity.UpdatedAt = DateTime.UtcNow;
            await _dbSet.AddAsync(entity, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
            return entity;
        }

        public async Task<Visit> UpdateAsync(Visit entity, CancellationToken cancellationToken = default)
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
                await _context.SaveChangesAsync(cancellationToken);
            }
        }

        public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _dbSet.AnyAsync(e => e.Id == id, cancellationToken);
        }

        public async Task<int> CountAsync(Expression<Func<Visit, bool>>? predicate = null, CancellationToken cancellationToken = default)
        {
            if (predicate == null)
                return await _dbSet.CountAsync(cancellationToken);

            return await _dbSet.CountAsync(predicate, cancellationToken);
        }

        // IVisitRepository specific methods

        public async Task<IEnumerable<Visit>> GetByPersonIdAsync(Guid personId, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(v => v.ServiceType)
                .Include(v => v.Service)
                .Include(v => v.Case)
                .Where(v => v.PersonId == personId)
                .OrderByDescending(v => v.VisitDate)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<Visit>> GetByCaseIdAsync(Guid caseId, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(v => v.Person)
                .Include(v => v.ServiceType)
                .Include(v => v.Service)
                .Where(v => v.CaseId == caseId)
                .OrderByDescending(v => v.VisitDate)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<Visit>> GetTodaysVisitsAsync(Guid? workerId = null, CancellationToken cancellationToken = default)
        {
            var today = DateTime.UtcNow.Date;
            var query = _dbSet
                .Include(v => v.Person)
                .Include(v => v.ServiceType)
                .Where(v => v.VisitDate.Date == today);

            if (workerId.HasValue)
            {
                query = query.Where(v => v.CreatedById == workerId.Value);
            }

            return await query
                .OrderByDescending(v => v.VisitDate)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<Visit>> GetByDateRangeAsync(DateTime from, DateTime to, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(v => v.Person)
                .Include(v => v.ServiceType)
                .Where(v => v.VisitDate >= from && v.VisitDate <= to)
                .OrderByDescending(v => v.VisitDate)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<Visit>> GetByStatusAsync(VisitStatus status, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(v => v.Person)
                .Include(v => v.ServiceType)
                .Where(v => v.Status == status)
                .OrderByDescending(v => v.VisitDate)
                .ToListAsync(cancellationToken);
        }
    }
}
