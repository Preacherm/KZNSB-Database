using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DisabilityServices.Core.Enums
{
    public enum NoteType
    {
        General = 1,
        Assessment = 2,
        ServiceDelivery = 3,
        FollowUp = 4,
        Incident = 5,
        Meeting = 6,
        PhoneCall = 7,
        HomeVisit = 8,
        MedicalUpdate = 9,
        LegalUpdate = 10,
        ProgressUpdate = 11,
        Complaint = 12
    }

    public enum NotePriority
    {
        Low = 1,
        Normal = 2,
        High = 3,
        Urgent = 4,
        Critical = 5
    }

    public enum DocumentType
    {
        IdentityDocument = 1,
        MedicalReport = 2,
        AssessmentReport = 3,
        Photo = 4,
        Letter = 5,
        Form = 6,
        Contract = 7,
        Invoice = 8,
        Receipt = 9,
        Certificate = 10,
        Legal = 11,
        Insurance = 12,
        Other = 99
    }

    public enum DocumentCategory
    {
        Personal = 1,
        Medical = 2,
        Legal = 3,
        Financial = 4,
        Administrative = 5,
        Evidence = 6,
        Correspondence = 7,
        Other = 99
    }

    public enum ActivityType
    {
        PhoneCall = 1,
        Meeting = 2,
        HomeVisit = 3,
        OfficeVisit = 4,
        Assessment = 5,
        ServiceDelivery = 6,
        Referral = 7,
        FollowUp = 8,
        Documentation = 9,
        Training = 10,
        CourtAppearance = 11,
        MedicalAppointment = 12,
        Administrative = 13,
        Achievement = 14
    }

    public enum ActivityStatus
    {
        Planned = 1,
        InProgress = 2,
        Completed = 3,
        Cancelled = 4,
        Postponed = 5,
        NoShow = 6
    }

    public enum ActivityPriority
    {
        Low = 1,
        Normal = 2,
        High = 3,
        Urgent = 4
    }
}
