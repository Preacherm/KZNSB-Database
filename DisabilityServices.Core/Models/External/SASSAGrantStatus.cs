using DisabilityServices.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DisabilityServices.Core.Models.External
{
    public class SASSAGrantStatus
    {
        public GrantStatus Status { get; set; }
        public decimal? MonthlyAmount { get; set; }
        public DateTime? NextPaymentDate { get; set; }
        public DateTime? ApplicationDate { get; set; }
        public string? Message { get; set; }
    }

    public class SASSAGrantApplication
    {
        public string IdNumber { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public string DisabilityType { get; set; } = string.Empty;
        public string MedicalCertificate { get; set; } = string.Empty; // Base64 encoded
        public string ContactNumber { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
    }

    public class SASSAApplicationResult
    {
        public string ApplicationNumber { get; set; } = string.Empty;
        public DateTime SubmissionDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? Message { get; set; }
    }
}
