using DisabilityServices.Core.Entities;
using DisabilityServices.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DisabilityServices.Core.Interfaces.Repositories
{
    public interface IPersonRepository : IRepository<Person>
    {
        Task<Person?> GetByIdNumberAsync(string idNumber, CancellationToken cancellationToken = default);
        Task<IEnumerable<Person>> SearchAsync(string searchTerm, string? province = null,
            string? disabilityType = null, bool? hasActiveCases = null,
            Guid? assignedWorkerId = null, Guid? organizationId = null,
            CancellationToken cancellationToken = default);
        Task<IEnumerable<Person>> GetByOrganizationAsync(Guid organizationId,
            CancellationToken cancellationToken = default);
        Task<IEnumerable<Person>> GetByConsentStatusAsync(bool hasConsent,
            CancellationToken cancellationToken = default);
        Task<IEnumerable<Person>> GetByAssignedWorkerAsync(Guid workerId,
            CancellationToken cancellationToken = default);
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
        Task RemoveDisabilityProfilesAsync(Guid personId, Person person, CancellationToken cancellationToken = default);
        /// <summary>
        /// Deletes all disability profiles for a person via raw SQL, bypassing the EF change tracker.
        /// Use this when you need to guarantee profile deletion without change tracker interference.
        /// </summary>
        Task DeleteDisabilityProfilesByPersonIdAsync(Guid personId, CancellationToken cancellationToken = default);
        /// <summary>
        /// Clears the EF change tracker so the next save starts from a clean state.
        /// </summary>
        void ClearChangeTracker();
        /// <summary>
        /// Loads only the Person and their DisabilityProfiles — no Cases, DataPermissions, or
        /// AssignedWorker — to keep the change tracker clean during updates.
        /// </summary>
        Task<Person?> GetByIdForUpdateAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
