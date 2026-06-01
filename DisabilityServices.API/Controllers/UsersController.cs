using DisabilityServices.Core.Entities;
using DisabilityServices.Core.Enums;
using DisabilityServices.Core.Models.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Text;
using System.Text.Json.Serialization;
using System.ComponentModel.DataAnnotations;

namespace DisabilityServices.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<UsersController> _logger;

        public UsersController(
            UserManager<ApplicationUser> userManager,
            ILogger<UsersController> logger)
        {
            _userManager = userManager;
            _logger = logger;
        }

        /// <summary>
        /// Search for users with filters and pagination
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(PagedResult<UserDto>), 200)]
        [ProducesResponseType(401)]
        [ProducesResponseType(403)]
        public async Task<ActionResult<PagedResult<UserDto>>> SearchUsers(
            [FromQuery] UserSearchRequest request)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                var currentUser = await _userManager.FindByIdAsync(currentUserId.ToString());

                if (currentUser == null)
                    return Unauthorized();

                var query = _userManager.Users.AsQueryable();

                // Apply permission-based filtering
                if (currentUser.Role != UserRole.SuperAdmin)
                {
                    if (currentUser.Role == UserRole.OrganizationAdmin && currentUser.OrganizationId.HasValue)
                    {
                        query = query.Where(u => u.OrganizationId == currentUser.OrganizationId);
                    }
                    else if (currentUser.OrganizationId.HasValue)
                    {
                        query = query.Where(u => u.OrganizationId == currentUser.OrganizationId);
                    }
                }

                // Apply search filters
                if (!string.IsNullOrWhiteSpace(request.SearchTerm))
                {
                    var searchTerm = request.SearchTerm.ToLower();
                    query = query.Where(u =>
                        u.FirstName.ToLower().Contains(searchTerm) ||
                        u.LastName.ToLower().Contains(searchTerm) ||
                        u.Email.ToLower().Contains(searchTerm));
                }

                if (request.OrganizationId.HasValue)
                {
                    query = query.Where(u => u.OrganizationId == request.OrganizationId);
                }

                if (request.Role.HasValue)
                {
                    query = query.Where(u => u.Role == request.Role);
                }

                if (request.IsActive.HasValue)
                {
                    query = query.Where(u => u.IsActive == request.IsActive);
                }

                // Get total count
                var totalCount = await query.CountAsync();

                // Apply pagination
                var users = await query
                    .OrderBy(u => u.FirstName)
                    .ThenBy(u => u.LastName)
                    .Skip((request.Page - 1) * request.PageSize)
                    .Take(request.PageSize)
                    .Select(u => new UserDto
                    {
                        Id = u.Id,
                        FirstName = u.FirstName,
                        LastName = u.LastName,
                        IdNumber = u.IdNumber,
                        DateOfBirth = u.DateOfBirth,
                        Gender = u.Gender,
                        Email = u.Email,
                        Role = u.Role,
                        OrganizationId = u.OrganizationId,
                        IsActive = u.IsActive,
                        EmailConfirmed = u.EmailConfirmed,
                        LastLogin = u.LastLogin,
                        CreatedAt = u.CreatedAt
                    })
                    .ToListAsync();

                return Ok(new PagedResult<UserDto>
                {
                    Items = users,
                    TotalCount = totalCount,
                    Page = request.Page,
                    PageSize = request.PageSize
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching users");
                return StatusCode(500, new { message = "An error occurred while searching users" });
            }
        }

        /// <summary>
        /// Get a specific user by ID
        /// </summary>
        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(UserDto), 200)]
        [ProducesResponseType(401)]
        [ProducesResponseType(403)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<UserDto>> GetUser(Guid id)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                var currentUser = await _userManager.FindByIdAsync(currentUserId.ToString());
                var targetUser = await _userManager.FindByIdAsync(id.ToString());

                if (currentUser == null || targetUser == null)
                    return NotFound();

                // Check permissions
                if (!CanViewUser(currentUser, targetUser))
                    return Forbid();

                var userDto = new UserDto
                {
                    Id = targetUser.Id,
                    FirstName = targetUser.FirstName,
                    LastName = targetUser.LastName,
                    IdNumber = targetUser.IdNumber,
                    DateOfBirth = targetUser.DateOfBirth,
                    Gender = targetUser.Gender,
                    Email = targetUser.Email,
                    Role = targetUser.Role,
                    OrganizationId = targetUser.OrganizationId,
                    IsActive = targetUser.IsActive,
                    EmailConfirmed = targetUser.EmailConfirmed,
                    LastLogin = targetUser.LastLogin,
                    CreatedAt = targetUser.CreatedAt
                };

                return Ok(userDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user {UserId}", id);
                return StatusCode(500, new { message = "An error occurred while retrieving the user" });
            }
        }

        /// <summary>
        /// Create a new user
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "SuperAdmin,OrganizationAdmin")]
        [ProducesResponseType(typeof(CreateUserResponse), 201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        [ProducesResponseType(403)]
        [ProducesResponseType(409)]
        public async Task<ActionResult<CreateUserResponse>> CreateUser([FromBody] CreateUserRequest request)
        {
            try
            {
                // Add explicit model validation
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Invalid model state for create user request: {ModelState}",
                        string.Join(", ", ModelState.SelectMany(x => x.Value.Errors).Select(x => x.ErrorMessage)));
                    return BadRequest(ModelState);
                }

                _logger.LogInformation("Creating user with email: {Email}, Role: {Role}", request.Email, request.Role);

                var currentUserId = GetCurrentUserId();
                var currentUser = await _userManager.FindByIdAsync(currentUserId.ToString());

                if (currentUser == null)
                    return Unauthorized();

                // Validate the role enum
                if (!Enum.IsDefined(typeof(UserRole), request.Role))
                {
                    return BadRequest(new { message = $"Invalid role: {request.Role}" });
                }

                // Check permissions
                if (!CanCreateUser(currentUser, request.Role, request.OrganizationId))
                    return Forbid();

                // Check if user already exists
                var existingUser = await _userManager.FindByEmailAsync(request.Email);
                if (existingUser != null)
                {
                    return Conflict(new { message = "A user with this email already exists" });
                }

                // Generate temporary password
                var temporaryPassword = GenerateTemporaryPassword();

                // Create new user
                var newUser = new ApplicationUser
                {
                    UserName = request.Email,
                    Email = request.Email,
                    FirstName = request.FirstName,
                    LastName = request.LastName,
                    IdNumber = request.IdNumber,
                    DateOfBirth = request.DateOfBirth,
                    Gender = request.Gender,
                    Role = request.Role,
                    OrganizationId = request.OrganizationId,
                    IsActive = true,
                    EmailConfirmed = false
                };

                var result = await _userManager.CreateAsync(newUser, temporaryPassword);
                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    _logger.LogError("Failed to create user: {Errors}", errors);
                    return BadRequest(new { message = $"Failed to create user: {errors}" });
                }

                _logger.LogInformation("User created successfully with ID: {UserId}", newUser.Id);

                var userDto = new UserDto
                {
                    Id = newUser.Id,
                    FirstName = newUser.FirstName,
                    LastName = newUser.LastName,
                    IdNumber = newUser.IdNumber,
                    DateOfBirth = newUser.DateOfBirth,
                    Gender = newUser.Gender,
                    Email = newUser.Email,
                    Role = newUser.Role,
                    OrganizationId = newUser.OrganizationId,
                    IsActive = newUser.IsActive,
                    EmailConfirmed = newUser.EmailConfirmed,
                    CreatedAt = newUser.CreatedAt
                };

                var response = new CreateUserResponse
                {
                    User = userDto,
                    TemporaryPassword = temporaryPassword,
                    Message = "User created successfully"
                };

                // TODO: Send email with temporary password
                // await _emailService.SendWelcomeEmailAsync(newUser, temporaryPassword);

                return CreatedAtAction(nameof(GetUser), new { id = newUser.Id }, response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating user");
                return StatusCode(500, new { message = "An error occurred while creating the user" });
            }
        }

        /// <summary>
        /// Update an existing user
        /// </summary>
        [HttpPut("{id:guid}")]
        [Authorize(Roles = "SuperAdmin,OrganizationAdmin")]
        [ProducesResponseType(typeof(UserDto), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        [ProducesResponseType(403)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<UserDto>> UpdateUser(Guid id, [FromBody] UpdateUserRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                _logger.LogInformation("Updating user with ID: {UserId}", id);

                var currentUserId = GetCurrentUserId();
                var currentUser = await _userManager.FindByIdAsync(currentUserId.ToString());
                var targetUser = await _userManager.FindByIdAsync(id.ToString());

                if (currentUser == null || targetUser == null)
                    return NotFound();

                // Check permissions
                if (!CanEditUser(currentUser, targetUser))
                    return Forbid();

                // Update user properties
                targetUser.FirstName = request.FirstName;
                targetUser.LastName = request.LastName;
                targetUser.Role = request.Role;
                targetUser.OrganizationId = request.OrganizationId;
                targetUser.IsActive = request.IsActive;

                var result = await _userManager.UpdateAsync(targetUser);
                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    return BadRequest(new { message = $"Failed to update user: {errors}" });
                }

                _logger.LogInformation("User updated successfully: {UserId}", id);

                var userDto = new UserDto
                {
                    Id = targetUser.Id,
                    FirstName = targetUser.FirstName,
                    LastName = targetUser.LastName,
                    IdNumber = targetUser.IdNumber,
                    DateOfBirth = targetUser.DateOfBirth,
                    Gender = targetUser.Gender,
                    Email = targetUser.Email,
                    Role = targetUser.Role,
                    OrganizationId = targetUser.OrganizationId,
                    IsActive = targetUser.IsActive,
                    EmailConfirmed = targetUser.EmailConfirmed,
                    LastLogin = targetUser.LastLogin,
                    CreatedAt = targetUser.CreatedAt
                };

                return Ok(userDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating user {UserId}", id);
                return StatusCode(500, new { message = "An error occurred while updating the user" });
            }
        }

        /// <summary>
        /// Deactivate a user
        /// </summary>
        [HttpPatch("{id:guid}/deactivate")]
        [Authorize(Roles = "SuperAdmin,OrganizationAdmin")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        [ProducesResponseType(403)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> DeactivateUser(Guid id)
        {
            try
            {
                _logger.LogInformation("Deactivating user with ID: {UserId}", id);

                var currentUserId = GetCurrentUserId();
                var currentUser = await _userManager.FindByIdAsync(currentUserId.ToString());
                var targetUser = await _userManager.FindByIdAsync(id.ToString());

                if (currentUser == null || targetUser == null)
                    return NotFound();

                // Check permissions
                if (!CanDeactivateUser(currentUser, targetUser))
                    return Forbid();

                // Can't deactivate yourself
                if (currentUserId == id)
                    return BadRequest(new { message = "You cannot deactivate yourself" });

                targetUser.IsActive = false;

                var result = await _userManager.UpdateAsync(targetUser);
                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    return BadRequest(new { message = $"Failed to deactivate user: {errors}" });
                }

                _logger.LogInformation("User deactivated successfully: {UserId}", id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deactivating user {UserId}", id);
                return StatusCode(500, new { message = "An error occurred while deactivating the user" });
            }
        }

        /// <summary>
        /// Activate a user
        /// </summary>
        [HttpPatch("{id:guid}/activate")]
        [Authorize(Roles = "SuperAdmin,OrganizationAdmin")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        [ProducesResponseType(403)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> ActivateUser(Guid id)
        {
            try
            {
                _logger.LogInformation("Activating user with ID: {UserId}", id);

                var currentUserId = GetCurrentUserId();
                var currentUser = await _userManager.FindByIdAsync(currentUserId.ToString());
                var targetUser = await _userManager.FindByIdAsync(id.ToString());

                if (currentUser == null || targetUser == null)
                    return NotFound();

                // Check permissions
                if (!CanEditUser(currentUser, targetUser))
                    return Forbid();

                targetUser.IsActive = true;

                var result = await _userManager.UpdateAsync(targetUser);
                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    return BadRequest(new { message = $"Failed to activate user: {errors}" });
                }

                _logger.LogInformation("User activated successfully: {UserId}", id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error activating user {UserId}", id);
                return StatusCode(500, new { message = "An error occurred while activating the user" });
            }
        }

        /// <summary>
        /// Reset user password
        /// </summary>
        [HttpPost("{id:guid}/reset-password")]
        [Authorize(Roles = "SuperAdmin,OrganizationAdmin")]
        [ProducesResponseType(typeof(PasswordResetResponse), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        [ProducesResponseType(403)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<PasswordResetResponse>> ResetPassword(Guid id, [FromBody] PasswordResetRequest? request = null)
        {
            try
            {
                _logger.LogInformation("Resetting password for user with ID: {UserId}", id);

                var currentUserId = GetCurrentUserId();
                var currentUser = await _userManager.FindByIdAsync(currentUserId.ToString());
                var targetUser = await _userManager.FindByIdAsync(id.ToString());

                if (currentUser == null || targetUser == null)
                    return NotFound();

                // Check permissions
                if (!CanEditUser(currentUser, targetUser))
                    return Forbid();

                var requestedPassword = request?.Password?.Trim();
                var temporaryPassword = string.IsNullOrWhiteSpace(requestedPassword)
                    ? GenerateTemporaryPassword()
                    : requestedPassword;

                // Remove current password and set new one
                if (await _userManager.HasPasswordAsync(targetUser))
                {
                    var removeResult = await _userManager.RemovePasswordAsync(targetUser);
                    if (!removeResult.Succeeded)
                    {
                        return BadRequest(new { message = "Failed to reset password" });
                    }
                }

                var addResult = await _userManager.AddPasswordAsync(targetUser, temporaryPassword);
                if (!addResult.Succeeded)
                {
                    var errors = string.Join(", ", addResult.Errors.Select(e => e.Description));
                    return BadRequest(new { message = $"Failed to set new password: {errors}" });
                }

                await _userManager.UpdateAsync(targetUser);

                _logger.LogInformation("Password reset successfully for user: {UserId}", id);

                var response = new PasswordResetResponse
                {
                    TemporaryPassword = temporaryPassword,
                    Message = "Password reset successfully",
                    ExpiresAt = DateTime.UtcNow.AddDays(7) // Password expires in 7 days
                };

                // TODO: Send email with new password
                // await _emailService.SendPasswordResetEmailAsync(targetUser, temporaryPassword);

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error resetting password for user {UserId}", id);
                return StatusCode(500, new { message = "An error occurred while resetting the password" });
            }
        }

        /// <summary>
        /// Get current user profile
        /// </summary>
        [HttpGet("profile")]
        [ProducesResponseType(typeof(UserDto), 200)]
        [ProducesResponseType(401)]
        public async Task<ActionResult<UserDto>> GetCurrentUserProfile()
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                var currentUser = await _userManager.FindByIdAsync(currentUserId.ToString());

                if (currentUser == null)
                    return NotFound();

                var userDto = new UserDto
                {
                    Id = currentUser.Id,
                    FirstName = currentUser.FirstName,
                    LastName = currentUser.LastName,
                    IdNumber = currentUser.IdNumber,
                    DateOfBirth = currentUser.DateOfBirth,
                    Gender = currentUser.Gender,
                    Email = currentUser.Email,
                    Role = currentUser.Role,
                    OrganizationId = currentUser.OrganizationId,
                    IsActive = currentUser.IsActive,
                    EmailConfirmed = currentUser.EmailConfirmed,
                    LastLogin = currentUser.LastLogin,
                    CreatedAt = currentUser.CreatedAt
                };

                return Ok(userDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting current user profile");
                return StatusCode(500, new { message = "An error occurred while retrieving the user profile" });
            }
        }

        // Helper Methods
        private Guid GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
            {
                throw new UnauthorizedAccessException("Invalid user ID in token");
            }
            return userId;
        }

        private bool CanViewUser(ApplicationUser currentUser, ApplicationUser targetUser)
        {
            // SuperAdmin can view anyone
            if (currentUser.Role == UserRole.SuperAdmin)
                return true;

            // OrganizationAdmin can view users in their organization
            if (currentUser.Role == UserRole.OrganizationAdmin)
                return currentUser.OrganizationId == targetUser.OrganizationId;

            // Users can view themselves and colleagues in same organization
            return currentUser.Id == targetUser.Id ||
                   currentUser.OrganizationId == targetUser.OrganizationId;
        }

        private bool CanEditUser(ApplicationUser currentUser, ApplicationUser targetUser)
        {
            // SuperAdmin can edit anyone
            if (currentUser.Role == UserRole.SuperAdmin)
                return true;

            // OrganizationAdmin can edit users in their organization
            if (currentUser.Role == UserRole.OrganizationAdmin)
                return currentUser.OrganizationId == targetUser.OrganizationId;

            // Users can edit themselves
            return currentUser.Id == targetUser.Id;
        }

        private bool CanCreateUser(ApplicationUser currentUser, UserRole targetRole, Guid? targetOrganizationId)
        {
            // SuperAdmin can create anyone
            if (currentUser.Role == UserRole.SuperAdmin)
                return true;

            // OrganizationAdmin can create certain roles in their organization
            if (currentUser.Role == UserRole.OrganizationAdmin)
            {
                // Cannot create SuperAdmin or OrganizationAdmin
                if (targetRole == UserRole.SuperAdmin || targetRole == UserRole.OrganizationAdmin)
                    return false;

                // Must be in the same organization
                return currentUser.OrganizationId == targetOrganizationId;
            }

            return false;
        }

        private bool CanDeactivateUser(ApplicationUser currentUser, ApplicationUser targetUser)
        {
            // SuperAdmin can deactivate anyone except themselves
            if (currentUser.Role == UserRole.SuperAdmin)
                return currentUser.Id != targetUser.Id;

            // OrganizationAdmin can deactivate users in their organization (except other admins)
            if (currentUser.Role == UserRole.OrganizationAdmin)
            {
                return currentUser.OrganizationId == targetUser.OrganizationId &&
                       targetUser.Role != UserRole.SuperAdmin &&
                       targetUser.Role != UserRole.OrganizationAdmin &&
                       currentUser.Id != targetUser.Id;
            }

            return false;
        }

        private string GenerateTemporaryPassword()
        {
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnpqrstuvwxyz23456789!@#$%^&*";
            var random = new Random();
            var result = new StringBuilder();

            // Ensure at least one of each type
            result.Append(chars[random.Next(0, 26)]); // Uppercase
            result.Append(chars[random.Next(26, 52)]); // Lowercase
            result.Append(chars[random.Next(52, 62)]); // Number
            result.Append(chars[random.Next(62, chars.Length)]); // Special

            // Fill remaining 8 characters randomly
            for (int i = 4; i < 12; i++)
            {
                result.Append(chars[random.Next(chars.Length)]);
            }

            // Shuffle the result
            var passwordChars = result.ToString().ToCharArray();
            for (int i = passwordChars.Length - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                (passwordChars[i], passwordChars[j]) = (passwordChars[j], passwordChars[i]);
            }

            return new string(passwordChars);
        }
    }

    // DTOs with proper validation attributes
    public class UserDto
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? IdNumber { get; set; }
        public DateTime? DateOfBirth { get; set; }
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public Gender? Gender { get; set; }
        public string Email { get; set; } = string.Empty;
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public UserRole Role { get; set; }
        public Guid? OrganizationId { get; set; }
        public bool IsActive { get; set; }
        public bool EmailConfirmed { get; set; }
        public DateTime? LastLogin { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CreateUserRequest
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        [MinLength(8, ErrorMessage = "Password must be at least 8 characters long")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "First name is required")]
        [StringLength(50, ErrorMessage = "First name cannot exceed 50 characters")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Last name is required")]
        [StringLength(50, ErrorMessage = "Last name cannot exceed 50 characters")]
        public string LastName { get; set; } = string.Empty;

        [StringLength(13, MinimumLength = 13, ErrorMessage = "ID number must be exactly 13 digits")]
        [RegularExpression(@"^\d{13}$", ErrorMessage = "ID number must contain only digits")]
        public string? IdNumber { get; set; }

        public DateTime? DateOfBirth { get; set; }

        [JsonConverter(typeof(JsonStringEnumConverter))]
        public Gender? Gender { get; set; }

        [Required(ErrorMessage = "Role is required")]
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public UserRole Role { get; set; }

        public Guid? OrganizationId { get; set; }
    }

    public class UpdateUserRequest
    {
        [Required(ErrorMessage = "First name is required")]
        [StringLength(50, ErrorMessage = "First name cannot exceed 50 characters")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Last name is required")]
        [StringLength(50, ErrorMessage = "Last name cannot exceed 50 characters")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Role is required")]
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public UserRole Role { get; set; }

        public Guid? OrganizationId { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class UserSearchRequest
    {
        public string? SearchTerm { get; set; }
        public Guid? OrganizationId { get; set; }

        [JsonConverter(typeof(JsonStringEnumConverter))]
        public UserRole? Role { get; set; }

        public bool? IsActive { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Page must be at least 1")]
        public int Page { get; set; } = 1;

        [Range(1, 100, ErrorMessage = "Page size must be between 1 and 100")]
        public int PageSize { get; set; } = 20;
    }

    public class CreateUserResponse
    {
        public UserDto User { get; set; } = new();
        public string TemporaryPassword { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }

    public class PasswordResetResponse
    {
        public string TemporaryPassword { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }
    }

    public class PasswordResetRequest
    {
        public string? Password { get; set; }
    }
}
