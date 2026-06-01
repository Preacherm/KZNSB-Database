using DisabilityServices.Application.DTOs;
using DisabilityServices.Core.Models.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DisabilityServices.Application.Interfaces
{
    public interface IFileManagementService
    {
        Task<FileInfoDto> UploadFileAsync(Stream fileStream, FileUploadDto uploadDto, Guid userId);
        Task<FileDownloadDto?> DownloadFileAsync(Guid fileId);
        Task<bool> DeleteFileAsync(Guid fileId, Guid userId);
        Task<PagedResult<FileInfoDto>> SearchFilesAsync(FileSearchDto searchDto);
        Task<FileInfoDto?> GetFileInfoAsync(Guid fileId);
        Task<List<FileInfoDto>> GetFilesByCaseAsync(Guid caseId);
        Task<List<FileInfoDto>> GetFilesByPersonAsync(Guid personId);
        Task<FileValidationResultDto> ValidateFileAsync(Stream fileStream, string fileName, string contentType);
        Task<bool> BulkFileOperationAsync(BulkFileOperationDto operationDto, Guid userId);
        Task<FileStorageStatsDto> GetStorageStatsAsync();
        Task<bool> ArchiveFilesAsync(DateTime beforeDate, Guid userId);
        Task<List<FileInfoDto>> GetOrphanedFilesAsync();
        Task<bool> CleanupOrphanedFilesAsync(Guid userId);
    }
}
