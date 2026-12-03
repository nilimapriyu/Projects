namespace RecruitmentCrm.Domain.Enums;

public enum UserRole
{
    SuperAdmin = 1,
    AgencyAdmin = 2,
    Recruiter = 3,
    CorporateHr = 4,
    Client = 5,
    Candidate = 6,
    AccountManager = 7,
    ExternalInterviewer = 8
}

public enum RecruitmentStage
{
    LeadContract = 1,
    ClientOnboarding = 2,
    JobRequirement = 3,
    Sourcing = 4,
    ParsingDedupe = 5,
    MatchingShortlist = 6,
    Submission = 7,
    ScreeningInterview = 8,
    OfferNegotiation = 9,
    JoiningBgv = 10,
    ClosureInvoicing = 11,
    ActivityLog = 12
}

public enum ApplicationStatus
{
    Active = 1,
    Shortlisted = 2,
    Submitted = 3,
    InterviewScheduled = 4,
    InterviewCompleted = 5,
    OfferExtended = 6,
    OfferAccepted = 7,
    Placed = 8,
    Rejected = 9,
    Withdrawn = 10,
    CandidateNoShow = 11,
    OfferDeclined = 12,
    NotJoined = 13,
    Ghosted = 14,
    TelephonicScreening = 15,
    ConsentPending = 16,
    BgvMinorDiscrepancy = 17
}

public enum JobStatus
{
    Draft = 1,
    Open = 2,
    OnHold = 3,
    Filled = 4,
    Closed = 5
}

public enum InterviewRoundStatus
{
    Scheduled = 1,
    Completed = 2,
    Cancelled = 3,
    Rescheduled = 4
}

public enum OfferStatus
{
    Draft = 1,
    Sent = 2,
    Accepted = 3,
    Declined = 4,
    CounterOffered = 5,
    RevisionLimitExceeded = 6,
    PendingAdminApproval = 7,
    AdminApproved = 8,
    AdminRejected = 9
}

public enum GuaranteeStatus
{
    UnderGuarantee = 1,
    Completed = 2,
    ReplacementClaimed = 3,
    CreditNoteIssued = 4
}

public enum InvoiceStatus
{
    Pending = 1,
    Sent = 2,
    Paid = 3,
    Overdue = 4,
    CreditNoteIssued = 5
}

public enum GuaranteeClaimType
{
    Replacement = 1,
    CreditNote = 2
}

public enum BgvStatus
{
    NotInitiated = 1,
    InProgress = 2,
    Verified = 3,
    Flagged = 4,
    Failed = 5,
    MinorDiscrepancy = 6
}

public enum SlaStatus
{
    OnTrack = 1,
    ReminderSent_3Days = 2,
    EscalatedToAdmin_5Days = 3
}

public enum ActivityType
{
    Call = 1,
    Note = 2,
    Email = 3,
    WhatsApp = 4,
    StageChange = 5,
    InterviewScheduled = 6,
    OfferCreated = 7,
    CandidateParsed = 8,
    SystemAlert = 9
}

public enum VisaStatus
{
    Citizen = 1,
    PermanentResident = 2,
    WorkVisa_H1B = 3,
    GccResident = 4,
    StudentVisa = 5,
    RequiresSponsorship = 6
}

