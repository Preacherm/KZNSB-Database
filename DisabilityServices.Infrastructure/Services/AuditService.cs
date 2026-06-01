using DisabilityServices.Core.Entities;
using DisabilityServices.Core.Interfaces.Repositories;
using DisabilityServices.Core.Interfaces.Services;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace DisabilityServices.Infrastructure.Services
{
    public class AuditService : IAuditService
    {
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly ILogger<AuditService> _logger;

        public AuditService(IAuditLogRepository auditLogRepository, ILogger<AuditService> logger)
        {
            _auditLogRepository = auditLogRepository;
            _logger = logger;
        }

        public async Task LogAsync(
            string action,
            string tableName,
            Guid? recordId,
            Guid? userId,
            Guid? personId,
            object? oldValues,
            object? newValues,
            string? ipAddress,
            string? userAgent,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var auditLog = new AuditLog
                {
                    Action = action,
                    TableName = tableName,
                    RecordId = recordId,
                    UserId = userId,
                    PersonId = personId,
                    OldValues = oldValues != null ? JsonSerializer.Serialize(oldValues) : null,
                    NewValues = newValues != null ? JsonSerializer.Serialize(newValues) : null,
                    IpAddress = ipAddress,
                    UserAgent = userAgent,
                    Timestamp = DateTime.UtcNow
                };

                await _auditLogRepository.AddAsync(auditLog, cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating audit log entry for action: {Action}", action);
                // Don't throw - audit failures shouldn't break the main operation
            }
        }

        public async Task LogDataAccessAsync(
            Guid personId,
            Guid userId,
            string action,
            string details,
            CancellationToken cancellationToken = default)
        {
            await LogAsync(
                $"DATA_ACCESS_{action}",
                "Persons",
                personId,
                userId,
                personId,
                null,
                new { Details = details },
                null,
                null,
                cancellationToken);
        }

        public async Task LogConsentViolationAsync(
            Guid personId,
            Guid userId,
            string dataCategory,
            string reason,
            CancellationToken cancellationToken = default)
        {
            await LogAsync(
                "CONSENT_VIOLATION",
                "DataPermissions",
                null,
                userId,
                personId,
                null,
                new { DataCategory = dataCategory, Reason = reason },
                null,
                null,
                cancellationToken);

            _logger.LogWarning("Consent violation: User {UserId} attempted to access {DataCategory} for Person {PersonId}. Reason: {Reason}",
                userId, dataCategory, personId, reason);
        }

        public Task<List<AuditLog>> GetAuditLogsAsync(
    string? tableName = null,
    Guid? recordId = null,
    Guid? userId = null,
    Guid? personId = null,
    DateTime? fromDate = null,
    DateTime? toDate = null,
    string? action = null,
    int skip = 0,
    int take = 100,
    CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<int> GetAuditLogCountAsync(
            string? tableName = null,
            Guid? recordId = null,
            Guid? userId = null,
            Guid? personId = null,
            DateTime? fromDate = null,
            DateTime? toDate = null,
            string? action = null,
            CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
        public async Task LogAsync(
    string action,
    string tableName,
    Guid? recordId,
    string details,
    Guid? userId,
    string? ipAddress = null,
    string? userAgent = null,
    CancellationToken cancellationToken = default)
        {
            await LogAsync(
                action,
                tableName,
                recordId,
                userId,
                null,
                null,
                new { Details = details },
                ipAddress,
                userAgent,
                cancellationToken);
        }

        public async Task LogAsync(
            string action,
            string entityType,
            Guid entityId,
            string details,
            Guid userId,
            CancellationToken cancellationToken = default)
        {
            await LogAsync(
                action,
                entityType,
                entityId,
                userId,
                null,
                null,
                new { Details = details },
                null,
                null,
                cancellationToken);
        }

    }
}
