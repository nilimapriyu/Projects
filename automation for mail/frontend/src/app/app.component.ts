import { Component, OnInit, HostListener } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { DomSanitizer, SafeHtml } from '@angular/platform-browser';
import { EmailApiService } from './services/email-api.service';
import {
  SmtpSettings,
  CandidateProfile,
  EmailTemplate,
  ExcelRecipient,
  TechnicalSkill,
  SmtpTestResponse,
  SendResponse,
  BulkSendStatus,
  BulkSendEvent,
  ScheduledEmailJob,
  AtsCheckResult,
  AtsImproveRequest,
  AtsImproveResponse
} from './models/email.models';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.css']
})
export class AppComponent implements OnInit {
  theme: 'light' | 'dark' = 'light';

  // Top-level module tab (Send Mail & ETS/ATS Check)
  mainModule: 'send-mail' | 'ats-check' = 'send-mail';
  activeTab: 'single' | 'bulk' | 'settings' | 'templates' | 'scheduled' = 'single';

  // ATS / ETS Resume Checker state
  atsFile: File | null = null;
  atsTargetRole = 'Full Stack .NET Developer';
  atsJobDescription = '';
  isCheckingAts = false;
  atsResult: AtsCheckResult | null = null;
  atsError = '';
  isImprovingAts = false;
  atsImprovedResult: AtsImproveResponse | null = null;
  atsImprovedHtml: SafeHtml = '';
  atsSelectedKeywords: string[] = [];
  atsLinkedIn = '';
  atsLocation = 'India (Open to Remote / Hybrid)';
  atsEducation = 'Bachelor of Engineering (B.E.) / B.Tech in Computer Science';

  // Click-to-open ? Help Tooltip state
  activeHelpKey: string | null = null;

  helpTexts: Record<string, string> = {
    toEmail: 'Enter the recipient\'s email address. Click the + icon to add multiple recipients (10, 15, etc.) — each person receives a separate, individual email.',
    recipientName: 'Optional recipient name used in the greeting. If left blank, the email starts with "Hello,".',
    recipientCompany: 'Target organization name used to personalize the email content and subject.',
    cc: 'Carbon Copy: Optional comma-separated email addresses that will receive a visible copy of each sent email.',
    bcc: 'Blind Carbon Copy: Optional comma-separated email addresses that will receive a hidden copy without other recipients knowing.',
    subject: 'Subject line of the email. Supports dynamic tokens like {{Name}}, {{TargetRole}}, {{TotalExperience}}.',
    template: 'Select the HTML design for your email. Use "Live HTML Preview" to inspect the rendered email before sending.',
    attachments: 'Attach your Resume (PDF/DOCX) or supporting documents. Click "Auto-fill Profile" on a resume to extract details automatically.',
    profileResume: 'Upload your PDF, DOCX, or TXT resume to automatically extract and populate all candidate profile fields below.',
    fullName: 'Your full name as it appears in the email header, body, and signature.',
    contactNumber: 'Your primary phone/WhatsApp number for recruiters to reach you.',
    candidateEmail: 'Your contact email address displayed inside the email profile card.',
    targetRole: 'The job title or position you are applying for (used in subject and intro).',
    totalExperience: 'Your total years of professional work experience (e.g., 4+ Years).',
    relevantExperience: 'Years of experience directly relevant to the target role.',
    skills: 'Your technical skills and years of experience in each. Add or remove tags anytime.',
    introText: 'Opening paragraph introducing yourself and why you are a strong fit.',
    closingText: 'Closing note thanking the recruiter and mentioning your attached resume.',
    bulkExcel: 'Upload an Excel (.xlsx) or CSV file with columns: Email, Name, Company, Role.',
    bulkSubject: 'Subject line template for bulk emails. Tokens like {{Name}} and {{TargetRole}} are replaced automatically.',
    bulkTemplate: 'Choose which HTML email template to use for all recipients in this campaign.',
    bulkCc: 'Optional CC email(s) added to every email in this bulk campaign.',
    bulkBcc: 'Optional BCC email(s) added to every email in this bulk campaign.',
    bulkAttachments: 'Documents attached here (like your resume) will be sent with every email in the bulk list.',
    smtpProvider: 'Quick-fill host and port settings for popular email providers (Gmail, Outlook, Yahoo) or choose Custom.',
    smtpFromEmail: 'The "From Email ID" used to authenticate with SMTP and send emails.',
    smtpSenderName: 'The display name recipients will see in their inbox (e.g., Nilima Patil).',
    smtpPassword: 'Your email password, SMTP key, or 16-character Google App Password.',
    smtpHost: 'Outgoing mail server hostname (e.g., smtp.gmail.com).',
    smtpPort: 'SMTP port number (587 for TLS/STARTTLS, 465 for SSL).',
    smtpSsl: 'Enable encrypted SSL/TLS connection (recommended for all modern mail servers).',
    atsResume: 'Upload your current resume (.pdf, .docx, or .txt) to scan how well Applicant Tracking Systems (ATS/ETS) can read and rank it.',
    atsTargetRole: 'Specify the job title you are targeting so the ATS checker evaluates relevant skills and keywords.',
    atsJobDescription: 'Optional: Paste a job description here to check your resume against specific JD keywords and requirements.',
    atsKeywords: 'Click any missing keyword chip to include it in your improved ATS-friendly resume.',
    atsExtraInfo: 'Optional LinkedIn URL, Location, and Education details to include in your newly generated ATS resume.'
  };

