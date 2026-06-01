using DisabilityServices.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace DisabilityServices.Application.Services
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CurrentUserService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public Guid? UserId
        {
            get
            {
                var userIdClaim = GetClaimValue(ClaimTypes.NameIdentifier);
                return userIdClaim != null && Guid.TryParse(userIdClaim, out var userId) ? userId : null;
            }
        }

        public string? UserName => GetClaimValue(ClaimTypes.Name);

        public string? Email => GetClaimValue(ClaimTypes.Email);

        public Guid? OrganizationId
        {
            get
            {
                var orgIdClaim = GetClaimValue("OrganizationId");
                return orgIdClaim != null && Guid.TryParse(orgIdClaim, out var orgId) ? orgId : null;
            }
        }

        public string? Role => GetClaimValue(ClaimTypes.Role);

        public bool IsAuthenticated => _httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated ?? false;

        public bool IsInRole(string role)
        {
            return _httpContextAccessor.HttpContext?.User?.IsInRole(role) ?? false;
        }

        public bool HasPermission(string permission)
        {
            var permissionClaim = GetClaimValue("permissions");
            if (string.IsNullOrEmpty(permissionClaim))
                return false;

            return permissionClaim.Contains(permission, StringComparison.OrdinalIgnoreCase);
        }

        private string? GetClaimValue(string claimType)
        {
            return _httpContextAccessor.HttpContext?.User?.FindFirst(claimType)?.Value;
        }
    }
}