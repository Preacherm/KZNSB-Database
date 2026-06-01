using DisabilityServices.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DisabilityServices.Core.Interfaces.Services
{
    public interface IAuditService
    {
        // Main audit logging method that matches the entity structure
        Task LogAsync(
            string action,
            string tableName,
            Guid? recordId,
            Guid? userId,
            Guid? personId,
            object? oldValues,
            object? newValues,
            string? ipAddress,
            string? userAgent,
            CancellationToken cancellationToken = default);

        // Overload for backward compatibility with existing code
        Task LogAsync(
            string action,
            string tableName,
            Guid? recordId,
            string details,
            Guid? userId,
            string? ipAddress = null,
            string? userAgent = null,
            CancellationToken cancellationToken = default);

        // Simplified method for basic audit logging
        Task LogAsync(
            string action,
            string entityType,
            Guid entityId,
            string details,
            Guid userId,
            CancellationToken cancellationToken = default);

        // Specialized methods for specific audit scenarios
        Task LogDataAccessAsync(
            Guid personId,
            Guid userId,
            string action,
            string details,
            CancellationToken cancellationToken = default);

        Task LogConsentViolationAsync(
            Guid personId,
            Guid userId,
            string dataCategory,
            string reason,
            CancellationToken cancellationToken = default);

        // Query methods for audit reports
        Task<List<AuditLog>> GetAuditLogsAsync(
            string? tableName = null,
            Guid? recordId = null,
            Guid? userId = null,
            Guid? personId = null,
            DateTime? fromDate = null,
            DateTime? toDate = null,
            string? action = null,
            int skip = 0,
            int take = 100,
            CancellationToken cancellationToken = default);

        Task<int> GetAuditLogCountAsync(
            string? tableName = null,
            Guid? recordId = null,
            Guid? userId = null,
            Guid? personId = null,
            DateTime? fromDate = null,
            DateTime? toDate = null,
            string? action = null,
            CancellationToken cancellationToken = default);
    }
}