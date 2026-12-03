export interface SmtpSettings {
  host: string;
  port: number;
  senderEmail: string;
  senderName: string;
  password?: string;
  enableSsl: boolean;
  useDefaultCredentials?: boolean;
}

export interface TechnicalSkill {
  name: string;
  experience: string;
}

export interface CandidateProfile {
  name: string;
  contactNumber: string;
  email: string;
  targetRole: string;
  totalExperience: string;
  relevantExperience: string;
  technicalSkills: TechnicalSkill[];
  introductionText: string;
  closingText: string;
}

export interface EmailTemplate {
  id: string;
  name: string;
  description: string;
  style: 'simple' | 'modern' | 'blackwhite' | 'custom';
  defaultSubject: string;
  htmlBody: string;
}

export interface SmtpTestResponse {
  success: boolean;
  message: string;
}

export interface SendResponse {
  success: boolean;
  message: string;
  messageId?: string;
  sentAt?: string;
}

export interface ExcelRecipient {
  email: string;
  name: string;
  company: string;
  role: string;
  status: 'Ready' | 'Sending' | 'Scheduled' | 'Sent' | 'Failed' | 'Skipped';
  errorMessage?: string;
  selected?: boolean;
}

export interface BulkSendStatus {
  totalRecipients: number;
  sentCount: number;
  failedCount: number;
  results: ExcelRecipient[];
}

export type BulkSendEvent =
  | { type: 'result'; recipient: ExcelRecipient }
  | { type: 'summary'; summary: BulkSendStatus };

export interface ScheduledEmailMessage {
  toEmail: string;
  recipientName: string;
  subject: string;
  status: 'Pending' | 'Sending' | 'Sent' | 'Failed' | 'Skipped';
  errorMessage?: string;
}

export interface ScheduledEmailJob {
  id: string;
  scheduledAtUtc: string;
  createdAtUtc: string;
  status: 'Pending' | 'Sending' | 'Completed' | 'Failed' | 'Cancelled' | 'Interrupted';
  messages: ScheduledEmailMessage[];
  sentCount: number;
  failedCount: number;
}

export interface TemplatePreviewResponse {
  subject: string;
  htmlBody: string;
}

export interface AtsCategoryScore {
  name: string;
  score: number;
  maxScore: number;
  status: 'Pass' | 'Warning' | 'Fail';
  summary: string;
}

export interface AtsSuggestion {
  id: string;
  severity: 'Critical' | 'Recommended' | 'Tip';
  category: string;
  title: string;
  description: string;
  autoFixAvailable: boolean;
  selectedForFix: boolean;
}

export interface AtsCheckResult {
  fileName: string;
  overallScore: number;
  verdict: string;
  isAtsFriendly: boolean;
  wordCount: number;
  rawTextSnippet: string;
  parsedProfile: CandidateProfile;
  categories: AtsCategoryScore[];
  suggestions: AtsSuggestion[];
  matchedKeywords: string[];
  missingKeywords: string[];
}

export interface AtsImproveRequest {
  profile: CandidateProfile;
  targetRole: string;
  jobDescription?: string;
  keywordsToAdd: string[];
  appliedSuggestionIds: string[];
  linkedInUrl?: string;
  location?: string;
  education?: string;
}

export interface AtsImproveResponse {
  improvedScore: number;
  fileName: string;
  previewHtml: string;
  plainText: string;
  appliedImprovements: string[];
}
