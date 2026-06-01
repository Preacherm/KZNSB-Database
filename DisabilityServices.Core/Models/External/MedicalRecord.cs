using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DisabilityServices.Core.Models.External
{
    public class MedicalRecord
    {
        public string RecordId { get; set; } = string.Empty;
        public DateTime RecordDate { get; set; }
        public string Provider { get; set; } = string.Empty;
        public string RecordType { get; set; } = string.Empty;
        public string Diagnosis { get; set; } = string.Empty;
        public string Treatment { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
    }

    public class RehabilitationService
    {
        public string ServiceId { get; set; } = string.Empty;
        public string ServiceName { get; set; } = string.Empty;
        public string Provider { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string ContactInfo { get; set; } = string.Empty;
        public string[] ServicesOffered { get; set; } = Array.Empty<string>();
        public bool IsAvailable { get; set; }
    }

    public class Appointment
    {
        public string AppointmentId { get; set; } = string.Empty;
        public DateTime AppointmentDate { get; set; }
        public string Provider { get; set; } = string.Empty;
        public string ServiceType { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
    }

    public class BookAppointmentRequest
    {
        public Guid PersonId { get; set; }
        public string IdNumber { get; set; } = string.Empty;
        public string ServiceType { get; set; } = string.Empty;
        public string PreferredProvider { get; set; } = string.Empty;
        public DateTime PreferredDate { get; set; }
        public string Notes { get; set; } = string.Empty;
        public string ConsentToken { get; set; } = string.Empty;
    }
}
