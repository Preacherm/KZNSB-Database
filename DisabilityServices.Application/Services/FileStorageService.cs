using DisabilityServices.Application.Interfaces;
using DisabilityServices.Core.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace DisabilityServices.Infrastructure.Services
{
    public class FileStorageService : IFileStorageService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<FileStorageService> _logger;
        private readonly string _basePath;
        private readonly string[] _allowedExtensions;
        private readonly long _maxFileSize;

        public FileStorageService(IConfiguration configuration, ILogger<FileStorageService> logger)
        {
            _configuration = configuration;
            _logger = logger;
            _basePath = _configuration["FileStorage:BasePath"] ?? Path.Combine(Directory.GetCurrentDirectory(), "uploads");

            // Fixed: Use GetChildren() and Select() instead of Get<string[]>()
            _allowedExtensions = _configuration.GetSection("FileStorage:AllowedExtensions").GetChildren()
                .Select(x => x.Value)
                .Where(x => !string.IsNullOrEmpty(x))
                .ToArray();

            // Fallback to default extensions if none configured
            if (_allowedExtensions.Length == 0)
            {
                _allowedExtensions = new[] { ".pdf", ".doc", ".docx", ".jpg", ".jpeg", ".png", ".gif", ".xlsx", ".xls", ".txt" };
            }

            _maxFileSize = GetConfigurationValue("FileStorage:MaxFileSizeBytes", 10485760L); // 10MB default

            // Ensure base directory exists
            Directory.CreateDirectory(_basePath);
        }

        private long GetConfigurationValue(string key, long defaultValue)
        {
            var value = _configuration[key];
            if (string.IsNullOrEmpty(value))
                return defaultValue;

            if (long.TryParse(value, out var result))
                return result;

            return defaultValue;
        }

        public async Task<string> UploadFileAsync(Stream fileStream, string fileName, string contentType, string? folder = null)
        {
            try
            {
                // Validate file
                if (!IsValidFileType(fileName, _allowedExtensions))
                    throw new ArgumentException($"File type not allowed: {Path.GetExtension(fileName)}");

                if (!IsValidFileSize(fileStream.Length, _maxFileSize))
                    throw new ArgumentException($"File size exceeds maximum allowed size: {_maxFileSize} bytes");

                // Generate safe file name
                var safeFileName = GetSafeFileName(fileName);
                var timestamp = DateTime.UtcNow.ToString("yyyyMMdd_HHmmss");
                var uniqueFileName = $"{timestamp}_{Guid.NewGuid():N}_{safeFileName}";

                // Create folder path
                var folderPath = string.IsNullOrEmpty(folder) ? _basePath : Path.Combine(_basePath, folder);
                Directory.CreateDirectory(folderPath);

                // Create full file path
                var filePath = Path.Combine(folderPath, uniqueFileName);
                var relativePath = Path.GetRelativePath(_basePath, filePath);

                // Save file
                using var fileStreamOut = new FileStream(filePath, FileMode.Create);
                await fileStream.CopyToAsync(fileStreamOut);

                _logger.LogInformation("File uploaded successfully: {FilePath}", relativePath);
                return relativePath.Replace(Path.DirectorySeparatorChar, '/');
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading file: {FileName}", fileName);
                throw;
            }
        }

        public async Task<Stream?> DownloadFileAsync(string filePath)
        {
            try
            {
                var fullPath = Path.Combine(_basePath, filePath.Replace('/', Path.DirectorySeparatorChar));

                if (!File.Exists(fullPath))
                {
                    _logger.LogWarning("File not found: {FilePath}", filePath);
                    return null;
                }

                var fileStream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read);
                return fileStream;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error downloading file: {FilePath}", filePath);
                return null;
            }
        }

        public async Task<bool> DeleteFileAsync(string filePath)
        {
            try
            {
                var fullPath = Path.Combine(_basePath, filePath.Replace('/', Path.DirectorySeparatorChar));

                if (File.Exists(fullPath))
                {
                    File.Delete(fullPath);
                    _logger.LogInformation("File deleted: {FilePath}", filePath);
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting file: {FilePath}", filePath);
                return false;
            }
        }

        public async Task<bool> FileExistsAsync(string filePath)
        {
            var fullPath = Path.Combine(_basePath, filePath.Replace('/', Path.DirectorySeparatorChar));
            return File.Exists(fullPath);
        }

        public async Task<long> GetFileSizeAsync(string filePath)
        {
            var fullPath = Path.Combine(_basePath, filePath.Replace('/', Path.DirectorySeparatorChar));

            if (File.Exists(fullPath))
            {
                var fileInfo = new FileInfo(fullPath);
                return fileInfo.Length;
            }

            return 0;
        }

        public async Task<string> GetFileUrlAsync(string filePath, TimeSpan? expiry = null)
        {
            // For local file storage, return a relative URL
            // In cloud storage, this would return a signed URL
            return $"/api/files/download/{Uri.EscapeDataString(filePath)}";
        }

        public async Task<bool> CopyFileAsync(string sourceFilePath, string destinationFilePath)
        {
            try
            {
                var sourcePath = Path.Combine(_basePath, sourceFilePath.Replace('/', Path.DirectorySeparatorChar));
                var destPath = Path.Combine(_basePath, destinationFilePath.Replace('/', Path.DirectorySeparatorChar));

                if (!File.Exists(sourcePath))
                    return false;

                Directory.CreateDirectory(Path.GetDirectoryName(destPath)!);
                File.Copy(sourcePath, destPath, true);

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error copying file from {Source} to {Destination}", sourceFilePath, destinationFilePath);
                return false;
            }
        }

        public async Task<bool> MoveFileAsync(string sourceFilePath, string destinationFilePath)
        {
            try
            {
                var sourcePath = Path.Combine(_basePath, sourceFilePath.Replace('/', Path.DirectorySeparatorChar));
                var destPath = Path.Combine(_basePath, destinationFilePath.Replace('/', Path.DirectorySeparatorChar));

                if (!File.Exists(sourcePath))
                    return false;

                Directory.CreateDirectory(Path.GetDirectoryName(destPath)!);
                File.Move(sourcePath, destPath);

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error moving file from {Source} to {Destination}", sourceFilePath, destinationFilePath);
                return false;
            }
        }

        public string GetSafeFileName(string fileName)
        {
            // Remove invalid characters
            var invalidChars = Path.GetInvalidFileNameChars();
            var safeName = new string(fileName.Where(c => !invalidChars.Contains(c)).ToArray());

            // Remove additional unsafe characters
            safeName = Regex.Replace(safeName, @"[^\w\-_\.]", "");

            // Ensure it's not empty
            if (string.IsNullOrWhiteSpace(safeName))
                safeName = "file";

            return safeName;
        }

        public bool IsValidFileType(string fileName, string[] allowedExtensions)
        {
            var extension = Path.GetExtension(fileName).ToLowerInvariant();
            return allowedExtensions.Contains(extension);
        }

        public bool IsValidFileSize(long fileSize, long maxSize)
        {
            return fileSize > 0 && fileSize <= maxSize;
        }
    }
}