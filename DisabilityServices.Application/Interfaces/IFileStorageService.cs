using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DisabilityServices.Application.Interfaces
{
    public interface IFileStorageService
    {
        Task<string> UploadFileAsync(Stream fileStream, string fileName, string contentType, string? folder = null);
        Task<Stream?> DownloadFileAsync(string filePath);
        Task<bool> DeleteFileAsync(string filePath);
        Task<bool> FileExistsAsync(string filePath);
        Task<long> GetFileSizeAsync(string filePath);
        Task<string> GetFileUrlAsync(string filePath, TimeSpan? expiry = null);
        Task<bool> CopyFileAsync(string sourceFilePath, string destinationFilePath);
        Task<bool> MoveFileAsync(string sourceFilePath, string destinationFilePath);
        string GetSafeFileName(string fileName);
        bool IsValidFileType(string fileName, string[] allowedExtensions);
        bool IsValidFileSize(long fileSize, long maxSize);
    }
}
