using DisabilityServices.Application.DTOs;
using DisabilityServices.Core.Models.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DisabilityServices.Application.Interfaces
{
    public interface ICaseDocumentService
    {
        Task<PagedResult<CaseDocumentDto>> SearchCaseDocumentsAsync(CaseDocumentSearchDto searchDto);
        Task<CaseDocumentDto?> GetCaseDocumentByIdAsync(Guid id);
        Task<CaseDocumentDto> CreateCaseDocumentAsync(CreateCaseDocumentDto createDto, Guid userId);
        Task<CaseDocumentDto> UpdateCaseDocumentAsync(Guid id, UpdateCaseDocumentDto updateDto, Guid userId);
        Task<bool> DeleteCaseDocumentAsync(Guid id, Guid userId);
        Task<List<CaseDocumentDto>> GetDocumentsByCaseAsync(Guid caseId);
        Task<bool> ApproveCaseDocumentAsync(Guid id, Guid approverId);
        Task<bool> RejectCaseDocumentAsync(Guid id, Guid approverId, string reason);
        Task<List<CaseDocumentDto>> GetPendingApprovalsAsync();
        Task<List<CaseDocumentDto>> GetExpiringDocumentsAsync(int daysAhead = 30);
        Task<Stream> DownloadDocumentAsync(Guid id);
        Task<bool> UploadDocumentFileAsync(Guid id, Stream fileStream, string fileName, string contentType);
    }
}
