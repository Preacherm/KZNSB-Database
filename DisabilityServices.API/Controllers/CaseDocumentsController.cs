using DisabilityServices.Application.DTOs;
using DisabilityServices.Application.Interfaces;
using DisabilityServices.Core.Models.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DisabilityServices.API.Controllers
{
    [ApiController]
    [Route("api/case-documents")]
    [Authorize]
    public class CaseDocumentsController : ControllerBase
    {
        private readonly ICaseDocumentService _documentService;
        private readonly ILogger<CaseDocumentsController> _logger;

        public CaseDocumentsController(ICaseDocumentService documentService, ILogger<CaseDocumentsController> logger)
        {
            _documentService = documentService;
            _logger = logger;
        }

        /// <summary>
        /// Search case documents with filters
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(PagedResult<CaseDocumentDto>), 200)]
        public async Task<ActionResult<PagedResult<CaseDocumentDto>>> SearchCaseDocuments([FromQuery] CaseDocumentSearchDto searchDto)
        {
            var result = await _documentService.SearchCaseDocumentsAsync(searchDto);
            return Ok(result);
        }

        /// <summary>
        /// Get case document by ID
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(CaseDocumentDto), 200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<CaseDocumentDto>> GetCaseDocument(Guid id)
        {
            var document = await _documentService.GetCaseDocumentByIdAsync(id);
            if (document == null)
                return NotFound();

            return Ok(document);
        }

        /// <summary>
        /// Create a new case document record
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(CaseDocumentDto), 201)]
        [ProducesResponseType(400)]
        public async Task<ActionResult<CaseDocumentDto>> CreateCaseDocument([FromBody] CreateCaseDocumentDto createDto)
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
            var document = await _documentService.CreateCaseDocumentAsync(createDto, userId);

            return CreatedAtAction(nameof(GetCaseDocument), new { id = document.Id }, document);
        }

        /// <summary>
        /// Update a case document
        /// </summary>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(CaseDocumentDto), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<CaseDocumentDto>> UpdateCaseDocument(Guid id, [FromBody] UpdateCaseDocumentDto updateDto)
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
            var document = await _documentService.UpdateCaseDocumentAsync(id, updateDto, userId);

            return Ok(document);
        }

        /// <summary>
        /// Delete a case document
        /// </summary>
        [HttpDelete("{id}")]
        [Authorize(Roles = "SuperAdmin,OrganizationAdmin,Supervisor,SocialWorker,CaseManager")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> DeleteCaseDocument(Guid id)
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
            var deleted = await _documentService.DeleteCaseDocumentAsync(id, userId);

            if (!deleted)
                return NotFound();

            return NoContent();
        }

        /// <summary>
        /// Get documents for a specific case
        /// </summary>
        [HttpGet("case/{caseId}")]
        [ProducesResponseType(typeof(List<CaseDocumentDto>), 200)]
        public async Task<ActionResult<List<CaseDocumentDto>>> GetDocumentsByCase(Guid caseId)
        {
            var documents = await _documentService.GetDocumentsByCaseAsync(caseId);
            return Ok(documents);
        }

        /// <summary>
        /// Upload a file for a case document
        /// </summary>
        [HttpPost("{id}/upload")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> UploadDocument(Guid id, [FromForm] IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file provided");

            using var stream = file.OpenReadStream();
            var uploaded = await _documentService.UploadDocumentFileAsync(id, stream, file.FileName, file.ContentType);

            if (!uploaded)
                return NotFound();

            return Ok();
        }

        /// <summary>
        /// Download a case document
        /// </summary>
        [HttpGet("{id}/download")]
        [ProducesResponseType(typeof(FileStreamResult), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> DownloadDocument(Guid id)
        {
            var document = await _documentService.GetCaseDocumentByIdAsync(id);
            if (document == null)
                return NotFound();

            var stream = await _documentService.DownloadDocumentAsync(id);
            if (stream == null)
                return NotFound();

            return File(stream, document.ContentType, document.DocumentName);
        }

        /// <summary>
        /// Approve a case document
        /// </summary>
        [HttpPost("{id}/approve")]
        [Authorize(Roles = "SuperAdmin,OrganizationAdmin,Supervisor,SocialWorker")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> ApproveCaseDocument(Guid id)
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
            var approved = await _documentService.ApproveCaseDocumentAsync(id, userId);

            if (!approved)
                return NotFound();

            return Ok();
        }

        /// <summary>
        /// Reject a case document
        /// </summary>
        [HttpPost("{id}/reject")]
        [Authorize(Roles = "SuperAdmin,OrganizationAdmin,Supervisor,SocialWorker")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> RejectCaseDocument(Guid id, [FromBody] string reason)
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
            var rejected = await _documentService.RejectCaseDocumentAsync(id, userId, reason);

            if (!rejected)
                return NotFound();

            return Ok();
        }

        /// <summary>
        /// Get pending document approvals
        /// </summary>
        [HttpGet("pending-approvals")]
        [Authorize(Roles = "SuperAdmin,OrganizationAdmin,Supervisor,SocialWorker")]
        [ProducesResponseType(typeof(List<CaseDocumentDto>), 200)]
        public async Task<ActionResult<List<CaseDocumentDto>>> GetPendingApprovals()
        {
            var pendingDocuments = await _documentService.GetPendingApprovalsAsync();
            return Ok(pendingDocuments);
        }

        /// <summary>
        /// Get expiring documents
        /// </summary>
        [HttpGet("expiring")]
        [ProducesResponseType(typeof(List<CaseDocumentDto>), 200)]
        public async Task<ActionResult<List<CaseDocumentDto>>> GetExpiringDocuments([FromQuery] int daysAhead = 30)
        {
            var expiringDocuments = await _documentService.GetExpiringDocumentsAsync(daysAhead);
            return Ok(expiringDocuments);
        }
    }
}
