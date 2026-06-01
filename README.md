Disability Services Database - Authentication & Authorization Documentation
Table of Contents

System Overview
Architecture
Authentication Flow
Authorization System
User Roles & Permissions
API Endpoints
Configuration
Database Schema
Security Features
Implementation Guide
Testing
Troubleshooting


1. System Overview
The Disability Services Database implements a comprehensive authentication and authorization system designed for multi-tenant SaaS operations in South Africa's disability services sector. The system ensures POPIA compliance while providing granular access control across different organizational boundaries.
Key Features

JWT-based Authentication: Stateless authentication using JSON Web Tokens
Refresh Token Mechanism: Secure token refresh without re-authentication
Role-Based Access Control (RBAC): Five hierarchical user roles
Permission-Based Authorization: Fine-grained access control
Multi-Tenant Data Isolation: Organization-level data separation
POPIA Compliance: Consent-based data access controls
Audit Logging: Comprehensive security event tracking

Technology Stack

Framework: ASP.NET Core 8.0
Identity Management: ASP.NET Core Identity
Token Generation: System.IdentityModel.Tokens.Jwt
Database: SQL Server with Entity Framework Core
Caching: In-memory cache for permission checks


2. Architecture
Component Overview
┌─────────────────────────────────────────────────────────────┐
│                     Client Application                       │
│                    (Angular/Mobile App)                      │
└─────────────────┬──────────────────┬────────────────────────┘
                  │                  │
                  │  JWT Token       │ Refresh Token
                  │                  │ (HTTP-Only Cookie)
                  ▼                  ▼
┌─────────────────────────────────────────────────────────────┐
│                    API Gateway                               │
│                 (Authentication MW)                          │
└─────────────────┬──────────────────────────────────────────┘
                  │
                  ▼
┌─────────────────────────────────────────────────────────────┐
│              Authentication Controller                       │
│         ┌─────────────┐    ┌─────────────┐                 │
│         │   Login     │    │   Register  │                 │
│         └─────────────┘    └─────────────┘                 │
└─────────────────┬──────────────────────────────────────────┘
                  │
                  ▼
┌─────────────────────────────────────────────────────────────┐
│              Authorization Services                          │
│  ┌──────────────┐  ┌───────────────┐  ┌─────────────────┐ │
│  │ JWT Service  │  │  Permission   │  │  User Service   │ │
│  │              │  │   Service     │  │                 │ │
│  └──────────────┘  └───────────────┘  └─────────────────┘ │
└─────────────────┬──────────────────────────────────────────┘
                  │
                  ▼
┌─────────────────────────────────────────────────────────────┐
│                    Data Layer                                │
│         ┌─────────────┐    ┌─────────────┐                 │
│         │   Identity  │    │ Permissions │                 │
│         │   Tables    │    │   Tables    │                 │
│         └─────────────┘    └─────────────┘                 │
└─────────────────────────────────────────────────────────────┘
Core Components

AuthController: Handles authentication requests (login, register, refresh)
JwtTokenService: Generates and validates JWT tokens
UserPermissionService: Manages user permissions and access checks
Authorization Handlers: Custom handlers for permission-based authorization
Identity Models: Extended ASP.NET Core Identity models


3. Authentication Flow
3.1 Login Flow
mermaidsequenceDiagram
    participant Client
    participant API
    participant AuthService
    participant JwtService
    participant Database

    Client->>API: POST /api/auth/login
    API->>AuthService: ValidateCredentials(email, password)
    AuthService->>Database: Find User by Email
    Database-->>AuthService: User Data
    AuthService->>AuthService: Verify Password
    AuthService->>JwtService: GenerateTokens(user)
    JwtService->>Database: Create Refresh Token
    JwtService-->>AuthService: JWT + Refresh Token
    AuthService-->>API: AuthenticationResult
    API->>Client: JWT (body) + Refresh Token (cookie)
3.2 Token Refresh Flow
mermaidsequenceDiagram
    participant Client
    participant API
    participant JwtService
    participant Database

    Client->>API: POST /api/auth/refresh-token
    API->>JwtService: ValidateRefreshToken(token)
    JwtService->>Database: Find Refresh Token
    Database-->>JwtService: Token Data
    JwtService->>JwtService: Validate Token
    JwtService->>Database: Revoke Old Token
    JwtService->>Database: Create New Refresh Token
    JwtService-->>API: New JWT + Refresh Token
    API->>Client: New Tokens
3.3 JWT Token Structure
json{
  "header": {
    "alg": "HS256",
    "typ": "JWT"
  },
  "payload": {
    "sub": "user-guid",
    "email": "user@example.com",
    "name": "John Doe",
    "role": "SocialWorker",
    "organizationId": "org-guid",
    "permissions": ["persons:read", "cases:create"],
    "jti": "unique-token-id",
    "iat": 1234567890,
    "exp": 1234571490
  }
}

