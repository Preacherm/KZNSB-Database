using DisabilityServices.Core.Entities;
using DisabilityServices.Core.Interfaces.Repositories;
using DisabilityServices.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DisabilityServices.Infrastructure.Repositories
{
    public class AuditLogRepository : IAuditLogRepository
    {
        private readonly DisabilityServicesDbContext _context;
        private readonly DbSet<AuditLog> _dbSet;

        public AuditLogRepository(DisabilityServicesDbContext context)
        {
            _context = context;
            _dbSet = context.Set<AuditLog>();
        }

        // ✅ IMPLEMENT: Missing Query property from interface
        public IQueryable<AuditLog> Query => _dbSet;

        public async Task<AuditLog> AddAsync(AuditLog auditLog, CancellationToken cancellationToken = default)
        {
            auditLog.Timestamp = DateTime.UtcNow;
            await _dbSet.AddAsync(auditLog, cancellationToken);
            // Note: Don't call SaveChangesAsync here - let the caller control transactions
            return auditLog;
        }

        // ✅ IMPLEMENT: Method from interface (was missing)
        public async Task<IEnumerable<AuditLog>> GetByEntityAsync(string entityType, Guid entityId, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Where(a => a.EntityType == entityType && a.EntityId == entityId)
                .OrderByDescending(a => a.Timestamp)
                .ToListAsync(cancellationToken);
        }

        // ✅ RENAME: Method signature to match interface (was GetByUserIdAsync)
        public async Task<IEnumerable<AuditLog>> GetByUserAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Where(a => a.UserId == userId)
                .OrderByDescending(a => a.Timestamp)
                .ToListAsync(cancellationToken);
        }

        // ✅ RENAME: Method signature to match interface (parameter names)
        public async Task<IEnumerable<AuditLog>> GetByDateRangeAsync(DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Where(a => a.Timestamp >= fromDate && a.Timestamp <= toDate)
                .OrderByDescending(a => a.Timestamp)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<AuditLog>> GetByActionAsync(string action, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Where(a => a.Action == action)
                .OrderByDescending(a => a.Timestamp)
                .ToListAsync(cancellationToken);
        }
    }
}