  @HostListener('document:click')
  closeHelpTooltip(): void {
    this.activeHelpKey = null;
  }

  toggleHelp(key: string, event: Event): void {
    event.stopPropagation();
    this.activeHelpKey = this.activeHelpKey === key ? null : key;
  }

  // Candidate Profile (Pre-populated with Nilima Patil sample data, fully dynamic)
  profile: CandidateProfile = {
    name: 'Nilima Patil',
    contactNumber: '+91 7020532909',
    email: 'pnilima2909@gmail.com',
    targetRole: 'Full Stack .NET Developer',
    totalExperience: '4+ Years',
    relevantExperience: '4 Years 5 Months',
    technicalSkills: [
      { name: '.NET Core', experience: '4.5 Years' },
      { name: 'ASP.NET MVC / Web API', experience: '4 Years' },
      { name: 'C#', experience: '4 Years' },
      { name: 'Angular', experience: '4 Years' },
      { name: 'React', experience: '3 Years' },
      { name: 'MS SQL Server', experience: '4 Years' },
      { name: 'Microsoft Azure', experience: '3+ Years' }
    ],
    introductionText: 'I am writing to express my interest in the Full Stack .NET Developer position. I have over 4+ years of professional experience in ASP.NET Core, C#, Angular, SQL Server, and Microsoft Azure. I believe my technical expertise and hands-on experience make me a strong fit for this role.',
    closingText: 'I have attached my updated resume for your review. I look forward to hearing from you. Thank you for your time and consideration.'
  };

  // Skill editing helpers
  newSkillName = '';
  newSkillExp = '';

  // SMTP Settings
  settings: SmtpSettings = {
    host: 'smtp.gmail.com',
    port: 587,
    senderEmail: 'pnilima2909@gmail.com',
    senderName: 'Nilima Patil',
    password: '',
    enableSsl: true
  };
  selectedProvider = 'gmail';
  showPassword = false;
  isTestingSmtp = false;
  smtpTestResult: SmtpTestResponse | null = null;
  settingsSavedMsg = '';

  // Templates
  templates: EmailTemplate[] = [];
  selectedTemplateId = 'modern';
  editingCustomTemplateId: string | null = null;
  customTemplateName = '';
  customTemplateDescription = '';
  customTemplateSubject = 'Application for...';
  customTemplateHtml = '{{Salutation}}\n\n{{IntroductionText}}\n\nTechnical Skills:\n{{TechnicalSkillsList}}\n\n{{ClosingText}}\n\nRegards,\n{{Name}}\n{{Email}} | {{ContactNumber}}';

  // Resume parsing state
  isParsingResume = false;
  resumeAlert: { type: 'success' | 'error'; message: string } | null = null;

  // Single / Multi-To Send state (sends separately to each recipient)
  toRecipients: { email: string; name: string; company: string }[] = [
    { email: '', name: '', company: '' }
  ];
  singleCc = '';
  singleBcc = '';
  singleSubject = 'Application for Full Stack .NET Developer - Nilima Patil';
  singleAttachments: File[] = [];
  isSendingSingle = false;
  isSchedulingSingle = false;
  singleSendAlert: { type: 'success' | 'error'; message: string } | null = null;
  singleValidationMessage = '';

  // Bulk Excel Campaign state
  excelRecipients: ExcelRecipient[] = [];
  excelSearchQuery = '';
  bulkSubjectTemplate = 'Application for Full Stack .NET Developer - Nilima Patil';
  bulkCc = '';
  bulkBcc = '';
  bulkAttachments: File[] = [];
  isParsingExcel = false;
  isSendingBulk = false;
  isSchedulingBulk = false;
  bulkValidationMessage = '';
  bulkProgressText = '';
  bulkProgressPercent = 0;
  bulkSummary: BulkSendStatus | null = null;

  scheduleLocalDateTime = '';
  scheduledEmails: ScheduledEmailJob[] = [];
  isLoadingScheduledEmails = false;

  // Preview Modal state
  showPreviewModal = false;
  previewTitle = '';
  previewSubject = '';
  previewHtml: SafeHtml = '';
  isLoadingPreview = false;

  // Global alert
  notification: { type: 'success' | 'error' | 'info'; message: string } | null = null;

  constructor(
    private api: EmailApiService,
    private sanitizer: DomSanitizer
  ) {}

  ngOnInit(): void {
    this.theme = localStorage.getItem('mailflow-theme') === 'dark' ? 'dark' : 'light';
    document.documentElement.setAttribute('data-theme', this.theme);
    this.loadSettings();
    this.loadTemplates();
    this.loadScheduledEmails();
  }

  get minScheduleDateTime(): string {
    const minimum = new Date(Date.now() + 60_000);
    const localDate = new Date(minimum.getTime() - minimum.getTimezoneOffset() * 60_000);
    return localDate.toISOString().slice(0, 16);
  }

