# MailFlow - Email Automation System (.NET & Angular)

A full-stack email automation application built with **ASP.NET Core Web API (.NET 9)** backend and **Angular 17+** frontend.

Designed specifically for job seekers and recruiters to personalize and dispatch job profile applications with resume attachments either individually or in bulk via Excel spreadsheets.

---

## 🌟 Key Features

### 1. SMTP & Email Credentials Settings
- **Provider Presets**: 1-click presets for **Gmail**, **Outlook / Office 365**, **Yahoo Mail**, and **Custom SMTP**.
- **Credentials Support**: Configure **From Email ID**, **Sender Display Name**, and **App Password / SMTP Key** (with password show/hide toggle).
- **Test Connection**: Instant SMTP connection validation button to verify host, port, SSL, and credentials before sending.
- **Persistent Storage**: Saved settings are stored in local JSON format so you don't need to retype credentials on reload.

### 2. Single Email Sender ("To Email ID")
- Enter target **To Email ID**, **Recipient Name**, **Company**, and **Subject**.
- Attach documents (e.g. **Resume PDF / DOCX**, Portfolio) with size and type detection.
- **Select from 3 Templates** with 1-click live HTML preview.
- **Send Profile** submit button with real-time feedback and message IDs.

### 3. Excel / CSV Bulk Email Campaign
- **Upload Excel (.xlsx) or CSV files**: Automatically detects and maps columns: `Email`, `Name`, `Company`, `Role`.
- **Download Sample CSV**: Built-in template file with pre-populated HR contacts (`sample_hr_recipients.csv`).
- **Interactive Recipient Grid**: Filter by company/name/email, select/deselect all, or pick specific recipients.
- **Bulk Attachments**: Attach your resume once, and it will be attached to each outgoing email.
- **Live Progress & Status**: Real-time sending progress indicator and row-by-row status (`Ready`, `Sending`, `Sent`, `Failed`).
- **Schedule Sending**: Schedule single emails or bulk campaigns for a future local date and time, review/cancel pending schedules, and retain the queue across backend restarts. The backend must be running to dispatch at the scheduled time; if it is stopped, due emails are sent after it starts again.

### 4. Automatic Resume Parser (⚡ Auto-Populate Profile)
- **Document Support**: Parses `.docx` (Word), `.pdf`, and `.txt` files.
- **Entity Extraction**: Automatically extracts:
  - **Full Name** & Headline
  - **Email ID** & **Contact Number**
  - **Target Role / Title**
  - **Total Experience** & **Relevant Experience**
  - **Technical Skills Matrix** with estimated years of experience
  - **Personalized Executive Introduction**
- **Two Easy Ways to Use**:
  1. Click **"⚡ Auto-Populate Profile from Resume"** inside the Candidate Profile panel.
  2. Or click **"⚡ Auto-fill Profile"** on any document attached in the Document Attachments list!

### 5. 11 Built-In Dynamic Email Templates
1. **1. Clean & Simple**: Text-focused standard layout with bullet points. Ideal for direct HR reach-out.
2. **2. Modern & Styled (Looks Good)**: Indigo gradient header, skill pill badges, a 2-column experience metrics grid, and document callout.
3. **3. Executive Monochrome (Black & White)**: High-contrast minimalist editorial layout with bold black borders and structured data tables.
4. **4. Dark Mode Developer (High-Tech)**: Sleek dark slate layout (`#0f172a`), cyan/emerald accents, terminal-style snapshot code box.
5. **5. Corporate Navy (Enterprise)**: Deep navy banner, formal corporate presentation, ideal for banks and enterprise consultancies.
6. **6. Creative Violet & Coral (Startup)**: Vibrant purple gradient header, modern rounded pills, upbeat tone for tech startups.
7. **7. Compact Recruiter Grid (10-Second TL;DR)**: High information density grid designed for fast-paced recruiters to grasp all metrics in 10 seconds.
8. **8. Two-Column Split (Sidebar Layout)**: Contact info and tech stats on the left sidebar, experience and message on the right.
9. **9. Formal Executive Letter (Classic)**: Traditional business cover letter format using elegant serif typography.
10. **10. Emerald & Mint (Growth Theme)**: Fresh forest green & mint accent layout symbolizing growth and engineering excellence.
11. **11. High-Impact Crimson & Charcoal**: Striking crimson header and slate cards designed to command attention and highlight key metrics.

