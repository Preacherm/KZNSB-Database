using DisabilityServices.Application.DTOs;
using DisabilityServices.Application.Interfaces;
using DisabilityServices.Core.Models.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DisabilityServices.API.Controllers
{
    [ApiController]
    [Route("api/files")]
    [Authorize]
    public class FilesController : ControllerBase
    {
        private readonly IFileManagementService _fileService;
        private readonly ILogger<FilesController> _logger;

        public FilesController(IFileManagementService fileService, ILogger<FilesController> logger)
        {
            _fileService = fileService;
            _logger = logger;
        }

        /// <summary>
        /// Upload a file
        /// </summary>
        [HttpPost("upload")]
        [Consumes("multipart/form-data")]
        [ProducesResponseType(typeof(FileInfoDto), 201)]
        [ProducesResponseType(400)]
        public async Task<ActionResult<FileInfoDto>> UploadFile([FromForm] FileUploadRequest uploadRequest)
        {
            if (uploadRequest.File == null || uploadRequest.File.Length == 0)
                return BadRequest("No file provided");

            // Create the upload DTO from the request
            var uploadDto = new FileUploadDto
            {
                FileName = uploadRequest.File.FileName,
                ContentType = uploadRequest.File.ContentType,
                FileSize = uploadRequest.File.Length,
                Folder = uploadRequest.Folder,
                Description = uploadRequest.Description,
                IsConfidential = uploadRequest.IsConfidential,
                Tags = uploadRequest.Tags,
                CaseId = uploadRequest.CaseId,
                PersonId = uploadRequest.PersonId,
                AssessmentId = uploadRequest.AssessmentId,
                ServiceReferralId = uploadRequest.ServiceReferralId,
                CaseNoteId = uploadRequest.CaseNoteId
            };

            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);

            using var stream = uploadRequest.File.OpenReadStream();
            var fileInfo = await _fileService.UploadFileAsync(stream, uploadDto, userId);

            return CreatedAtAction(nameof(GetFileInfo), new { id = fileInfo.Id }, fileInfo);
        }

        /// <summary>
        /// Download a file
        /// </summary>
        [HttpGet("download/{id}")]
        [ProducesResponseType(typeof(FileStreamResult), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> DownloadFile(Guid id)
        {
            var fileDownload = await _fileService.DownloadFileAsync(id);
            if (fileDownload == null)
                return NotFound();

            return File(fileDownload.FileStream, fileDownload.ContentType, fileDownload.FileName);
        }

        /// <summary>
        /// Get file information
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(FileInfoDto), 200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<FileInfoDto>> GetFileInfo(Guid id)
        {
            var fileInfo = await _fileService.GetFileInfoAsync(id);
            if (fileInfo == null)
                return NotFound();

            return Ok(fileInfo);
        }

        /// <summary>
        /// Delete a file
        /// </summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> DeleteFile(Guid id)
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
            var deleted = await _fileService.DeleteFileAsync(id, userId);

            if (!deleted)
                return NotFound();

            return NoContent();
        }

        /// <summary>
        /// Search files
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(PagedResult<FileInfoDto>), 200)]
        public async Task<ActionResult<PagedResult<FileInfoDto>>> SearchFiles([FromQuery] FileSearchDto searchDto)
        {
            var result = await _fileService.SearchFilesAsync(searchDto);
            return Ok(result);
        }

        /// <summary>
        /// Get files for a case
        /// </summary>
        [HttpGet("case/{caseId}")]
        [ProducesResponseType(typeof(List<FileInfoDto>), 200)]
        public async Task<ActionResult<List<FileInfoDto>>> GetFilesByCase(Guid caseId)
        {
            var files = await _fileService.GetFilesByCaseAsync(caseId);
            return Ok(files);
        }

        /// <summary>
        /// Get files for a person
        /// </summary>
        [HttpGet("person/{personId}")]
        [ProducesResponseType(typeof(List<FileInfoDto>), 200)]
        public async Task<ActionResult<List<FileInfoDto>>> GetFilesByPerson(Guid personId)
        {
            var files = await _fileService.GetFilesByPersonAsync(personId);
            return Ok(files);
        }

        /// <summary>
        /// Validate a file before upload
        /// </summary>
        [HttpPost("validate")]
        [Consumes("multipart/form-data")]
        [ProducesResponseType(typeof(FileValidationResultDto), 200)]
        public async Task<ActionResult<FileValidationResultDto>> ValidateFile([FromForm] IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file provided");

            using var stream = file.OpenReadStream();
            var validation = await _fileService.ValidateFileAsync(stream, file.FileName, file.ContentType);

            return Ok(validation);
        }

        /// <summary>
        /// Get storage statistics
        /// </summary>
        [HttpGet("storage-stats")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(FileStorageStatsDto), 200)]
        public async Task<ActionResult<FileStorageStatsDto>> GetStorageStats()
        {
            var stats = await _fileService.GetStorageStatsAsync();
            return Ok(stats);
        }

        /// <summary>
        /// Perform bulk operations on files
        /// </summary>
        [HttpPost("bulk-operation")]
        [Authorize(Roles = "Admin,Supervisor")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> BulkFileOperation(BulkFileOperationDto operationDto)
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
            var success = await _fileService.BulkFileOperationAsync(operationDto, userId);

            if (!success)
                return BadRequest("Bulk operation failed");

            return Ok();
        }
    }

    /// <summary>
    /// Request model for file upload that combines the file and metadata
    /// </summary>
    public class FileUploadRequest
    {
        /// <summary>
        /// The file to upload
        /// </summary>
        public IFormFile File { get; set; } = null!;

        /// <summary>
        /// Folder to store the file in
        /// </summary>
        public string? Folder { get; set; }

        /// <summary>
        /// Description of the file
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Whether the file contains confidential information
        /// </summary>
        public bool IsConfidential { get; set; }

        /// <summary>
        /// File tags (comma-separated)
        /// </summary>
        public string? Tags { get; set; }

        /// <summary>
        /// Associated case ID
        /// </summary>
        public Guid? CaseId { get; set; }

        /// <summary>
        /// Associated person ID
        /// </summary>
        public Guid? PersonId { get; set; }

        /// <summary>
        /// Associated assessment ID
        /// </summary>
        public Guid? AssessmentId { get; set; }

        /// <summary>
        /// Associated service referral ID
        /// </summary>
        public Guid? ServiceReferralId { get; set; }

        /// <summary>
        /// Associated case note ID
        /// </summary>
        public Guid? CaseNoteId { get; set; }
    }
}