  loadScheduledEmails(): void {
    this.isLoadingScheduledEmails = true;
    this.api.getScheduledEmails().subscribe({
      next: (jobs) => {
        this.scheduledEmails = jobs;
        this.isLoadingScheduledEmails = false;
      },
      error: (err) => {
        this.isLoadingScheduledEmails = false;
        this.notification = {
          type: 'error',
          message: err.error?.error || 'Could not load scheduled emails.'
        };
      }
    });
  }

  openScheduledEmails(): void {
    this.activeTab = 'scheduled';
    this.loadScheduledEmails();
  }

  cancelScheduledEmail(job: ScheduledEmailJob): void {
    if (job.status !== 'Pending' || !confirm('Cancel this scheduled email?')) return;

    this.api.cancelScheduledEmail(job.id).subscribe({
      next: () => {
        this.notification = { type: 'success', message: 'Scheduled email cancelled.' };
        this.loadScheduledEmails();
      },
      error: (err) => {
        this.notification = {
          type: 'error',
          message: err.error?.error || 'Could not cancel this scheduled email.'
        };
      }
    });
  }

  private getScheduledAtIso(): string | null {
    if (!this.scheduleLocalDateTime) return null;
    const scheduledAt = new Date(this.scheduleLocalDateTime);
    return Number.isNaN(scheduledAt.getTime()) || scheduledAt.getTime() <= Date.now()
      ? null
      : scheduledAt.toISOString();
  }

  toggleTheme(): void {
    this.theme = this.theme === 'light' ? 'dark' : 'light';
    document.documentElement.setAttribute('data-theme', this.theme);
    localStorage.setItem('mailflow-theme', this.theme);
  }

  loadSettings(): void {
    this.api.getSettings().subscribe({
      next: (res) => {
        if (res) {
          this.settings = res;
          this.detectProviderFromHost(res.host);
        }
      },
      error: (err) => {
        console.warn('Could not load settings from backend. Using local defaults.', err);
      }
    });
  }

  loadTemplates(): void {
    this.api.getTemplates().subscribe({
      next: (res) => {
        this.templates = res;
        if (res.length > 0) {
          const modern = res.find(t => t.id === 'modern');
          this.selectedTemplateId = modern ? modern.id : res[0].id;
          this.updateSubjectFromTemplate();
        }
      },
      error: (err) => {
        console.error('Failed to load templates', err);
      }
    });
  }