4. Authorization System
4.1 Authorization Pipeline

JWT Validation: Verify token signature and expiration
User Context: Extract user claims from token
Permission Check: Verify user has required permission
Resource Access: Check user can access specific resource
Organization Filter: Apply multi-tenant data isolation

4.2 Permission-Based Authorization
csharp// Permission Structure
"resource:action"

// Examples:
"persons:read"      // Can view person records
"persons:create"    // Can create new persons
"persons:update"    // Can edit existing persons
"persons:delete"    // Can delete persons
"cases:assign"      // Can assign cases to workers
4.3 Authorization Handlers

PermissionAuthorizationHandler: Checks general permissions
PersonPermissionHandler: Checks person-specific access
OrganizationDataAuthorizationHandler: Enforces organization boundaries


5. User Roles & Permissions
5.1 Role Hierarchy
RoleDescriptionAccess LevelSuperAdminSystem administratorFull system accessOrganizationAdminOrganization managerFull organization accessSocialWorkerField workerAssigned cases onlyCaseManagerCase coordinatorCase management accessViewerRead-only userView permissions only
5.2 Permission Matrix
PermissionSuperAdminOrgAdminSocialWorkerCaseManagerViewerpersons:read✓✓✓*✓✓persons:create✓✓✓✗✗persons:update✓✓✓*✗✗persons:delete✓✓✗✗✗cases:read✓✓✓*✓✓cases:create✓✓✓✗✗cases:assign✓✓✗✓✗services:manage✓✓✗✗✗reports:create✓✓✓*✓✗users:manage✓✓✗✗✗
*Limited to assigned cases/persons
5.3 Special Permissions

Data Consent Access: Requires explicit consent from person
Cross-Organization Access: Requires special permission grant
Sensitive Data Access: Additional audit logging


6. API Endpoints
6.1 Authentication Endpoints
EndpointMethodDescriptionAuth Required/api/auth/registerPOSTRegister new userNo/api/auth/loginPOSTUser loginNo/api/auth/refresh-tokenPOSTRefresh JWT tokenNo/api/auth/logoutPOSTLogout userYes/api/auth/revoke-tokenPOSTRevoke refresh tokenYes/api/auth/meGETGet current userYes/api/auth/permissionsGETGet user permissionsYes
6.2 Request/Response Examples
Login Request
jsonPOST /api/auth/login
{
  "email": "john.doe@example.com",
  "password": "SecurePass123!"
}
Login Response
json{
  "accessToken": "eyJhbGciOiJIUzI1NiIs...",
  "expiresAt": "2024-01-20T15:30:00Z",
  "success": true
}
Register Request
jsonPOST /api/auth/register
{
  "email": "jane.smith@org.com",
  "password": "StrongPass456!",
  "firstName": "Jane",
  "lastName": "Smith",
  "organizationId": "550e8400-e29b-41d4-a716-446655440000",
  "role": "SocialWorker"
}

7. Configuration
7.1 appsettings.json Configuration
json{
  "Authentication": {
    "Jwt": {
      "Key": "ThisIsAVerySecureKeyThatShouldBeAtLeast256BitsLong!@#$%",
      "Issuer": "DisabilityServicesAPI",
      "Audience": "DisabilityServicesClient",
      "ExpiryMinutes": 60,
      "RefreshTokenExpiryDays": 7
    }
  },
  "Identity": {
    "Password": {
      "RequiredLength": 8,
      "RequireDigit": true,
      "RequireUppercase": true,
      "RequireNonAlphanumeric": true,
      "RequiredUniqueChars": 4
    },
    "Lockout": {
      "MaxFailedAccessAttempts": 5,
      "DefaultLockoutTimeSpan": "00:15:00"
    }
  }
}
7.2 Environment-Specific Settings
Development

HTTPS not required for JWT
Extended token expiry for testing
Detailed error messages

Production

HTTPS required
Shorter token expiry
Generic error messages
Additional security headers


8. Database Schema
8.1 Identity Tables
sql-- ApplicationUsers (Extended from AspNetUsers)
CREATE TABLE ApplicationUsers (
    Id UNIQUEIDENTIFIER PRIMARY KEY,
    FirstName NVARCHAR(100) NOT NULL,
    LastName NVARCHAR(100) NOT NULL,
    OrganizationId UNIQUEIDENTIFIER NULL,
    Role INT NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    LastLogin DATETIME2 NULL,
    CreatedAt DATETIME2 NOT NULL,
    UpdatedAt DATETIME2 NULL,
    -- Standard Identity columns...
);

