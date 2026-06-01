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
    public interface ICaseService
    {
        Task<PagedResult<CaseDto>> GetCasesForUserAsync(Guid userId, CaseSearchRequest request, CancellationToken cancellationToken = default);
        Task<CaseDto?> GetCaseByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<CaseDto> CreateCaseAsync(CreateCaseRequest request, Guid currentUserId, CancellationToken cancellationToken = default);
        Task<CaseDto?> UpdateCaseAsync(Guid id, UpdateCaseRequest request, Guid currentUserId, CancellationToken cancellationToken = default);
        Task<ServiceReferralDto> CreateReferralAsync(Guid caseId, CreateServiceReferralRequest request, Guid currentUserId, CancellationToken cancellationToken = default);
        Task CloseCaseAsync(Guid id, string reason, Guid currentUserId, CancellationToken cancellationToken = default);
        Task ReopenCaseAsync(Guid id, string reason, Guid currentUserId, CancellationToken cancellationToken = default);
        Task<IEnumerable<CaseDto>> GetOverdueCasesAsync(int daysSinceUpdate, CancellationToken cancellationToken = default);
        Task<DashboardStatsDto> GetDashboardStatsAsync(Guid userId, string userRole, Guid? organizationId, CancellationToken cancellationToken = default);
    }
}
