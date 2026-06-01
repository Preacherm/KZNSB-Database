using DisabilityServices.Application.DTOs;
using DisabilityServices.Core.Models.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DisabilityServices.Application.Interfaces
{
    public interface ICaseNoteService
    {
        Task<PagedResult<CaseNoteDto>> SearchCaseNotesAsync(CaseNoteSearchDto searchDto);
        Task<CaseNoteDto?> GetCaseNoteByIdAsync(Guid id);
        Task<CaseNoteDto> CreateCaseNoteAsync(CreateCaseNoteDto createDto, Guid userId);
        Task<CaseNoteDto> UpdateCaseNoteAsync(Guid id, UpdateCaseNoteDto updateDto, Guid userId);
        Task<bool> DeleteCaseNoteAsync(Guid id, Guid userId);
        Task<List<CaseNoteDto>> GetCaseNotesByCaseAsync(Guid caseId);
        Task<bool> ApproveCaseNoteAsync(Guid id, Guid approverId);
        Task<bool> RejectCaseNoteAsync(Guid id, Guid approverId, string reason);
        Task<List<CaseNoteDto>> GetPendingApprovalsAsync(Guid? approverId = null);
        Task<List<CaseNoteDto>> GetOverdueFollowUpsAsync(Guid? assignedToId = null);
        Task<bool> CompleteFollowUpAsync(Guid id, Guid userId);

        // Comments
        Task<CaseNoteCommentDto> AddCommentAsync(Guid caseNoteId, CreateCaseNoteCommentDto createDto, Guid userId);
        Task<CaseNoteCommentDto> UpdateCommentAsync(Guid commentId, UpdateCaseNoteCommentDto updateDto, Guid userId);
        Task<bool> DeleteCommentAsync(Guid commentId, Guid userId);
    }
}
