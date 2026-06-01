using DisabilityServices.Core.Entities;
using DisabilityServices.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DisabilityServices.Core.Models.Common
{
    public abstract class SearchRequest
    {
        public string? SearchTerm { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public string? SortBy { get; set; }
        public bool SortDescending { get; set; } = false;
    }

    public class PersonSearchRequest : SearchRequest
    {
        public string? Province { get; set; }
        public string? District { get; set; }
        public string? Municipality { get; set; }
        public string? DisabilityType { get; set; }
        public IEnumerable<string>? DisabilityTypes { get; set; }
        public bool? HasActiveCases { get; set; }
        public bool? HasConsent { get; set; }
        public DateTime? DateOfBirthFrom { get; set; }
        public DateTime? DateOfBirthTo { get; set; }
        public Gender? Gender { get; set; }
        // Scoping - set by controller based on user role, not from query string
        [System.Text.Json.Serialization.JsonIgnore]
        public Guid? ScopeOrganizationId { get; set; }
        [System.Text.Json.Serialization.JsonIgnore]
        public Guid? ScopeWorkerId { get; set; }
    }

    public class CaseSearchRequest : SearchRequest
    {
        public Guid? PersonId { get; set; }
        public Guid? WorkerId { get; set; }
        public Guid? OrganizationId { get; set; }
        public CaseStatus? Status { get; set; }
        public Priority? Priority { get; set; }
        public DateTime? OpenedDateFrom { get; set; }
        public DateTime? OpenedDateTo { get; set; }
    }

    public class ServiceSearchRequest : SearchRequest
    {
        public string? Province { get; set; }
        public string? District { get; set; }
        public Guid? CategoryId { get; set; }
        public Guid? ProviderOrganizationId { get; set; }
        public bool? IsActive { get; set; }
    }
}
