using DisabilityServices.Application.DTOs;
using DisabilityServices.Core.Models.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DisabilityServices.Application.Interfaces
{
    public interface IAssessmentService
    {
        Task<PagedResult<AssessmentDto>> SearchAssessmentsAsync(AssessmentSearchDto searchDto);
        Task<AssessmentDto?> GetAssessmentByIdAsync(Guid id);
        Task<AssessmentDto> CreateAssessmentAsync(CreateAssessmentDto createDto, Guid userId);
        Task<AssessmentDto> UpdateAssessmentAsync(Guid id, UpdateAssessmentDto updateDto, Guid userId);
        Task<bool> CancelAssessmentAsync(Guid id, Guid userId, string reason);
        Task<bool> RescheduleAssessmentAsync(Guid id, DateTime newDate, Guid userId);
        Task<List<AssessmentDto>> GetAssessmentsByPersonAsync(Guid personId);
        Task<List<AssessmentDto>> GetAssessmentsByCaseAsync(Guid caseId);
        Task<List<AssessmentDto>> GetUpcomingAssessmentsAsync(Guid? assessorId = null);
        Task<List<AssessmentDto>> GetOverdueAssessmentsAsync();
        Task<AssessmentSummaryDto> GetAssessmentSummaryAsync(Guid? assessorId = null);
        Task<string> GenerateAssessmentNumberAsync();
    }
}
