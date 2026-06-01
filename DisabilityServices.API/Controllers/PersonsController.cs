using DisabilityServices.Application.DTOs;
using DisabilityServices.Application.DTOs.Request;
using ClosedXML.Excel;
using DisabilityServices.Application.Interfaces;
using DisabilityServices.Core.Entities;
using DisabilityServices.Core.Enums;
using DisabilityServices.Core.Models.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using System.Security.Claims;
using System.Text.RegularExpressions;

namespace DisabilityServices.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PersonsController : ControllerBase
    {
        private const string ExcelContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

        private static readonly ClientImportColumn[] ImportColumns =
        {
            new("First Name", true, "Client first name"),
            new("Last Name", true, "Client surname"),
            new("ID Number", true, "South African 13-digit ID number. Format this column as text."),
            new("Date Of Birth", false, "yyyy-mm-dd. Optional when ID number already contains DOB."),
            new("Gender", false, "Male, Female, Other, PreferNotToSay"),
            new("Title", false, "Mr., Mrs., Ms., Miss, Dr., Prof., Rev., Sir, Madam"),
            new("Race", false, "Black, White, Coloured, Indian, Asian, Other"),
            new("Phone", false, "South African phone number, e.g. 0821234567 or +27821234567"),
            new("Email", false, "Client email address"),
            new("Address", false, "Residential address"),
            new("Province", false, "EasternCape, FreeState, Gauteng, KwaZuluNatal, Limpopo, Mpumalanga, NorthWest, NorthernCape, WesternCape"),
            new("District", false, "District"),
            new("Municipality", false, "Municipality"),
            new("Ward", false, "Ward"),
            new("Highest Qualification", false, "NoFormalEducation, Grade7, Grade9, Grade11, NationalSeniorCertificate, HigherCertificate, NationalDiploma, AdvancedDiploma, BachelorsDegree, HonoursDegree, MastersDegree, Doctorate, Other"),
            new("Consent Data Sharing", false, "Yes or No"),
            new("Disability Type", false, "Blind, PartiallySighted, PartiallyBlind, Deaf, PhysicallyDisabled, Autism, BlindAndDeaf, IntellectualImpairment, Other"),
            new("Disability Severity", false, "Mild, Moderate, Severe, Profound"),
            new("Diagnosis Date", false, "yyyy-mm-dd"),
            new("Diagnosed By", false, "Diagnosing clinician or institution"),
            new("Disability Description", false, "Short notes about the disability profile"),
            new("Functional Limitations", false, "Comma-separated list"),
            new("Assistive Devices", false, "Comma-separated list"),
            new("Emergency Contact Name", false, "Emergency contact full name"),
            new("Emergency Contact Relationship", false, "Relationship to client"),
            new("Emergency Contact Phone", false, "Emergency contact phone"),
            new("Emergency Contact Email", false, "Emergency contact email")
        };

        private readonly IPersonService _personService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<PersonsController> _logger;

        public PersonsController(IPersonService personService, UserManager<ApplicationUser> userManager, ILogger<PersonsController> logger)
        {
            _personService = personService;
            _userManager = userManager;
            _logger = logger;
        }

        /// <summary>
        /// Search for persons with disabilities
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(PagedResult<PersonDto>), 200)]
        public async Task<ActionResult<PagedResult<PersonDto>>> SearchPersons(
            [FromQuery] PersonSearchRequest request,
            CancellationToken cancellationToken = default)
        {
            var currentUserId = GetCurrentUserId();
            var currentUser = await _userManager.FindByIdAsync(currentUserId.ToString());
            if (currentUser == null) return Unauthorized();

            ApplyPersonScope(request, currentUser, currentUserId);

            var result = await _personService.SearchPersonsAsync(request, currentUserId, cancellationToken);
            return Ok(result);
        }

        /// <summary>
        /// Get a specific person by ID
        /// </summary>
        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(PersonDto), 200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<PersonDto>> GetPerson(Guid id, CancellationToken cancellationToken = default)
        {
            var person = await _personService.GetPersonByIdAsync(id, cancellationToken);
            if (person == null)
                return NotFound();

            return Ok(person);
        }

        /// <summary>
        /// Check if an ID number already exists
        /// </summary>
        [HttpGet("check-id-number/{idNumber}")]
        [ProducesResponseType(typeof(object), 200)]
        public async Task<ActionResult> CheckIdNumber(string idNumber, [FromQuery] Guid? excludePersonId, CancellationToken cancellationToken = default)
        {
            var person = await _personService.GetPersonByIdNumberAsync(idNumber, cancellationToken);
            var exists = person != null && (excludePersonId == null || person.Id != excludePersonId);
            return Ok(new { exists });
        }

        /// <summary>
        /// Create a new person record
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(PersonDto), 201)]
        [ProducesResponseType(400)]
        public async Task<ActionResult<PersonDto>> CreatePerson(
            CreatePersonRequest request,
            CancellationToken cancellationToken = default)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var currentUserId = GetCurrentUserId();
            var person = await _personService.CreatePersonAsync(request, currentUserId, cancellationToken);

            _logger.LogInformation("Person created: {PersonId} by {UserId}", person.Id, currentUserId);

            return CreatedAtAction(nameof(GetPerson), new { id = person.Id }, person);
        }

        /// <summary>
        /// Download the Excel template used for bulk client imports
        /// </summary>
        [HttpGet("import-template")]
        [ProducesResponseType(typeof(FileContentResult), 200)]
        public IActionResult DownloadImportTemplate()
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Clients");

            for (var i = 0; i < ImportColumns.Length; i++)
            {
                var column = ImportColumns[i];
                var cell = worksheet.Cell(1, i + 1);
                cell.Value = column.Required ? $"{column.Header} *" : column.Header;
                cell.Style.Font.Bold = true;
                cell.Style.Fill.BackgroundColor = column.Required ? XLColor.FromHtml("#FDE68A") : XLColor.FromHtml("#DBEAFE");
                cell.Style.Alignment.WrapText = true;
            }

            worksheet.SheetView.FreezeRows(1);
            worksheet.Range(1, 1, 1, ImportColumns.Length).SetAutoFilter();
            worksheet.Columns().AdjustToContents(12, 36);
            worksheet.Column(GetColumnNumber("ID Number")).Style.NumberFormat.Format = "@";
            worksheet.Column(GetColumnNumber("Phone")).Style.NumberFormat.Format = "@";
            worksheet.Column(GetColumnNumber("Emergency Contact Phone")).Style.NumberFormat.Format = "@";
            worksheet.Column(GetColumnNumber("Date Of Birth")).Style.DateFormat.Format = "yyyy-mm-dd";
            worksheet.Column(GetColumnNumber("Diagnosis Date")).Style.DateFormat.Format = "yyyy-mm-dd";

            var instructions = workbook.Worksheets.Add("Instructions");
            instructions.Cell(1, 1).Value = "Client Import Template";
            instructions.Cell(1, 1).Style.Font.Bold = true;
            instructions.Cell(1, 1).Style.Font.FontSize = 16;
            instructions.Cell(3, 1).Value = "Fill rows on the Clients sheet. Do not rename the headers. Columns marked with * are required.";
            instructions.Cell(5, 1).Value = "Column";
            instructions.Cell(5, 2).Value = "Required";
            instructions.Cell(5, 3).Value = "Notes";
            instructions.Range(5, 1, 5, 3).Style.Font.Bold = true;
            instructions.Range(5, 1, 5, 3).Style.Fill.BackgroundColor = XLColor.FromHtml("#E5E7EB");

            for (var i = 0; i < ImportColumns.Length; i++)
            {
                var row = i + 6;
                instructions.Cell(row, 1).Value = ImportColumns[i].Header;
                instructions.Cell(row, 2).Value = ImportColumns[i].Required ? "Yes" : "No";
                instructions.Cell(row, 3).Value = ImportColumns[i].Notes;
            }

            instructions.Columns().AdjustToContents(10, 80);

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);

            return File(stream.ToArray(), ExcelContentType, "client-import-template.xlsx");
        }

        /// <summary>
        /// Import client records from a completed Excel template
        /// </summary>
        [HttpPost("import")]
        [RequestSizeLimit(10 * 1024 * 1024)]
        [ProducesResponseType(typeof(ClientImportResultDto), 200)]
        [ProducesResponseType(400)]
        public async Task<ActionResult<ClientImportResultDto>> ImportClients(
            IFormFile file,
            CancellationToken cancellationToken = default)
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { message = "Please upload a completed Excel template." });

            if (!Path.GetExtension(file.FileName).Equals(".xlsx", StringComparison.OrdinalIgnoreCase))
                return BadRequest(new { message = "Only .xlsx Excel files are supported." });

            var currentUserId = GetCurrentUserId();
            var result = new ClientImportResultDto();

            try
            {
                await using var stream = file.OpenReadStream();
                using var workbook = new XLWorkbook(stream);
                var worksheet = workbook.Worksheets.FirstOrDefault(w => w.Name.Equals("Clients", StringComparison.OrdinalIgnoreCase))
                    ?? workbook.Worksheets.FirstOrDefault();

                if (worksheet == null)
                    return BadRequest(new { message = "The workbook does not contain any worksheets." });

                var headerMap = BuildHeaderMap(worksheet);
                var missingHeaders = ImportColumns
                    .Where(c => c.Required && !headerMap.ContainsKey(NormalizeHeader(c.Header)))
                    .Select(c => c.Header)
                    .ToList();

                if (missingHeaders.Count > 0)
                {
                    return BadRequest(new
                    {
                        message = $"The template is missing required columns: {string.Join(", ", missingHeaders)}"
                    });
                }

                var lastRow = worksheet.LastRowUsed()?.RowNumber() ?? 1;
                for (var rowNumber = 2; rowNumber <= lastRow; rowNumber++)
                {
                    var row = worksheet.Row(rowNumber);
                    if (IsBlankImportRow(row, headerMap))
                        continue;

                    result.TotalRows++;

                    try
                    {
                        var request = BuildCreatePersonRequest(row, headerMap);
                        var rowIdNumber = request.IdNumber ?? string.Empty;

                        var existing = !string.IsNullOrWhiteSpace(rowIdNumber)
                            ? await _personService.GetPersonByIdNumberAsync(rowIdNumber, cancellationToken)
                            : null;

                        if (existing != null)
                            throw new InvalidOperationException("A client with this ID number already exists.");

                        await _personService.CreatePersonAsync(request, currentUserId, cancellationToken);
                        result.ImportedCount++;
                    }
                    catch (Exception ex)
                    {
                        result.Errors.Add(new ClientImportRowErrorDto
                        {
                            RowNumber = rowNumber,
                            IdNumber = GetCellValue(row, headerMap, "ID Number"),
                            Name = $"{GetCellValue(row, headerMap, "First Name")} {GetCellValue(row, headerMap, "Last Name")}".Trim(),
                            Error = ex.Message
                        });
                    }
                }

                result.FailedCount = result.Errors.Count;
                _logger.LogInformation(
                    "Client import completed by {UserId}. Imported: {ImportedCount}, Failed: {FailedCount}",
                    currentUserId,
                    result.ImportedCount,
                    result.FailedCount);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to import clients from Excel");
                return BadRequest(new { message = "The Excel file could not be read. Please download a fresh template and try again." });
            }
        }

        /// <summary>
        /// Update an existing person record
        /// </summary>
        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(PersonDto), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<PersonDto>> UpdatePerson(
            Guid id,
            UpdatePersonRequest request,
            CancellationToken cancellationToken = default)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var currentUserId = GetCurrentUserId();
            var person = await _personService.UpdatePersonAsync(id, request, currentUserId, cancellationToken);

            if (person == null)
                return NotFound();

            return Ok(person);
        }

        /// <summary>
        /// Delete a person record
        /// </summary>
        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "SuperAdmin,OrganizationAdmin")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> DeletePerson(Guid id, CancellationToken cancellationToken = default)
        {
            await _personService.DeletePersonAsync(id, cancellationToken);
            return NoContent();
        }

        /// <summary>
        /// Grant data sharing consent for a person
        /// </summary>
        [HttpPost("{id:guid}/consent")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GrantDataConsent(
            Guid id,
            GrantConsentRequest request,
            CancellationToken cancellationToken = default)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var currentUserId = GetCurrentUserId();
            await _personService.GrantDataConsentAsync(id, request, currentUserId, cancellationToken);

            return Ok(new { Message = "Consent granted successfully" });
        }

        /// <summary>
        /// Revoke data sharing consent for a person
        /// </summary>
        [HttpPost("{id:guid}/revoke-consent")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> RevokeDataConsent(
            Guid id,
            RevokeConsentRequest request,
            CancellationToken cancellationToken = default)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var currentUserId = GetCurrentUserId();
            await _personService.RevokeDataConsentAsync(id, request, currentUserId, cancellationToken);

            return Ok(new { Message = "Consent revoked successfully" });
        }

        /// <summary>
        /// Quick lookup of persons for autocomplete
        /// </summary>
        [HttpGet("lookup")]
        [ProducesResponseType(typeof(IEnumerable<PersonLookupDto>), 200)]
        public async Task<ActionResult<IEnumerable<PersonLookupDto>>> LookupPersons(
            [FromQuery] string term,
            CancellationToken cancellationToken = default)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(term) || term.Length < 2)
                    return BadRequest("Search term must be at least 2 characters");

                var currentUserId = GetCurrentUserId();
                var currentUser = await _userManager.FindByIdAsync(currentUserId.ToString());
                if (currentUser == null) return Unauthorized();

                var request = new PersonSearchRequest
                {
                    SearchTerm = term,
                    Page = 1,
                    PageSize = 10
                };
                ApplyPersonScope(request, currentUser, currentUserId);

                var results = await _personService.LookupPersonsAsync(request, cancellationToken);
                return Ok(results);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        /// <summary>
        /// Assign or reassign a person to a worker
        /// </summary>
        [HttpPatch("{id:guid}/assign-worker")]
        [Authorize(Roles = "SuperAdmin,OrganizationAdmin")]
        [ProducesResponseType(typeof(PersonDto), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<PersonDto>> AssignWorker(
            Guid id,
            [FromBody] AssignWorkerRequest request,
            CancellationToken cancellationToken = default)
        {
            var currentUserId = GetCurrentUserId();
            var result = await _personService.ReassignPersonWorkerAsync(
                id, request.WorkerId, currentUserId, cancellationToken);

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        private Guid GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
            {
                throw new UnauthorizedAccessException("Invalid user ID in token");
            }
            return userId;
        }

        private static void ApplyPersonScope(PersonSearchRequest request, ApplicationUser currentUser, Guid currentUserId)
        {
            request.ScopeOrganizationId = null;
            request.ScopeWorkerId = null;

            if (currentUser.Role == UserRole.SuperAdmin || currentUser.Role == UserRole.OrganizationAdmin)
            {
                // System/admin users can search across all clients.
                return;
            }

            if (currentUser.OrganizationId.HasValue)
            {
                // Staff users can see their own assigned clients and other clients linked
                // to their organization through staff assignment, cases, or data permissions.
                request.ScopeOrganizationId = currentUser.OrganizationId.Value;
                return;
            }

            // Fallback for legacy staff records without an organization.
            request.ScopeWorkerId = currentUserId;
        }

        private static int GetColumnNumber(string header)
        {
            for (var i = 0; i < ImportColumns.Length; i++)
            {
                if (ImportColumns[i].Header.Equals(header, StringComparison.OrdinalIgnoreCase))
                    return i + 1;
            }

            throw new InvalidOperationException($"Unknown import column: {header}");
        }

        private static Dictionary<string, int> BuildHeaderMap(IXLWorksheet worksheet)
        {
            var map = new Dictionary<string, int>();
            var lastColumn = worksheet.Row(1).LastCellUsed()?.Address.ColumnNumber ?? 0;

            for (var column = 1; column <= lastColumn; column++)
            {
                var rawHeader = worksheet.Cell(1, column).GetFormattedString();
                var normalized = NormalizeHeader(rawHeader);

                if (!string.IsNullOrWhiteSpace(normalized) && !map.ContainsKey(normalized))
                    map.Add(normalized, column);
            }

            return map;
        }

        private static bool IsBlankImportRow(IXLRow row, Dictionary<string, int> headerMap)
        {
            return ImportColumns.All(column => string.IsNullOrWhiteSpace(GetCellValue(row, headerMap, column.Header)));
        }

        private static CreatePersonRequest BuildCreatePersonRequest(IXLRow row, Dictionary<string, int> headerMap)
        {
            var firstName = RequireCell(row, headerMap, "First Name");
            var lastName = RequireCell(row, headerMap, "Last Name");
            var idNumber = RequireCell(row, headerMap, "ID Number").Replace(" ", string.Empty);

            if (!Regex.IsMatch(idNumber, @"^\d{13}$"))
                throw new InvalidOperationException("ID Number must be a 13-digit South African ID number.");

            var phone = GetCellValue(row, headerMap, "Phone");
            if (!string.IsNullOrWhiteSpace(phone) && !Regex.IsMatch(phone.Replace(" ", string.Empty), @"^(\+27|0)[0-9]{9}$"))
                throw new InvalidOperationException("Phone must be a valid South African phone number.");

            var email = GetCellValue(row, headerMap, "Email");
            if (!string.IsNullOrWhiteSpace(email) && !Regex.IsMatch(email, @"^[^\s@]+@[^\s@]+\.[^\s@]+$"))
                throw new InvalidOperationException("Email must be a valid email address.");

            var emergencyContact = BuildEmergencyContact(row, headerMap);
            var disabilityProfile = BuildDisabilityProfile(row, headerMap);

            return new CreatePersonRequest
            {
                FirstName = firstName,
                LastName = lastName,
                IdNumber = idNumber,
                DateOfBirth = GetOptionalDate(row, headerMap, "Date Of Birth") ?? ExtractDateOfBirth(idNumber),
                Gender = NormalizeOption<Gender>(GetCellValue(row, headerMap, "Gender")) ?? ExtractGender(idNumber),
                Title = EmptyToNull(GetCellValue(row, headerMap, "Title")),
                Race = NormalizeOption<Race>(GetCellValue(row, headerMap, "Race")),
                Phone = EmptyToNull(phone),
                Email = EmptyToNull(email)?.ToLowerInvariant(),
                Address = EmptyToNull(GetCellValue(row, headerMap, "Address")),
                Province = NormalizeOption<Province>(
                    GetCellValue(row, headerMap, "Province"),
                    new Dictionary<string, string>
                    {
                        ["Eastern Cape"] = nameof(Province.EasternCape),
                        ["Free State"] = nameof(Province.FreeState),
                        ["KwaZulu-Natal"] = nameof(Province.KwaZuluNatal),
                        ["KwaZulu Natal"] = nameof(Province.KwaZuluNatal),
                        ["KZN"] = nameof(Province.KwaZuluNatal),
                        ["North West"] = nameof(Province.NorthWest),
                        ["Northern Cape"] = nameof(Province.NorthernCape),
                        ["Western Cape"] = nameof(Province.WesternCape)
                    }),
                District = EmptyToNull(GetCellValue(row, headerMap, "District")),
                Municipality = EmptyToNull(GetCellValue(row, headerMap, "Municipality")),
                Ward = EmptyToNull(GetCellValue(row, headerMap, "Ward")),
                HighestQualification = NormalizeOption<Qualification>(
                    GetCellValue(row, headerMap, "Highest Qualification"),
                    new Dictionary<string, string>
                    {
                        ["No Formal Education"] = nameof(Qualification.NoFormalEducation),
                        ["Grade 12"] = nameof(Qualification.NationalSeniorCertificate),
                        ["Matric"] = nameof(Qualification.NationalSeniorCertificate),
                        ["Bachelor's Degree"] = nameof(Qualification.BachelorsDegree),
                        ["Bachelors Degree"] = nameof(Qualification.BachelorsDegree),
                        ["Master's Degree"] = nameof(Qualification.MastersDegree),
                        ["Masters Degree"] = nameof(Qualification.MastersDegree)
                    }),
                ConsentDataSharing = ParseBoolean(GetCellValue(row, headerMap, "Consent Data Sharing")),
                EmergencyContact = emergencyContact.Count > 0 ? emergencyContact : null,
                DisabilityProfiles = disabilityProfile == null ? null : new List<CreateDisabilityProfileRequest> { disabilityProfile }
            };
        }

        private static CreateDisabilityProfileRequest? BuildDisabilityProfile(IXLRow row, Dictionary<string, int> headerMap)
        {
            var disabilityType = NormalizeOption<DisabilityType>(
                GetCellValue(row, headerMap, "Disability Type"),
                new Dictionary<string, string>
                {
                    ["Partially Sighted"] = nameof(DisabilityType.PartiallySighted),
                    ["Partially Blind"] = nameof(DisabilityType.PartiallyBlind),
                    ["Physically Disabled"] = nameof(DisabilityType.PhysicallyDisabled),
                    ["Blind and Deaf"] = nameof(DisabilityType.BlindAndDeaf),
                    ["Blind And Deaf"] = nameof(DisabilityType.BlindAndDeaf),
                    ["Intellectual Impairment"] = nameof(DisabilityType.IntellectualImpairment)
                });

            if (string.IsNullOrWhiteSpace(disabilityType))
                return null;

            return new CreateDisabilityProfileRequest
            {
                DisabilityType = disabilityType,
                Severity = NormalizeOption<Severity>(GetCellValue(row, headerMap, "Disability Severity")) ?? nameof(Severity.Moderate),
                DiagnosisDate = GetOptionalDate(row, headerMap, "Diagnosis Date"),
                DiagnosedBy = EmptyToNull(GetCellValue(row, headerMap, "Diagnosed By")),
                Description = EmptyToNull(GetCellValue(row, headerMap, "Disability Description")),
                FunctionalLimitations = SplitList(GetCellValue(row, headerMap, "Functional Limitations")),
                AssistiveDevices = SplitList(GetCellValue(row, headerMap, "Assistive Devices")),
                IsPrimary = true
            };
        }

        private static Dictionary<string, string> BuildEmergencyContact(IXLRow row, Dictionary<string, int> headerMap)
        {
            var values = new Dictionary<string, string>();
            AddIfPresent(values, "name", GetCellValue(row, headerMap, "Emergency Contact Name"));
            AddIfPresent(values, "relationship", GetCellValue(row, headerMap, "Emergency Contact Relationship"));
            AddIfPresent(values, "phone", GetCellValue(row, headerMap, "Emergency Contact Phone"));
            AddIfPresent(values, "email", GetCellValue(row, headerMap, "Emergency Contact Email"));
            return values;
        }

        private static void AddIfPresent(Dictionary<string, string> values, string key, string? value)
        {
            if (!string.IsNullOrWhiteSpace(value))
                values[key] = value.Trim();
        }

        private static string RequireCell(IXLRow row, Dictionary<string, int> headerMap, string header)
        {
            var value = GetCellValue(row, headerMap, header);
            if (string.IsNullOrWhiteSpace(value))
                throw new InvalidOperationException($"{header} is required.");

            return value.Trim();
        }

        private static string GetCellValue(IXLRow row, Dictionary<string, int> headerMap, string header)
        {
            return headerMap.TryGetValue(NormalizeHeader(header), out var column)
                ? row.Cell(column).GetFormattedString().Trim()
                : string.Empty;
        }

        private static DateTime? GetOptionalDate(IXLRow row, Dictionary<string, int> headerMap, string header)
        {
            if (!headerMap.TryGetValue(NormalizeHeader(header), out var column))
                return null;

            var cell = row.Cell(column);
            if (cell.IsEmpty())
                return null;

            if (cell.TryGetValue<DateTime>(out var date))
                return date;

            var text = cell.GetFormattedString().Trim();
            if (string.IsNullOrWhiteSpace(text))
                return null;

            var formats = new[] { "yyyy-MM-dd", "yyyy/MM/dd", "dd/MM/yyyy", "d/M/yyyy", "dd-MM-yyyy", "d-M-yyyy" };
            if (DateTime.TryParseExact(text, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out date)
                || DateTime.TryParse(text, CultureInfo.CurrentCulture, DateTimeStyles.None, out date))
                return date;

            throw new InvalidOperationException($"{header} must be a valid date.");
        }

        private static string? NormalizeOption<TEnum>(string? value, Dictionary<string, string>? aliases = null)
            where TEnum : struct, Enum
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;

            var trimmed = value.Trim();
            if (aliases != null)
            {
                foreach (var alias in aliases)
                {
                    if (NormalizeLookup(alias.Key) == NormalizeLookup(trimmed))
                        return alias.Value;
                }
            }

            foreach (var option in Enum.GetNames<TEnum>())
            {
                if (NormalizeLookup(option) == NormalizeLookup(trimmed))
                    return option;
            }

            throw new InvalidOperationException($"{trimmed} is not a valid {typeof(TEnum).Name} value.");
        }

        private static bool ParseBoolean(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return false;

            return value.Trim().ToLowerInvariant() switch
            {
                "yes" or "y" or "true" or "1" => true,
                "no" or "n" or "false" or "0" => false,
                _ => throw new InvalidOperationException("Consent Data Sharing must be Yes or No.")
            };
        }

        private static DateTime? ExtractDateOfBirth(string idNumber)
        {
            if (!Regex.IsMatch(idNumber, @"^\d{13}$"))
                return null;

            var year = int.Parse(idNumber.Substring(0, 2), CultureInfo.InvariantCulture);
            var month = int.Parse(idNumber.Substring(2, 2), CultureInfo.InvariantCulture);
            var day = int.Parse(idNumber.Substring(4, 2), CultureInfo.InvariantCulture);
            var currentTwoDigitYear = DateTime.Today.Year % 100;
            var century = year > currentTwoDigitYear ? 1900 : 2000;

            return DateTime.TryParseExact(
                $"{century + year:D4}-{month:D2}-{day:D2}",
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var date)
                ? date
                : null;
        }

        private static string? ExtractGender(string idNumber)
        {
            if (!Regex.IsMatch(idNumber, @"^\d{13}$"))
                return null;

            return int.Parse(idNumber.Substring(6, 1), CultureInfo.InvariantCulture) >= 5
                ? nameof(Gender.Male)
                : nameof(Gender.Female);
        }

        private static List<string>? SplitList(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;

            var parts = value
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Where(part => !string.IsNullOrWhiteSpace(part))
                .ToList();

            return parts.Count == 0 ? null : parts;
        }

        private static string? EmptyToNull(string? value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }

        private static string NormalizeHeader(string value)
        {
            return Regex.Replace(value.Replace("*", string.Empty), "[^a-zA-Z0-9]", string.Empty).ToLowerInvariant();
        }

        private static string NormalizeLookup(string value)
        {
            return Regex.Replace(value, "[^a-zA-Z0-9]", string.Empty).ToLowerInvariant();
        }
    }

    public class ClientImportResultDto
    {
        public int TotalRows { get; set; }
        public int ImportedCount { get; set; }
        public int FailedCount { get; set; }
        public List<ClientImportRowErrorDto> Errors { get; set; } = new();
    }

    public class ClientImportRowErrorDto
    {
        public int RowNumber { get; set; }
        public string? IdNumber { get; set; }
        public string? Name { get; set; }
        public string Error { get; set; } = string.Empty;
    }

    internal sealed record ClientImportColumn(string Header, bool Required, string Notes);
}
