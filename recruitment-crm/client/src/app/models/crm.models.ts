export enum RecruitmentStage {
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

export const StageNames: { [key: number]: string } = {
  1: 'Lead → Contract',
  2: 'Client Onboarding',
  3: 'Job Requirement',
  4: 'Sourcing',
  5: 'Parsing + Dedupe',
  6: 'Matching + Shortlist',
  7: 'Submission',
  8: 'Screening & Interview',
  9: 'Offer + Negotiation',
  10: 'Joining + BGV',
  11: 'Closure → Invoicing',
  12: 'Activity Log'
};

export interface ClientDto {
  id: string;
  name: string;
  code: string;
  industry: string;
  countryCode: string;
  city: string;
  billingAddress: string;
  defaultFeePercentage: number;
  defaultPaymentTermsDays: number;
  replacementGuaranteeDays: number;
  activeJobsCount: number;
}

export interface JobSkillDto {
  skillId: string;
  skillName: string;
  isMustHave: boolean;
  minYearsRequired: number;
}

export interface JobDto {
  id: string;
  clientId: string;
  clientName: string;
  title: string;
  description: string;
  department: string;
  minExperienceYears: number;
  maxExperienceYears: number;
  openingsCount: number;
  filledCount: number;
  remainingOpenings: number;
  rejectionCount: number;
  requiresRequirementReview: boolean;
  locationCity: string;
  locationCountry: string;
  isRemote: boolean;
  targetNoticePeriodDays: number;
  currencyCode: string;
  minBudget: number;
  maxBudget: number;
  minBudgetNormalized: number;
  maxBudgetNormalized: number;
  status: number;
  skills: JobSkillDto[];
  totalApplicationsCount: number;
}

export enum ApplicationStatus {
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

export enum OfferStatus {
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

export enum SlaStatus {
  OnTrack = 1,
  ReminderSent_3Days = 2,
  EscalatedToAdmin_5Days = 3
}

export interface MaskedProfileDto {
  applicationId: string;
  candidateId: string;
  maskedName: string;
  maskedCompany: string;
  totalExperienceYears: number;
  currentLocationCity: string;
  currentLocationCountry: string;
  expectedSalary: number;
  expectedCurrencyCode: string;
  noticePeriodDays: number;
  skills: string[];
  matchScore: number;
  watermarkText: string;
  watermarkToken: string;
  totalViewsCount: number;
  platformMeetingNotice: string;
}

export enum GuaranteeStatus {
  UnderGuarantee = 1,
  Completed = 2,
  ReplacementClaimed = 3,
  CreditNoteIssued = 4
}

export interface CandidateDto {
  id: string;
  fullName: string;
  email: string;
  phoneE164: string;
  totalExperienceYears: number;
  currentLocationCity: string;
  currentLocationCountry: string;
  willingToRelocate: boolean;
  currentCurrencyCode: string;
  currentSalary: number;
  expectedCurrencyCode: string;
  expectedSalary: number;
  expectedSalaryNormalized: number;
  noticePeriodDays: number;
  nationality: string;
  visaStatus: number;
  requiresVisaSponsorship: boolean;
  currentCompany?: string;
  currentDesignation?: string;
  source: string;
  skills: string[];
}

export interface CandidateMatchResultDto {
  candidateId: string;
  candidateName: string;
  email: string;
  phoneE164: string;
  experienceYears: number;
  locationCity: string;
  noticePeriodDays: number;
  expectedSalary: number;
  currencyCode: string;
  totalScore: number;
  mustHaveSkillsScore: number;
  experienceScore: number;
  locationScore: number;
  noticePeriodScore: number;
  salaryFitScore: number;
  isKnockedOut: boolean;
  knockoutReason?: string;
  explainabilitySummary: string;
  matchedSkills: string[];
  missingMustHaveSkills: string[];
}

export interface ApplicationDto {
  id: string;
  jobId: string;
  jobTitle: string;
  clientName: string;
  candidateId: string;
  candidateName: string;
  candidateEmail: string;
  candidateExperience: number;
  currentStage: RecruitmentStage;
  status: number;
  rejectionReason?: string;
  matchScore: number;
  consentGranted?: boolean;
  consentGrantedAtUtc?: string;
  telephonicScreeningPassed?: boolean;
  slaStatus?: number;
  profileViewCount?: number;
  createdAtUtc: string;
}

export interface ActivityDto {
  id: string;
  entityType: string;
  entityId: string;
  activityType: number;
  title: string;
  description: string;
  createdByName?: string;
  createdAtUtc: string;
}

export interface DashboardSummaryDto {
  totalOpenJobs: number;
  totalCandidates: number;
  totalActiveApplications: number;
  pendingFollowUpsCount: number;
  totalPlacementsRevenueNormalized: number;
  stageBreakdown: { [key: string]: number };
  recentActivities: ActivityDto[];
}

export interface CopilotQueryResponse {
  answer: string;
  intent: string;
  candidates?: CandidateMatchResultDto[];
  draftedText?: string;
}

export interface ResumeParseResultDto {
  parseJobId: string;
  status: string;
  overallConfidenceScore: number;
  requiresHumanReview: boolean;
  promptInjectionDetected: boolean;
  sanitizedWarning?: string;
  parsedCandidate?: CandidateDto;
  rawExtractedText?: string;
}

export interface QuantifiedBulletPoint {
  category: string;
  originalDraft: string;
  enhancedWithMetrics: string;
  metricImpact: string;
}

export interface ResumeEnhancementRequest {
  candidateId?: string;
  targetJobId?: string;
  fullName?: string;
  currentDesignation?: string;
  experienceYears?: number;
  locationCity?: string;
  email?: string;
  phone?: string;
  currentSkills?: string[];
  rawResumeText?: string;
}

export interface WorkExperienceSection {
  company: string;
  role: string;
  duration: string;
  projectName: string;
  enhancedBulletPoints: string[];
}

export interface ResumeEnhancementResultDto {
  candidateId: string;
  fullName: string;
  originalAtsScore: number;
  enhancedAtsScore: number;
  scoreImprovementPercent: number;
  enhancedExecutiveSummary: string;
  quantifiedBulletPoints: QuantifiedBulletPoint[];
  categorizedCompetencies: { [key: string]: string[] };
  workExperience?: WorkExperienceSection[];
  education?: string;
  injectedAtsKeywords: string[];
  recruiterClientPitch: string;
  formattedAtsResumeMarkdown: string;
  email?: string;
  phone?: string;
  locationCity?: string;
  roleTitle?: string;
}

