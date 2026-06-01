using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DisabilityServices.Application.DTOs
{
    public class FileUploadDto
    {
        public string FileName { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public long FileSize { get; set; }
        public string? Folder { get; set; }
        public string? Description { get; set; }
        public bool IsConfidential { get; set; }
        public string? Tags { get; set; }

        // Optional associations
        public Guid? CaseId { get; set; }
        public Guid? PersonId { get; set; }
        public Guid? AssessmentId { get; set; }
        public Guid? ServiceReferralId { get; set; }
        public Guid? CaseNoteId { get; set; }
    }

    public class FileDownloadDto
    {
        public string FileName { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public long FileSize { get; set; }
        public Stream FileStream { get; set; } = null!;
    }

    public class FileInfoDto
    {
        public Guid Id { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public long FileSize { get; set; }
        public string Description { get; set; } = string.Empty;
        public bool IsConfidential { get; set; }
        public string Tags { get; set; } = string.Empty;
        public string UploadedByName { get; set; } = string.Empty;
        public DateTime UploadedDate { get; set; }
        public string DownloadUrl { get; set; } = string.Empty;
        public bool CanDelete { get; set; }
        public bool CanDownload { get; set; }
    }

    public class FileSearchDto
    {
        public string? SearchTerm { get; set; }
        public string? FileType { get; set; }
        public Guid? CaseId { get; set; }
        public Guid? PersonId { get; set; }
        public Guid? UploadedById { get; set; }
        public bool? IsConfidential { get; set; }
        public DateTime? UploadedDateFrom { get; set; }
        public DateTime? UploadedDateTo { get; set; }
        public List<string>? Tags { get; set; }
        public long? MinFileSize { get; set; }
        public long? MaxFileSize { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }

    public class BulkFileOperationDto
    {
        public List<Guid> FileIds { get; set; } = new();
        public string Operation { get; set; } = string.Empty; // delete, move, copy, archive
        public string? DestinationFolder { get; set; }
        public Dictionary<string, object> Parameters { get; set; } = new();
    }

    public class FileValidationResultDto
    {
        public bool IsValid { get; set; }
        public List<string> Errors { get; set; } = new();
        public List<string> Warnings { get; set; } = new();
        public long FileSize { get; set; }
        public string DetectedContentType { get; set; } = string.Empty;
        public bool RequiresApproval { get; set; }
    }

    public class FileStorageStatsDto
    {
        public long TotalFiles { get; set; }
        public long TotalSizeBytes { get; set; }
        public string TotalSizeFormatted { get; set; } = string.Empty;
        public long AvailableSpaceBytes { get; set; }
        public string AvailableSpaceFormatted { get; set; } = string.Empty;
        public decimal StorageUtilizationPercentage { get; set; }
        public List<FileTypeStat> FileTypeStats { get; set; } = new();
        public List<MonthlyUploadStat> MonthlyUploadStats { get; set; } = new();
    }

    public class FileTypeStat
    {
        public string FileType { get; set; } = string.Empty;
        public int Count { get; set; }
        public long TotalSize { get; set; }
        public string TotalSizeFormatted { get; set; } = string.Empty;
    }

    public class MonthlyUploadStat
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public string MonthName { get; set; } = string.Empty;
        public int FileCount { get; set; }
        public long TotalSize { get; set; }
    }
}
