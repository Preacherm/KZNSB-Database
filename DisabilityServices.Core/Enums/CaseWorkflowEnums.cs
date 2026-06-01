namespace DisabilityServices.Core.Enums
{
    public enum CaseParticipantRole
    {
        Creator = 1,
        PrimaryWorker = 2,
        Collaborator = 3,
        ReferredWorker = 4,
        Supervisor = 5
    }

    public enum InternalReferralStatus
    {
        Pending = 1,
        Accepted = 2,
        InProgress = 3,
        Completed = 4,
        Cancelled = 5,
        ReferredOn = 6
    }

    public enum NotificationType
    {
        InternalReferralAssigned = 1,
        InternalReferralCompleted = 2,
        CaseActionAdded = 3,
        CaseStatusChanged = 4
    }
}
