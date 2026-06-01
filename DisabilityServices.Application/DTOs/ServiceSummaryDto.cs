using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DisabilityServices.Application.DTOs
{
    public class ServiceSummaryDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string OrganizationName { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string? Location { get; set; }
        public bool IsActive { get; set; }
        public int? Capacity { get; set; }
        public int? WaitingListCount { get; set; }
        public decimal? Cost { get; set; }
    }
}
