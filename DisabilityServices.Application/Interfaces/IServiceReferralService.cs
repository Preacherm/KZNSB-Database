using DisabilityServices.Application.DTOs;
using DisabilityServices.Core.Models.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DisabilityServices.Application.Interfaces
{
    public interface IServiceReferralService
    {
        Task<PagedResult<ServiceReferralDto>> SearchReferralsAsync(ServiceReferralSearchDto searchDto);
        Task<ServiceReferralDto?> GetReferralByIdAsync(Guid id);
        Task<ServiceReferralDto> CreateReferralAsync(CreateServiceReferralDto createDto, Guid userId);
        Task<ServiceReferralDto> UpdateReferralAsync(Guid id, UpdateServiceReferralDto updateDto, Guid userId);
        Task<bool> CancelReferralAsync(Guid id, Guid userId, string reason);
        Task<List<ServiceReferralDto>> GetReferralsByCaseAsync(Guid caseId);
        Task<List<ServiceReferralDto>> GetOverdueReferralsAsync();
        Task<List<ServiceReferralDto>> GetPendingReferralsAsync(Guid? organizationId = null);
        Task<Dictionary<string, int>> GetReferralStatisticsAsync(Guid? organizationId = null);
    }
}
