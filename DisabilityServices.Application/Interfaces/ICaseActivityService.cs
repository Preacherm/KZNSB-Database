using DisabilityServices.Application.DTOs;
using DisabilityServices.Core.Models.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DisabilityServices.Application.Interfaces
{
    public interface ICaseActivityService
    {
        Task<PagedResult<CaseActivityDto>> SearchCaseActivitiesAsync(CaseActivitySearchDto searchDto);
        Task<CaseActivityDto?> GetCaseActivityByIdAsync(Guid id);
        Task<CaseActivityDto> CreateCaseActivityAsync(CreateCaseActivityDto createDto, Guid userId);
        Task<CaseActivityDto> UpdateCaseActivityAsync(Guid id, UpdateCaseActivityDto updateDto, Guid userId);
        Task<bool> DeleteCaseActivityAsync(Guid id, Guid userId);
        Task<List<CaseActivityDto>> GetActivitiesByCaseAsync(Guid caseId);
        Task<List<CaseActivityDto>> GetUpcomingActivitiesAsync(Guid? assignedToId = null);
        Task<List<CaseActivityDto>> GetOverdueActivitiesAsync(Guid? assignedToId = null);
        Task<bool> CompleteActivityAsync(Guid id, string outcome, Guid userId);
        Task<CaseDocumentationSummaryDto> GetDocumentationSummaryAsync(Guid caseId);
    }
}