### 6. Dynamic Profile Fields (Pre-Populated Sample Data)
All candidate values are dynamic and can be edited in real-time from the UI:
- **Name**: Nilima Patil
- **Contact Number**: +91 7020532909
- **Email ID**: pnilima2909@gmail.com
- **Target Role**: Full Stack .NET Developer
- **Total Experience**: 4+ Years
- **Relevant Experience**: 4 Years 5 Months
- **Technical Skills**: .NET Core (4.5 Yrs), ASP.NET MVC / Web API (4 Yrs), C# (4 Yrs), Angular (4 Yrs), React (3 Yrs), MS SQL Server (4 Yrs), Microsoft Azure (3+ Yrs) *(add/remove skills dynamically)*

---

## 🚀 Quick Start Guide

### Option 1: Run with `start.sh`
```bash
./start.sh
```
This starts both the .NET backend API on `http://localhost:5210` and the Angular frontend on `http://localhost:4200`.

### Option 2: Run Separately

#### 1. Backend (.NET Web API):
```bash
cd backend
dotnet run --urls "http://localhost:5210"
```

#### 2. Frontend (Angular):
```bash
cd frontend
npm start
```
Open your browser at `http://localhost:4200`.

---

## 🔑 Gmail App Password Setup (2 Minutes)
1. Go to your [Google Account Security](https://myaccount.google.com/security).
2. Ensure **2-Step Verification** is enabled.
3. Search for **App Passwords** (or navigate to `Security` &rarr; `2-Step Verification` &rarr; `App passwords`).
4. Enter an app name like `MailFlow` and click **Create**.
5. Copy the 16-character generated password and paste it into the **SMTP Settings** tab in MailFlow.
6. Click **Test SMTP Connection** &mdash; you are ready to send!

---

## 📁 Project Architecture
```
.
├── backend/                             # ASP.NET Core Web API (.NET 9)
│   ├── Controllers/
│   │   └── EmailController.cs          # REST endpoints (Settings, Send, Bulk, Excel, Templates)
│   ├── Models/
│   │   ├── CandidateProfile.cs         # Dynamic Profile & Skills models
│   │   ├── EmailRequests.cs            # Request/Response DTOs & Recipient status
│   │   ├── SmtpSettings.cs             # SMTP host, port, credentials
│   │   └── TemplateModel.cs            # Template definitions
│   ├── Services/
│   │   ├── EmailService.cs             # MailKit & MimeKit SMTP dispatcher
│   │   ├── ExcelService.cs             # OpenXML / CSV spreadsheet parser
│   │   ├── SettingsService.cs          # Persistent configuration manager
│   │   └── TemplateService.cs          # 3 Templates & dynamic token engine
│   └── Program.cs                      # Dependency Injection, CORS, OpenApi
│
├── frontend/                            # Angular 17+ Standalone Application
│   └── src/
│       ├── app/
│       │   ├── models/email.models.ts  # TypeScript interfaces
│       │   ├── services/email-api.service.ts # HTTP API Client
│       │   ├── app.component.ts        # Main orchestrator component
│       │   ├── app.component.html      # Responsive Tabbed UI
│       │   └── app.component.css       # Clean, modern design system
│       └── styles.css                  # Global variables & typography
│
├── sample_hr_recipients.csv             # Ready-to-use sample Excel/CSV contact list
└── start.sh                             # Single command starter script
```
