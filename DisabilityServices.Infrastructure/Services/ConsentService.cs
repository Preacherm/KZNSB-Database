using DisabilityServices.Core.Entities;
using DisabilityServices.Core.Interfaces.Repositories;
using DisabilityServices.Core.Interfaces.Services;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DisabilityServices.Infrastructure.Services
{
    public class ConsentService : IConsentService
    {
        private readonly IDataPermissionRepository _dataPermissionRepository;
        private readonly IPersonRepository _personRepository;
        private readonly IAuditService _auditService;
        private readonly ILogger<ConsentService> _logger;
        private readonly IApplicationUserRepository _userRepository;

        public ConsentService(
            IDataPermissionRepository dataPermissionRepository,
            IPersonRepository personRepository,
            IAuditService auditService,
            IApplicationUserRepository userRepository,
            ILogger<ConsentService> logger)
        {
            _dataPermissionRepository = dataPermissionRepository;
            _personRepository = personRepository;
            _auditService = auditService;
            _logger = logger;
            _userRepository = userRepository;
        }

        public async Task<bool> CheckConsentAsync(
            Guid personId,
            Guid requestingUserId,
            string dataCategory,
            CancellationToken cancellationToken = default)
        {
            try
            {
                // Check if person has given general consent
                var person = await _personRepository.GetByIdAsync(personId, cancellationToken);
                if (person?.ConsentDataSharing != true)
                {
                    await _auditService.LogConsentViolationAsync(
                        personId, requestingUserId, dataCategory, "No general consent", cancellationToken);
                    return false;
                }

                // Check specific data permissions
                var hasPermission = await _dataPermissionRepository.HasPermissionAsync(
                    personId, requestingUserId, dataCategory, cancellationToken);

                if (!hasPermission)
                {
                    await _auditService.LogConsentViolationAsync(
                        personId, requestingUserId, dataCategory, "No specific permission", cancellationToken);
                }

                return hasPermission;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking consent for Person {PersonId}, User {UserId}, Category {DataCategory}",
                    personId, requestingUserId, dataCategory);
                return false;
            }
        }

        public async Task GrantConsentAsync(
            Guid personId,
            IEnumerable<DataPermission> permissions,
            Guid grantedBy,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var person = await _personRepository.GetByIdAsync(personId, cancellationToken);
                if (person == null)
                    throw new ArgumentException("Person not found", nameof(personId));

                // Update general consent
                person.ConsentDataSharing = true;
                person.ConsentTimestamp = DateTime.UtcNow;
                await _personRepository.UpdateAsync(person, cancellationToken);

                // Create specific permissions
                foreach (var permission in permissions)
                {
                    await _dataPermissionRepository.AddAsync(permission, cancellationToken);
                }

                await _auditService.LogAsync(
                    "CONSENT_GRANTED",
                    "DataPermissions",
                    null,
                    grantedBy,
                    personId,
                    null,
                    new { PermissionCount = permissions.Count() },
                    null,
                    null,
                    cancellationToken);

                _logger.LogInformation("Data consent granted for person {PersonId} by {GrantedBy}",
                    personId, grantedBy);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error granting consent for person {PersonId}", personId);
                throw;
            }
        }

        public async Task RevokeConsentAsync(
            Guid personId,
            Guid consentId,
            string reason,
            Guid revokedBy,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userRepository.GetByIdAsync(revokedBy, cancellationToken);
                if (user == null) throw new Exception("User not found");

                var permission = await _dataPermissionRepository.GetByIdAsync(consentId, cancellationToken);
                if (permission == null || permission.PersonId != personId)
                    throw new ArgumentException("Data permission not found", nameof(consentId));

                permission.IsActive = false;
                permission.UpdatedBy = user;
                await _dataPermissionRepository.UpdateAsync(permission, cancellationToken);

                await _auditService.LogAsync(
                    "CONSENT_REVOKED",
                    "DataPermissions",
                    consentId,
                    revokedBy,
                    personId,
                    null,
                    new { Reason = reason },
                    null,
                    null,
                    cancellationToken);

                _logger.LogInformation("Data consent revoked for person {PersonId} by {RevokedBy}. Reason: {Reason}",
                    personId, revokedBy, reason);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error revoking consent {ConsentId} for person {PersonId}",
                    consentId, personId);
                throw;
            }
        }

        public async Task<IEnumerable<DataPermission>> GetActivePermissionsAsync(
            Guid personId,
            CancellationToken cancellationToken = default)
        {
            var permissions = await _dataPermissionRepository.GetByPersonIdAsync(personId, cancellationToken);
            return permissions.Where(p => p.IsActive && (p.ExpiryDate == null || p.ExpiryDate > DateTime.UtcNow));
        }

        public async Task LogDataAccessAsync(
            Guid personId,
            Guid userId,
            string action,
            string details,
            CancellationToken cancellationToken = default)
        {
            await _auditService.LogDataAccessAsync(personId, userId, action, details, cancellationToken);
        }

        public async Task CleanupExpiredPermissionsAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var expiredPermissions = await _dataPermissionRepository.GetExpiredPermissionsAsync(cancellationToken);

                foreach (var permission in expiredPermissions)
                {
                    permission.IsActive = false;
                    //permission.UpdatedBy = "SYSTEM";
                    await _dataPermissionRepository.UpdateAsync(permission, cancellationToken);
                }

                _logger.LogInformation("Cleaned up {Count} expired permissions", expiredPermissions.Count());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error cleaning up expired permissions");
            }
        }
    }
}