-- RefreshTokens
CREATE TABLE RefreshTokens (
    Id UNIQUEIDENTIFIER PRIMARY KEY,
    Token NVARCHAR(500) NOT NULL,
    Expires DATETIME2 NOT NULL,
    Created DATETIME2 NOT NULL,
    Revoked DATETIME2 NULL,
    CreatedByIp NVARCHAR(45),
    RevokedByIp NVARCHAR(45) NULL,
    ReplacedByToken NVARCHAR(500) NULL,
    ReasonRevoked NVARCHAR(200) NULL,
    UserId UNIQUEIDENTIFIER NOT NULL,
    FOREIGN KEY (UserId) REFERENCES ApplicationUsers(Id)
);

-- UserPermissions
CREATE TABLE UserPermissions (
    Id UNIQUEIDENTIFIER PRIMARY KEY,
    UserId UNIQUEIDENTIFIER NOT NULL,
    Permission NVARCHAR(100) NOT NULL,
    ResourceType NVARCHAR(50) NULL,
    ResourceId UNIQUEIDENTIFIER NULL,
    GrantedAt DATETIME2 NOT NULL,
    ExpiresAt DATETIME2 NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    FOREIGN KEY (UserId) REFERENCES ApplicationUsers(Id)
);

-- Indexes
CREATE INDEX IX_RefreshTokens_Token ON RefreshTokens(Token);
CREATE INDEX IX_RefreshTokens_UserId ON RefreshTokens(UserId);
CREATE INDEX IX_UserPermissions_UserId_Permission ON UserPermissions(UserId, Permission);
8.2 Entity Relationships
ApplicationUsers
    ├── RefreshTokens (1:N)
    ├── UserPermissions (1:N)
    ├── Organization (N:1)
    └── Cases (1:N) [as PrimaryWorker]

Organizations
    └── ApplicationUsers (1:N)

DataPermissions
    ├── Person (N:1)
    ├── Organization (N:1)
    └── User (N:1)

9. Security Features
9.1 Password Security

Minimum Requirements: 8 characters, uppercase, lowercase, digit, special character
Password Hashing: PBKDF2 with HMAC-SHA256
Account Lockout: 5 failed attempts = 15-minute lockout
Password History: Prevents reuse of last 5 passwords

9.2 Token Security

JWT Signing: HMAC-SHA256 with 256-bit key
Token Expiry: Access token = 60 minutes, Refresh token = 7 days
Refresh Token Rotation: New token issued on each refresh
Token Revocation: Immediate revocation capability

9.3 Additional Security Measures

HTTPS Enforcement: Required in production
CORS Configuration: Restricted to known origins
Rate Limiting: Prevents brute force attacks
IP Tracking: Logs authentication attempts
Audit Logging: All security events logged

9.4 POPIA Compliance

Consent Tracking: Explicit consent for data access
Data Minimization: Only required claims in tokens
Access Logging: All data access is audited
Right to Access: Users can view their permissions


10. Implementation Guide
10.1 Setting Up Authentication
csharp// 1. Configure services in Program.cs
builder.Services.AddIdentity<ApplicationUser, IdentityRole<Guid>>(options =>
{
    // Configure password requirements
    options.Password.RequiredLength = 8;
    options.Password.RequireDigit = true;
    // ... other settings
})
.AddEntityFrameworkStores<DisabilityServicesDbContext>()
.AddDefaultTokenProviders();

// 2. Configure JWT
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            // ... other settings
        };
    });

// 3. Add authorization policies
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("CanViewPersons", policy =>
        policy.Requirements.Add(new PermissionRequirement("persons:read")));
});
10.2 Protecting Controllers
csharp[ApiController]
[Route("api/[controller]")]
[Authorize] // Requires authentication
public class PersonsController : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = "CanViewPersons")] // Requires specific permission
    public async Task<IActionResult> GetPersons()
    {
        // Implementation
    }
}
10.3 Custom Authorization
csharp// Check custom permissions
var authResult = await _authorizationService.AuthorizeAsync(
    User, 
    resourceId, 
    new PersonPermissionRequirement("persons:update"));

if (!authResult.Succeeded)
{
    return Forbid();
}