  convertEmailContentToHtml(content: string): string {
    const value = content.trim();
    const looksLikeHtml = /<(?:p|br|div|h[1-6]|table|ul|ol|li|strong|b|em|i|span)\b[^>]*>/i.test(value);
    if (looksLikeHtml) return value;

    const escapeHtml = (text: string) =>
      text
        .replace(/&/g, '&amp;')
        .replace(/</g, '&lt;')
        .replace(/>/g, '&gt;')
        .replace(/"/g, '&quot;')
        .replace(/'/g, '&#039;');

    return value
      .split(/\n\s*\n/)
      .map(paragraph => `<p>${escapeHtml(paragraph).replace(/\n/g, '<br>')}</p>`)
      .join('\n');
  }

  convertEmailHtmlToPlainText(html: string): string {
    const parsed = new DOMParser().parseFromString(html, 'text/html');
    parsed.querySelectorAll('script, style').forEach(element => element.remove());
    parsed.querySelectorAll('br').forEach(element => element.replaceWith('\n'));
    parsed.querySelectorAll('p, div, li, h1, h2, h3, h4, h5, h6').forEach(element => element.append('\n'));

    return (parsed.body.textContent ?? '')
      .replace(/\u00a0/g, ' ')
      .replace(/[ \t]*\n[ \t]*/g, '\n')
      .replace(/\n{3,}/g, '\n\n')
      .trim();
  }

  saveCustomTemplate(): void {
    if (!this.customTemplateName.trim() || !this.customTemplateHtml.trim()) {
      alert('Template name and email content are required.');
      return;
    }

    const htmlBody = this.convertEmailContentToHtml(this.customTemplateHtml);
    const editingTemplateId = this.editingCustomTemplateId;
    const request = {
      name: this.customTemplateName.trim(),
      description: this.customTemplateDescription.trim() || 'My custom email template',
      defaultSubject: this.customTemplateSubject.trim() || 'Application for...',
      htmlBody
    };
    const saveRequest = editingTemplateId
      ? this.api.updateTemplate(editingTemplateId, request)
      : this.api.addTemplate(request);

    saveRequest.subscribe({
      next: (template) => {
        if (editingTemplateId) {
          this.templates = this.templates.map(existing => existing.id === template.id ? template : existing);
          if (this.selectedTemplateId === template.id) this.updateSubjectFromTemplate();
          this.notification = { type: 'success', message: `Custom template "${template.name}" updated.` };
          this.cancelCustomTemplateEdit();
        } else {
          this.templates = [...this.templates, template];
          this.selectedTemplateId = template.id;
          this.updateSubjectFromTemplate();
          this.notification = { type: 'success', message: `Custom template "${template.name}" saved.` };
          this.customTemplateName = '';
          this.customTemplateDescription = '';
        }
      },
      error: (err) => {
        this.notification = {
          type: 'error',
          message: err.error?.error || `Could not ${editingTemplateId ? 'update' : 'save'} the custom template.`
        };
      }
    });
  }

  editCustomTemplate(template: EmailTemplate): void {
    if (!template.id.startsWith('custom-')) return;

    this.editingCustomTemplateId = template.id;
    this.customTemplateName = template.name;
    this.customTemplateDescription = template.description;
    this.customTemplateSubject = template.defaultSubject;
    this.customTemplateHtml = this.convertEmailHtmlToPlainText(template.htmlBody);
  }

  cancelCustomTemplateEdit(): void {
    this.editingCustomTemplateId = null;
    this.customTemplateName = '';
    this.customTemplateDescription = '';
    this.customTemplateSubject = 'Application for...';
    this.customTemplateHtml = '{{Salutation}}\n\n{{IntroductionText}}\n\nTechnical Skills:\n{{TechnicalSkillsList}}\n\n{{ClosingText}}\n\nRegards,\n{{Name}}\n{{Email}} | {{ContactNumber}}';
  }

  deleteCustomTemplate(template: EmailTemplate): void {
    if (!template.id.startsWith('custom-')) return;
    if (!confirm(`Delete custom template "${template.name}"?`)) return;

    this.api.deleteTemplate(template.id).subscribe({
      next: () => {
        this.templates = this.templates.filter(t => t.id !== template.id);
        if (this.editingCustomTemplateId === template.id) this.cancelCustomTemplateEdit();
        if (this.selectedTemplateId === template.id) {
          this.selectedTemplateId = this.templates.find(t => t.id === 'modern')?.id || this.templates[0]?.id || '';
          this.updateSubjectFromTemplate();
        }
        this.notification = { type: 'success', message: `Custom template "${template.name}" deleted.` };
      },
      error: () => {
        this.notification = { type: 'error', message: 'Could not delete the custom template.' };
      }
    });
  }

  onTemplateChange(): void {
    this.singleValidationMessage = '';
    this.bulkValidationMessage = '';
    this.updateSubjectFromTemplate();
  }

  updateSubjectFromTemplate(): void {
    const tpl = this.templates.find(t => t.id === this.selectedTemplateId);
    if (tpl) {
      let subj = tpl.defaultSubject || 'Application for...';
      this.singleSubject = subj.replace('{{TargetRole}}', this.profile.targetRole)
                               .replace('{{Name}}', this.profile.name)
                               .replace('{{TotalExperience}}', this.profile.totalExperience);
      this.bulkSubjectTemplate = subj;
    }
  }

  // Provider Presets
  onProviderChange(): void {
    if (this.selectedProvider === 'gmail') {
      this.settings.host = 'smtp.gmail.com';
      this.settings.port = 587;
      this.settings.enableSsl = true;
    } else if (this.selectedProvider === 'outlook') {
      this.settings.host = 'smtp.office365.com';
      this.settings.port = 587;
      this.settings.enableSsl = true;
    } else if (this.selectedProvider === 'yahoo') {
      this.settings.host = 'smtp.mail.yahoo.com';
      this.settings.port = 465;
      this.settings.enableSsl = true;
    }
  }

  detectProviderFromHost(host: string): void {
    if (!host) return;
    if (host.includes('gmail')) this.selectedProvider = 'gmail';
    else if (host.includes('office365') || host.includes('live')) this.selectedProvider = 'outlook';
    else if (host.includes('yahoo')) this.selectedProvider = 'yahoo';
    else this.selectedProvider = 'custom';
  }

  private validateSmtpSettings(): boolean {
    this.smtpTestResult = null;
    if (!this.isValidEmail(this.settings.senderEmail)) {
      this.smtpTestResult = { success: false, message: 'Enter a valid From Email Address.' };
    } else if (!this.settings.host.trim()) {
      this.smtpTestResult = { success: false, message: 'SMTP Server Host is required.' };
    } else if (!Number.isInteger(this.settings.port) || this.settings.port < 1 || this.settings.port > 65535) {
      this.smtpTestResult = { success: false, message: 'Enter a valid SMTP port between 1 and 65535.' };
    } else if (!this.settings.password?.trim()) {
      this.smtpTestResult = { success: false, message: 'Password / App Password / API Key is required.' };
    }

    return this.smtpTestResult === null;
  }

  testSmtpConnection(): void {
    if (!this.validateSmtpSettings()) return;
    this.isTestingSmtp = true;
    this.api.testSmtp(this.settings).subscribe({
      next: (res) => {
        this.isTestingSmtp = false;
        this.smtpTestResult = res;
      },
      error: (err) => {
        this.isTestingSmtp = false;
        this.smtpTestResult = {
          success: false,
          message: 'Error connecting to backend API: ' + (err.error?.message || err.message)
        };
      }
    });
  }

  saveSettings(): void {
    if (!this.validateSmtpSettings()) return;
    this.api.saveSettings(this.settings).subscribe({
      next: () => {
        this.smtpTestResult = null;
        this.settingsSavedMsg = 'Settings saved successfully!';
        setTimeout(() => this.settingsSavedMsg = '', 3500);
      },
      error: (err) => {
        alert('Failed to save settings: ' + err.message);
      }
    });
  }

  // Skills manipulation
  addSkill(): void {
    if (this.newSkillName.trim()) {
      this.profile.technicalSkills.push({
        name: this.newSkillName.trim(),
        experience: this.newSkillExp.trim() || '1 Year'
      });
      this.newSkillName = '';
      this.newSkillExp = '';
    }
  }

  removeSkill(index: number): void {
    this.profile.technicalSkills.splice(index, 1);
  }

  // Resume Parsing Handlers
  onProfileResumeSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (input.files && input.files.length > 0) {
      const file = input.files[0];
      this.parseResumeFile(file, true);
    }
  }

  parseResumeFile(file: File, addToAttachments: boolean = false): void {
    this.isParsingResume = true;
    this.resumeAlert = null;

    this.api.parseResume(file).subscribe({
      next: (parsed) => {
        this.isParsingResume = false;
        const hasExtractedData = Boolean(
          parsed.name ||
          parsed.contactNumber ||
          parsed.email ||
          parsed.targetRole ||
          parsed.totalExperience ||
          parsed.relevantExperience ||
          parsed.technicalSkills?.length ||
          parsed.introductionText
        );

        if (!hasExtractedData) {
          this.resumeAlert = {
            type: 'error',
            message: `Readable text was found in "${file.name}", but no profile details could be identified. Please check the file or enter the details manually.`
          };
          return;
        }

        // Replace prior resume-derived values so details from an older resume cannot remain.
        this.profile.name = parsed.name || '';
        this.profile.contactNumber = parsed.contactNumber || '';
        this.profile.email = parsed.email || '';
        this.profile.targetRole = parsed.targetRole || '';
        this.profile.totalExperience = parsed.totalExperience || '';
        this.profile.relevantExperience = parsed.relevantExperience || '';
        this.profile.technicalSkills = parsed.technicalSkills || [];
        this.profile.introductionText = parsed.introductionText || '';

        // Optionally add to attachments
        if (addToAttachments) {
          const exists = this.singleAttachments.some(a => a.name === file.name);
          if (!exists) {
            this.singleAttachments.push(file);
          }
        }

        this.updateSubjectFromTemplate();
        const missing = [
          !parsed.name && 'name',
          !parsed.email && 'email',
          !parsed.contactNumber && 'phone number',
          !parsed.targetRole && 'target role',
          !parsed.totalExperience && 'experience'
        ].filter((field): field is string => Boolean(field));
        this.resumeAlert = {
          type: 'success',
          message: `Profile updated from "${file.name}".${missing.length ? ` Please verify or enter missing details: ${missing.join(', ')}.` : ' Please review the extracted details before sending.'}`
        };
      },
      error: (err) => {
        this.isParsingResume = false;
        this.resumeAlert = {
          type: 'error',
          message: 'Could not parse resume: ' + (err.error?.error || err.message)
        };
      }
    });
  }

  // Single Send Attachment Handlers
  onSingleFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (input.files) {
      for (let i = 0; i < input.files.length; i++) {
        const file = input.files[i];
        this.singleAttachments.push(file);
        
        // Auto parse if filename looks like a resume and user hasn't modified profile much
        const lower = file.name.toLowerCase();
        if ((lower.includes('resume') || lower.includes('cv') || lower.endsWith('.docx') || lower.endsWith('.pdf')) && i === 0) {
          this.parseResumeFile(file, false);
        }
      }
    }
  }

