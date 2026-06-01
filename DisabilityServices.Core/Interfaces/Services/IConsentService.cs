using DisabilityServices.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DisabilityServices.Core.Interfaces.Services
{
    public interface IConsentService
    {
        Task<bool> CheckConsentAsync(Guid personId, Guid requestingUserId, string dataCategory, CancellationToken cancellationToken = default);
        Task GrantConsentAsync(Guid personId, IEnumerable<DataPermission> permissions, Guid grantedBy, CancellationToken cancellationToken = default);
        Task RevokeConsentAsync(Guid personId, Guid consentId, string reason, Guid revokedBy, CancellationToken cancellationToken = default);
        Task<IEnumerable<DataPermission>> GetActivePermissionsAsync(Guid personId, CancellationToken cancellationToken = default);
        Task LogDataAccessAsync(Guid personId, Guid userId, string action, string details, CancellationToken cancellationToken = default);
        Task CleanupExpiredPermissionsAsync(CancellationToken cancellationToken = default);
    }
}
