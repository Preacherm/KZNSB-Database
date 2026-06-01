using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DisabilityServices.Core.Enums
{
    public enum AssessmentType
    {
        InitialDisabilityAssessment = 1,
        FunctionalAssessment = 2,
        CognitiveAssessment = 3,
        MobilityAssessment = 4,
        SocialAssessment = 5,
        VocationalAssessment = 6,
        IndependentLivingAssessment = 7,
        MedicalAssessment = 8,
        PsychologicalAssessment = 9,
        ReassessmentAnnual = 10,
        ReassessmentAdHoc = 11
    }

    public enum AssessmentStatus
    {
        Scheduled = 1,
        InProgress = 2,
        Completed = 3,
        Cancelled = 4,
        Rescheduled = 5,
        NoShow = 6,
        PendingReview = 7,
        Approved = 8,
        RequiresRevision = 9
    }

    public enum DisabilityLevel
    {
        None = 0,
        Mild = 1,
        Moderate = 2,
        Severe = 3,
        Profound = 4
    }

    public enum QuestionType
    {
        Text = 1,
        Number = 2,
        YesNo = 3,
        SingleChoice = 4,
        MultipleChoice = 5,
        Scale = 6,
        Date = 7,
        LongText = 8
    }
}