  removeSingleAttachment(index: number): void {
    this.singleAttachments.splice(index, 1);
  }

  // Multi-To Recipient Handlers
  addToRecipient(): void {
    this.toRecipients.push({ email: '', name: '', company: '' });
  }

  removeToRecipient(index: number): void {
    if (this.toRecipients.length > 1) {
      this.toRecipients.splice(index, 1);
    }
  }

  get validToRecipients(): { email: string; name: string; company: string }[] {
    return this.toRecipients.filter(r => this.isValidEmail(r.email));
  }

  private isValidEmail(email: string): boolean {
    return /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email.trim());
  }

  private validateSingleRequiredFields(): boolean {
    this.singleValidationMessage = '';

    if (!this.validToRecipients.length) {
      this.singleValidationMessage = 'Enter at least one valid To Email ID.';
    } else if (this.toRecipients.some(recipient =>
      recipient.email.trim() && !this.isValidEmail(recipient.email)
    )) {
      this.singleValidationMessage = 'Check the recipient email address format.';
    } else if (!this.singleSubject.trim()) {
      this.singleValidationMessage = 'Email Subject is required.';
    } else if (!this.selectedTemplateId) {
      this.singleValidationMessage = 'Select an email template.';
    }

    return !this.singleValidationMessage;
  }

  private validateBulkRequiredFields(): boolean {
    this.bulkValidationMessage = '';
    const selected = this.excelRecipients.filter(recipient => recipient.selected);

    if (selected.length === 0) {
      this.bulkValidationMessage = 'Select at least one recipient.';
    } else if (selected.some(recipient => !this.isValidEmail(recipient.email))) {
      this.bulkValidationMessage = 'One or more selected recipients have an invalid email address.';
    } else if (!this.bulkSubjectTemplate.trim()) {
      this.bulkValidationMessage = 'Subject Template is required.';
    } else if (!this.selectedTemplateId) {
      this.bulkValidationMessage = 'Select an email template.';
    }

    return !this.bulkValidationMessage;
  }

  // Preview Modal
  openPreviewModal(templateId?: string): void {
    const tId = templateId || this.selectedTemplateId;
    this.isLoadingPreview = true;
    this.showPreviewModal = true;
    const tpl = this.templates.find(t => t.id === tId);
    this.previewTitle = tpl ? tpl.name : 'Email Preview';
    const firstRecipient = this.toRecipients[0];

    this.api.previewTemplate({
      templateId: tId,
      profile: this.profile,
      recipientName: firstRecipient?.name || '',
      recipientCompany: firstRecipient?.company || 'Your Organization',
      subjectTemplate: this.singleSubject
    }).subscribe({
      next: (res) => {
        this.isLoadingPreview = false;
        this.previewSubject = res.subject;
        this.previewHtml = this.sanitizer.bypassSecurityTrustHtml(res.htmlBody);
      },
      error: (err) => {
        this.isLoadingPreview = false;
        this.previewHtml = this.sanitizer.bypassSecurityTrustHtml(
          `<div style="color:red; padding:20px;">Failed to render preview: ${err.message}</div>`
        );
      }
    });
  }

  closePreviewModal(): void {
    this.showPreviewModal = false;
    this.previewHtml = '';
  }

  private buildSingleSendFormData(): FormData {
    const valid = this.validToRecipients;
    const formData = new FormData();
    formData.append('recipientsJson', JSON.stringify(valid));
    formData.append('toEmail', valid[0].email);
    formData.append('recipientName', valid[0].name || '');
    formData.append('recipientCompany', valid[0].company || '');
    formData.append('cc', this.singleCc || '');
    formData.append('bcc', this.singleBcc || '');
    formData.append('subject', this.singleSubject);
    formData.append('templateId', this.selectedTemplateId);
    formData.append('profileJson', JSON.stringify(this.profile));
    for (const file of this.singleAttachments) {
      formData.append('attachments', file, file.name);
    }
    return formData;
  }

  scheduleSingleEmail(): void {
    if (!this.validateSingleRequiredFields()) return;

    const scheduledAt = this.getScheduledAtIso();
    if (!scheduledAt) {
      this.singleValidationMessage = 'Choose a future date and time for the email.';
      return;
    }

    const formData = this.buildSingleSendFormData();
    formData.append('scheduledAt', scheduledAt);
    this.isSchedulingSingle = true;
    this.singleSendAlert = null;
    this.api.scheduleSingleEmail(formData).subscribe({
      next: (job) => {
        this.isSchedulingSingle = false;
        this.scheduleLocalDateTime = '';
        this.singleSendAlert = {
          type: 'success',
          message: `${job.messages.length} email${job.messages.length === 1 ? '' : 's'} scheduled for ${new Date(job.scheduledAtUtc).toLocaleString()}.`
        };
        this.activeTab = 'scheduled';
        this.loadScheduledEmails();
      },
      error: (err) => {
        this.isSchedulingSingle = false;
        this.singleSendAlert = {
          type: 'error',
          message: err.error?.error || err.message || 'Could not schedule email.'
        };
      }
    });
  }

  // Send Email (Single or Multiple Separate Individual Emails)
  sendSingleEmail(): void {
    if (!this.validateSingleRequiredFields()) return;
    const valid = this.validToRecipients;

    this.isSendingSingle = true;
    this.singleSendAlert = null;

    const formData = this.buildSingleSendFormData();
    this.api.sendSingleEmail(formData).subscribe({
      next: (res) => {
        this.isSendingSingle = false;
        if (res.success) {
          this.singleSendAlert = {
            type: 'success',
            message: valid.length > 1
              ? res.message
              : `Email successfully dispatched to ${valid[0].email}! (Message ID: ${res.messageId || 'OK'})`
          };
        } else {
          this.singleSendAlert = {
            type: 'error',
            message: res.message
          };
        }
      },
      error: (err) => {
        this.isSendingSingle = false;
        this.singleSendAlert = {
          type: 'error',
          message: 'Error sending email: ' + (err.error?.message || err.message)
        };
      }
    });
  }

  // Bulk Excel Campaign Handlers
  onExcelFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (input.files && input.files.length > 0) {
      const file = input.files[0];
      this.isParsingExcel = true;
      this.api.parseExcel(file).subscribe({
        next: (res) => {
          this.isParsingExcel = false;
          this.excelRecipients = res.map(r => ({ ...r, selected: true, status: 'Ready' }));
        },
        error: (err) => {
          this.isParsingExcel = false;
          alert('Failed to parse file: ' + (err.error?.error || err.message));
        }
      });
    }
  }

  downloadSampleCsv(): void {
    this.api.downloadSampleCsv().subscribe({
      next: (blob) => {
        const url = window.URL.createObjectURL(blob);
        const a = document.createElement('a');
        a.href = url;
        a.download = 'sample_hr_recipients.csv';
        a.click();
        window.URL.revokeObjectURL(url);
      },
      error: (err) => {
        alert('Could not download sample template: ' + err.message);
      }
    });
  }

  onBulkFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (input.files) {
      for (let i = 0; i < input.files.length; i++) {
        this.bulkAttachments.push(input.files[i]);
      }
    }
  }

  removeBulkAttachment(index: number): void {
    this.bulkAttachments.splice(index, 1);
  }

  toggleSelectAll(event: Event): void {
    const checked = (event.target as HTMLInputElement).checked;
    this.excelRecipients.forEach(r => r.selected = checked);
  }

  get filteredRecipients(): ExcelRecipient[] {
    if (!this.excelSearchQuery.trim()) return this.excelRecipients;
    const q = this.excelSearchQuery.toLowerCase();
    return this.excelRecipients.filter(r =>
      r.email.toLowerCase().includes(q) ||
      r.name.toLowerCase().includes(q) ||
      r.company.toLowerCase().includes(q) ||
      r.role.toLowerCase().includes(q)
    );
  }

  get selectedRecipientsCount(): number {
    return this.excelRecipients.filter(r => r.selected).length;
  }

  private buildBulkFormData(recipients: ExcelRecipient[]): FormData {
    const formData = new FormData();
    formData.append('recipientsJson', JSON.stringify(recipients));
    formData.append('subjectTemplate', this.bulkSubjectTemplate);
    formData.append('templateId', this.selectedTemplateId);
    formData.append('profileJson', JSON.stringify(this.profile));
    formData.append('cc', this.bulkCc || '');
    formData.append('bcc', this.bulkBcc || '');
    for (const file of this.bulkAttachments) {
      formData.append('attachments', file, file.name);
    }
    return formData;
  }

  scheduleBulkCampaign(): void {
    if (!this.validateBulkRequiredFields()) return;
    const selected = this.excelRecipients.filter(recipient => recipient.selected);

    const scheduledAt = this.getScheduledAtIso();
    if (!scheduledAt) {
      this.bulkValidationMessage = 'Choose a future date and time for the campaign.';
      return;
    }

    if (!confirm(`Schedule separate emails for ${selected.length} recipients?`)) return;

    const formData = this.buildBulkFormData(selected);
    formData.append('scheduledAt', scheduledAt);
    this.isSchedulingBulk = true;
    this.api.scheduleBulkEmails(formData).subscribe({
      next: (job) => {
        this.isSchedulingBulk = false;
        this.scheduleLocalDateTime = '';
        selected.forEach(recipient => recipient.status = 'Scheduled');
        this.notification = {
          type: 'success',
          message: `${job.messages.length} emails scheduled for ${new Date(job.scheduledAtUtc).toLocaleString()}.`
        };
        this.activeTab = 'scheduled';
        this.loadScheduledEmails();
      },
      error: (err) => {
        this.isSchedulingBulk = false;
        this.notification = {
          type: 'error',
          message: err.error?.error || err.message || 'Could not schedule campaign.'
        };
      }
    });
  }

  sendBulkCampaign(): void {
    if (!this.validateBulkRequiredFields()) return;
    const selected = this.excelRecipients.filter(r => r.selected);

    if (!confirm(`Are you sure you want to send emails to all ${selected.length} selected recipients?`)) {
      return;
    }

    this.isSendingBulk = true;
    this.bulkProgressText = `Sending emails to ${selected.length} recipients...`;
    this.bulkSummary = null;

    // Mark status in UI
    selected.forEach(r => r.status = 'Sending');

    const formData = this.buildBulkFormData(selected);
    let receivedSummary = false;
    const failPendingRecipients = (message: string): void => {
      selected.forEach(r => {
        if (r.status === 'Sending') {
          r.status = 'Failed';
          r.errorMessage = message;
        }
      });
    };

    this.api.sendBulkEmails(formData).subscribe({
      next: (event: BulkSendEvent) => {
        if (event.type === 'result') {
          const result = event.recipient;
          const match = this.excelRecipients.find(r =>
            r.status === 'Sending' &&
            r.email.toLowerCase() === result.email.toLowerCase()
          );
          if (match) {
            match.status = result.status;
            match.errorMessage = result.errorMessage;
          }
          return;
        }

        receivedSummary = true;
        this.bulkSummary = event.summary;
      },
      error: (err: unknown) => {
        this.isSendingBulk = false;
        const message = err instanceof Error ? err.message : String(err);
        failPendingRecipients(message);
        alert('Bulk send encountered an error: ' + message);
      },
      complete: () => {
        this.isSendingBulk = false;
        if (!receivedSummary) {
          const message = 'The server ended the send before reporting completion.';
          failPendingRecipients(message);
          alert(message);
        }
      }
    });
  }

  // ==========================================
  // ATS / ETS RESUME CHECKER & OPTIMIZER
  // ==========================================
  onAtsFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (input.files && input.files.length > 0) {
      this.atsFile = input.files[0];
      this.atsResult = null;
      this.atsImprovedResult = null;
      this.atsError = '';
      this.runAtsCheck();
    }
  }

  runAtsCheck(): void {
    if (!this.atsFile) {
      this.atsError = 'Please upload a resume file (.pdf, .docx, or .txt) first.';
      return;
    }

    this.isCheckingAts = true;
    this.atsError = '';
    this.atsImprovedResult = null;

    this.api.checkAts(this.atsFile, this.atsTargetRole, this.atsJobDescription).subscribe({
      next: (res) => {
        this.isCheckingAts = false;
        this.atsResult = res;
        this.atsSelectedKeywords = [...res.missingKeywords.slice(0, 6)];
        if (res.parsedProfile?.name) {
          this.atsLinkedIn = 'linkedin.com/in/' + res.parsedProfile.name.toLowerCase().replace(/\s+/g, '-');
        }
      },
      error: (err) => {
        this.isCheckingAts = false;
        this.atsError = err.error?.error || err.message || 'Failed to analyze resume.';
      }
    });
  }

  toggleAtsKeyword(kw: string): void {
    const idx = this.atsSelectedKeywords.indexOf(kw);
    if (idx >= 0) {
      this.atsSelectedKeywords.splice(idx, 1);
    } else {
      this.atsSelectedKeywords.push(kw);
    }
  }

  isKeywordSelected(kw: string): boolean {
    return this.atsSelectedKeywords.includes(kw);
  }

  private buildAtsImproveRequest(): AtsImproveRequest {
    const profileToUse = this.atsResult?.parsedProfile || this.profile;
    const appliedIds = this.atsResult?.suggestions
      .filter(s => s.selectedForFix)
      .map(s => s.id) || [];

    return {
      profile: profileToUse,
      targetRole: this.atsTargetRole || profileToUse.targetRole,
      jobDescription: this.atsJobDescription,
      keywordsToAdd: this.atsSelectedKeywords,
      appliedSuggestionIds: appliedIds,
      linkedInUrl: this.atsLinkedIn,
      location: this.atsLocation,
      education: this.atsEducation
    };
  }

  agreeAndImproveResume(): void {
    if (!this.atsResult) return;
    this.isImprovingAts = true;
    const req = this.buildAtsImproveRequest();

    this.api.improveAtsResume(req).subscribe({
      next: (res) => {
        this.isImprovingAts = false;
        this.atsImprovedResult = res;
        this.atsImprovedHtml = this.sanitizer.bypassSecurityTrustHtml(res.previewHtml);
      },
      error: (err) => {
        this.isImprovingAts = false;
        alert('Failed to generate improved resume: ' + (err.error?.error || err.message));
      }
    });
  }

  downloadImprovedWordDocx(): void {
    const req = this.buildAtsImproveRequest();
    this.api.downloadImprovedDocx(req).subscribe({
      next: (blob) => {
        const url = window.URL.createObjectURL(blob);
        const a = document.createElement('a');
        a.href = url;
        a.download = this.atsImprovedResult?.fileName || 'ATS_Optimized_Resume.docx';
        a.click();
        window.URL.revokeObjectURL(url);
      },
      error: (err) => {
        alert('Could not download DOCX: ' + err.message);
      }
    });
  }

  downloadImprovedTxt(): void {
    if (!this.atsImprovedResult) return;
    const blob = new Blob([this.atsImprovedResult.plainText], { type: 'text/plain;charset=utf-8' });
    const url = window.URL.createObjectURL(blob);
    const a = document.createElement('a');
    a.href = url;
    a.download = (this.atsImprovedResult.fileName || 'ATS_Optimized_Resume').replace('.docx', '.txt');
    a.click();
    window.URL.revokeObjectURL(url);
  }

  useImprovedResumeInMail(): void {
    if (!this.atsResult || !this.atsImprovedResult) return;
    // Update candidate profile with improved details
    const p = this.atsResult.parsedProfile;
    if (p) {
      this.profile = { ...this.profile, ...p };
    }
    for (const kw of this.atsSelectedKeywords) {
      if (!this.profile.technicalSkills.some(s => s.name.toLowerCase() === kw.toLowerCase())) {
        this.profile.technicalSkills.push({ name: kw, experience: this.profile.totalExperience || '2+ Years' });
      }
    }
    // Also attach the generated DOCX to Send Mail attachments
    const req = this.buildAtsImproveRequest();
    this.api.downloadImprovedDocx(req).subscribe({
      next: (blob) => {
        const fileName = this.atsImprovedResult?.fileName || 'ATS_Optimized_Resume.docx';
        const file = new File([blob], fileName, {
          type: 'application/vnd.openxmlformats-officedocument.wordprocessingml.document'
        });
        this.singleAttachments = [file, ...this.singleAttachments.filter(f => f.name !== fileName)];
        this.mainModule = 'send-mail';
        this.activeTab = 'single';
        this.updateSubjectFromTemplate();
      }
    });
  }

  formatFileSize(bytes: number): string {
    if (bytes < 1024) return bytes + ' B';
    else if (bytes < 1048576) return (bytes / 1024).toFixed(1) + ' KB';
    else return (bytes / 1048576).toFixed(1) + ' MB';
  }
}
