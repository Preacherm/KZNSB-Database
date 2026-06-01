using DisabilityServices.Application.DTOs;
using DisabilityServices.Application.DTOs.Request;
using DisabilityServices.Core.Models.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DisabilityServices.Application.Interfaces
{
    public interface IPersonService
    {
        Task<PagedResult<PersonDto>> SearchPersonsAsync(PersonSearchRequest request, Guid currentUserId, CancellationToken cancellationToken = default);
        Task<PersonDto?> GetPersonByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<PersonDto?> GetPersonByIdNumberAsync(string idNumber, CancellationToken cancellationToken = default);
        Task<PersonDto> CreatePersonAsync(CreatePersonRequest request, Guid currentUserId, CancellationToken cancellationToken = default);
        Task<PersonDto?> UpdatePersonAsync(Guid id, UpdatePersonRequest request, Guid currentUserId, CancellationToken cancellationToken = default);
        Task DeletePersonAsync(Guid id, CancellationToken cancellationToken = default);
        Task GrantDataConsentAsync(Guid personId, GrantConsentRequest request, Guid grantedBy, CancellationToken cancellationToken = default);
        Task RevokeDataConsentAsync(Guid personId, RevokeConsentRequest request, Guid revokedBy, CancellationToken cancellationToken = default);
        Task<IEnumerable<PersonLookupDto>> LookupPersonsAsync(PersonSearchRequest request, CancellationToken cancellationToken = default);
        Task<PersonDto?> ReassignPersonWorkerAsync(Guid personId, Guid? newWorkerId, Guid currentUserId, CancellationToken cancellationToken = default);
    }
}
