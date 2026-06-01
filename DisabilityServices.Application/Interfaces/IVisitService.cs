using DisabilityServices.Application.DTOs;
using DisabilityServices.Core.Models.Common;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DisabilityServices.Application.Interfaces
{
    public interface IVisitService
    {
        Task<QuickVisitResultDto> QuickCreateAsync(QuickVisitRequest request, Guid currentUserId, CancellationToken cancellationToken = default);
        Task<VisitDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<PagedResult<VisitSummaryDto>> SearchVisitsAsync(VisitSearchRequest request, Guid currentUserId, CancellationToken cancellationToken = default);
        Task<IEnumerable<VisitSummaryDto>> GetTodaysVisitsAsync(Guid currentUserId, CancellationToken cancellationToken = default);
        Task<IEnumerable<VisitSummaryDto>> GetByPersonIdAsync(Guid personId, CancellationToken cancellationToken = default);
        Task<VisitDto?> UpdateAsync(Guid id, UpdateVisitRequest request, Guid currentUserId, CancellationToken cancellationToken = default);
    }
}