11. Testing
11.1 Unit Tests
csharp[Fact]
public async Task UserPermissionService_CheckPermission_ReturnsTrueForValidPermission()
{
    // Arrange
    var userId = Guid.NewGuid();
    var permission = "persons:read";
    
    // Act
    var result = await _permissionService.UserHasPermissionAsync(userId, permission);
    
    // Assert
    Assert.True(result);
}
11.2 Integration Tests
csharp[Fact]
public async Task AuthController_Login_ReturnsTokenForValidCredentials()
{
    // Arrange
    var loginRequest = new LoginRequest 
    { 
        Email = "test@example.com", 
        Password = "Test123!" 
    };
    
    // Act
    var response = await _client.PostAsJsonAsync("/api/auth/login", loginRequest);
    
    // Assert
    response.EnsureSuccessStatusCode();
    var result = await response.Content.ReadFromJsonAsync<AuthenticationResult>();
    Assert.NotNull(result?.AccessToken);
}
11.3 Testing Checklist

 Valid login returns JWT token
 Invalid credentials return 401
 Expired token returns 401
 Refresh token works correctly
 Protected endpoints require authentication
 Permission-based authorization works
 Multi-tenant isolation is enforced
 Account lockout after failed attempts


12. Troubleshooting
12.1 Common Issues
IssueCauseSolution401 UnauthorizedExpired tokenRefresh token or re-login403 ForbiddenInsufficient permissionsCheck user permissionsToken validation failsWrong signing keyVerify JWT configurationCan't access other org dataMulti-tenant isolationWorking as designed
12.2 Debugging Authentication
csharp// Enable detailed logging
builder.Services.AddAuthentication()
    .AddJwtBearer(options =>
    {
        options.Events = new JwtBearerEvents
        {
            OnAuthenticationFailed = context =>
            {
                logger.LogError("Auth failed: {Error}", context.Exception);
                return Task.CompletedTask;
            }
        };
    });
12.3 Monitoring
Key metrics to monitor:

Failed login attempts
Token refresh rate
Authorization failures
Account lockouts
Permission check performance


Appendix A: Permission Reference
Complete Permission List
// Person Management
persons:read        - View person records
persons:create      - Create new persons
persons:update      - Edit existing persons
persons:delete      - Delete persons
persons:export      - Export person data

// Case Management
cases:read          - View cases
cases:create        - Create new cases
cases:update        - Update case information
cases:assign        - Assign cases to workers
cases:close         - Close cases
cases:delete        - Delete cases

// Service Management
services:read       - View services
services:create     - Create services
services:update     - Update services
services:delete     - Delete services
referrals:create    - Create service referrals

// Reporting
reports:read        - View reports
reports:create      - Create reports
reports:export      - Export reports

// User Management
users:read          - View users
users:create        - Create users
users:update        - Update users
users:delete        - Delete users
users:permissions   - Manage user permissions

// System Administration
system:config       - System configuration
system:audit        - View audit logs
system:backup       - Backup operations

Appendix B: Code Snippets
B.1 Custom Authorization Attribute
csharppublic class RequirePermissionAttribute : AuthorizeAttribute, IAuthorizationFilter
{
    private readonly string _permission;

    public RequirePermissionAttribute(string permission)
    {
        _permission = permission;
    }

    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var user = context.HttpContext.User;
        if (!user.Identity?.IsAuthenticated ?? true)
        {
            context.Result = new UnauthorizedResult();
            return;
        }

        var permissionService = context.HttpContext
            .RequestServices
            .GetRequiredService<IUserPermissionService>();
            
        var userId = Guid.Parse(user.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "");
        var hasPermission = permissionService
            .UserHasPermissionAsync(userId, _permission)
            .GetAwaiter()
            .GetResult();

        if (!hasPermission)
        {
            context.Result = new ForbidResult();
        }
    }
}

// Usage
[RequirePermission("persons:create")]
public async Task<IActionResult> CreatePerson(CreatePersonRequest request)
{
    // Implementation
}
B.2 Authorization Extension Methods
csharppublic static class AuthorizationExtensions
{
    public static Guid GetUserId(this ClaimsPrincipal user)
    {
        var claim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.TryParse(claim, out var userId) ? userId : Guid.Empty;
    }

    public static Guid? GetOrganizationId(this ClaimsPrincipal user)
    {
        var claim = user.FindFirst("organizationId")?.Value;
        return Guid.TryParse(claim, out var orgId) ? orgId : null;
    }

    public static UserRole GetUserRole(this ClaimsPrincipal user)
    {
        var roleClaim = user.FindFirst("role")?.Value;
        return Enum.TryParse<UserRole>(roleClaim, out var role) 
            ? role 
            : UserRole.Viewer;
    }

    public static bool HasPermission(this ClaimsPrincipal user, string permission)
    {
        return user.Claims
            .Where(c => c.Type == "permission")
            .Any(c => c.Value == permission);
    }
}

This documentation provides a comprehensive guide to the authentication and authorization system. It serves as both a reference for developers and a technical specification for the system's security architecture.