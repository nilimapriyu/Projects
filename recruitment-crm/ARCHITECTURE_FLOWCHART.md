# 🏊 Multi-Country Recruitment CRM - Cross-Functional Process Flowchart (Swimlane Diagram)

> **Process Template Style:** Cross-Functional Swimlane Flowchart (as modeled in Moqups / BPMN 2.0 standards).  
> **Horizontal / Vertical Lanes:** Distinct functional lanes for each role with handoffs, decision diamonds, and feedback loops across the enterprise lifecycle.

---

## 🎨 Visual Swimlane Flowchart (Cross-Functional Workflow)

```mermaid
flowchart TD
    %% ==========================================
    %% SWIMLANE 1: AGENCY ADMIN & BD (Amber/Yellow)
    %% ==========================================
    subgraph LANE_ADMIN ["👔 LANE 1: AGENCY ADMIN / LEADERSHIP (Governance & Commercials)"]
        A_START(["([Start: Business Development / Lead])"]):::nodeStart
        A_CONTRACT["1. Negotiate Client MSA & Fee Terms\n(Fee %: 15-20%, 90-Day Guarantee, Currency)"]:::nodeAdmin
        A_DEC_CONTRACT{"MSA & Terms\nSigned?"}:::nodeDecision
        A_END_LOST(["([End: Deal Terminated])"]):::nodeEnd
        A_ONBOARD["2. Onboard Client Profile\n(Entity, GSTIN, Multi-Country Contacts)"]:::nodeAdmin
        A_ASSIGN["3. Review & Assign Job Requirement\nto Lead Recruiter"]:::nodeAdmin
        A_INV["4. Generate Placement Commission Invoice\n(e.g., 15% of CTC + Tax)"]:::nodeAdmin
        A_GUARANTEE{"90-Day Replacement\nGuarantee Elapsed?"}:::nodeDecision
        A_CLOSED(["([End: Placement Closed & Guarantee Met])"]):::nodeEnd
    end

    %% ==========================================
    %% SWIMLANE 2: CORPORATE HR & CLIENT (Rose/Pink)
    %% ==========================================
    subgraph LANE_CLIENT ["🏢 LANE 2: CORPORATE HR & CLIENT (Hiring Authority)"]
        C_JOB_DEF["5. Define Job Requisition\n(Min-Max Exp: 4-6 yrs, Budget, Openings: 5)"]:::nodeClient
        C_REVIEW_SUB["6. Review Masked Candidate Submission\n(Inspect 95% Match Score & Technical Skills)"]:::nodeClient
        C_DEC_SHORTLIST{"Profile Shortlisted\nfor Interview?"}:::nodeDecision
        C_REJECT_SUB["Send Profile Rejection Reason\n(Lack of Cloud Exp)"]:::nodeClient
        C_SCHEDULE["7. Schedule Client Interview Rounds\n(R1: Tech Architecture, R2: Leadership)"]:::nodeClient
        C_INTERVIEW["8. Conduct Technical Evaluation\n& Assess Candidate Depth"]:::nodeClient
        C_DEC_EVAL{"Interview Scorecard\nDecision?"}:::nodeDecision
        C_REJECT_INT["Submit Rejection Scorecard\n(Knowledge gap in distributed caching)"]:::nodeClient
        C_OFFER_APP["9. Approve Final Compensation\n& CTC Budget Allocation"]:::nodeClient
    end

    %% ==========================================
    %% SWIMLANE 3: RECRUITER & AI ENGINE (Violet/Purple)
    %% ==========================================
    subgraph LANE_RECRUITER ["🎯 LANE 3: RECRUITER & AI ENGINE (Sourcing & Pipeline)"]
        R_RECEIVE["10. Receive Assigned Job Requirement\n(Activate Sourcing Channels)"]:::nodeRecruiter
        R_SOURCE["11. Sourcing Campaign\n(LinkedIn, Referrals, Job Portals)"]:::nodeRecruiter
        R_PARSER["12. Async AI Resume Ingestion & Parsing\n(Prompt Injection Defense + E.164 Dedupe)"]:::nodeRecruiter
        R_MATCH["13. Execute Explainable 5-Factor Matching\n(Skills 50%, Exp 20%, Loc 10%, Notice 10%, Budget 10%)"]:::nodeRecruiter
        R_DEC_MATCH{"Match Score\n>= 75%?"}:::nodeDecision
        R_POOL["Keep in Talent Pool\nfor Future Matching"]:::nodeRecruiter
        R_MASK["14. Generate Masked Client CV\n(Hide Direct Email/Phone PII)"]:::nodeRecruiter
        R_COORD["15. Dispatch Calendar Invites\n& Candidate Prep Briefing"]:::nodeRecruiter
        R_OFFER_PREP["16. Formulate Official Offer Letter\n(Multi-Currency Normalization: INR / USD)"]:::nodeRecruiter
        R_BGV["17. Initiate Background Verification (BGV)\n(Employment, Criminal, Education Checks)"]:::nodeRecruiter
        R_DEC_BGV{"BGV Status\nVerified?"}:::nodeDecision
        R_BGV_FLAG["Flag Candidate Risk\n& Escalate to Client"]:::nodeRecruiter
    end

    %% ==========================================
    %% SWIMLANE 4: CANDIDATE (Emerald/Green)
    %% ==========================================
    subgraph LANE_CANDIDATE ["🎓 LANE 4: CANDIDATE (Applicant & Talent)"]
        K_CONSENT["18. Provide DPDP / GDPR Consent\n& Submit Application Profile"]:::nodeCandidate
        K_ATTEND["19. Attend Technical & Culture Interviews\n(Coding Assessment & Solution Design)"]:::nodeCandidate
        K_RECEIVE_OFFER["20. Review Job Offer Letter\n(CTC, Benefits, Role Responsibilities)"]:::nodeCandidate
        K_DEC_OFFER{"Accept Offer\nLetter?"}:::nodeDecision
        K_COUNTER["Request CTC / Notice Period Negotiation"]:::nodeCandidate
        K_SIGN["21. Sign Offer & Submit Verification Documents\n(Download Verified ATS Resume)"]:::nodeCandidate
        K_JOIN["22. Day 1 Joining & Company Onboarding"]:::nodeCandidate
    end

    %% ==========================================
    %% CROSS-LANE FLOW CONNECTORS (HANDOFFS)
    %% ==========================================
    
    %% Phase 1: Contract & Job Setup
    A_START --> A_CONTRACT
    A_CONTRACT --> A_DEC_CONTRACT
    A_DEC_CONTRACT -- No --> A_END_LOST
    A_DEC_CONTRACT -- Yes --> A_ONBOARD
    A_ONBOARD --> C_JOB_DEF
    C_JOB_DEF --> A_ASSIGN
    A_ASSIGN --> R_RECEIVE

    %% Phase 2: Sourcing & Matching
    R_RECEIVE --> R_SOURCE
    R_SOURCE --> K_CONSENT
    K_CONSENT --> R_PARSER
    R_PARSER --> R_MATCH
    R_MATCH --> R_DEC_MATCH
    R_DEC_MATCH -- No (<75%) --> R_POOL
    R_DEC_MATCH -- Yes (>=75%) --> R_MASK

    %% Phase 3: Client Submission & Screening
    R_MASK --> C_REVIEW_SUB
    C_REVIEW_SUB --> C_DEC_SHORTLIST
    C_DEC_SHORTLIST -- Rejected --> C_REJECT_SUB
    C_REJECT_SUB --> R_SOURCE
    C_DEC_SHORTLIST -- Shortlisted --> C_SCHEDULE
    C_SCHEDULE --> R_COORD
    R_COORD --> K_ATTEND
    K_ATTEND --> C_INTERVIEW
    C_INTERVIEW --> C_DEC_EVAL
    C_DEC_EVAL -- Rejected --> C_REJECT_INT
    C_REJECT_INT --> R_SOURCE
    C_DEC_EVAL -- Proceed to Offer --> C_OFFER_APP

    %% Phase 4: Offer & Negotiation
    C_OFFER_APP --> R_OFFER_PREP
    R_OFFER_PREP --> K_RECEIVE_OFFER
    K_RECEIVE_OFFER --> K_DEC_OFFER
    K_DEC_OFFER -- Counter-Offer --> K_COUNTER
    K_COUNTER --> R_OFFER_PREP
    K_DEC_OFFER -- Accepted --> K_SIGN
    K_SIGN --> R_BGV
    R_BGV --> R_DEC_BGV
    R_DEC_BGV -- Flagged / Failed --> R_BGV_FLAG
    R_DEC_BGV -- Clear --> K_JOIN

    %% Phase 5: Joining, Invoicing & Guarantee
    K_JOIN --> A_INV
    A_INV --> A_GUARANTEE
    A_GUARANTEE -- Early Replacement Needed --> R_SOURCE
    A_GUARANTEE -- 90 Days Completed --> A_CLOSED

    %% ==========================================
    %% VISUAL STYLING & COLOR CLASSES
    %% ==========================================
    classDef nodeStart fill:#1e293b,stroke:#e2e8f0,stroke-width:2px,color:#ffffff,font-weight:bold;
    classDef nodeEnd fill:#0f172a,stroke:#ef4444,stroke-width:2px,color:#f87171,font-weight:bold;
    classDef nodeDecision fill:#7c2d12,stroke:#f97316,stroke-width:2px,color:#ffedd5,font-weight:bold;
    classDef nodeAdmin fill:#451a03,stroke:#d97706,stroke-width:2px,color:#fef3c7;
    classDef nodeClient fill:#4c0519,stroke:#e11d48,stroke-width:2px,color:#ffe4e6;
    classDef nodeRecruiter fill:#2e1065,stroke:#8b5cf6,stroke-width:2px,color:#ede9fe;
    classDef nodeCandidate fill:#022c22,stroke:#10b981,stroke-width:2px,color:#d1fae5;
```

---

## 📊 Cross-Functional Lane Responsibility Matrix

| Lane / Role | Color Theme | Core Responsibilities | Key Inputs | Key Decisions | Key Outputs |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **Lane 1: Agency Admin** | 🟨 **Amber / Gold** | Commercial leadership, MSA contracts, billing terms, guarantee period monitoring. | Client inquiries, commercial rates, placement notifications. | **MSA Signed?**<br>**Guarantee Elapsed?** | Signed MSA, Onboarded Client, Commission Invoice, Guarantee Settlement. |
| **Lane 2: Corporate HR & Client** | 🟥 **Rose / Crimson** | Requisition definition, profile screening, conducting technical/culture interviews, hiring scorecards. | Vacancy budgets, masked CV submissions, candidate interview performance. | **Profile Shortlisted?**<br>**Scorecard Approved?** | Approved Job Spec, Interview Feedback, Offer Authorization. |
| **Lane 3: Recruiter & AI Engine** | 🟪 **Violet / Purple** | Multi-channel sourcing, AI resume parsing, 5-factor scoring, PII masking, BGV tracking. | Job requirements, raw resumes, applicant consent, scorecard outputs. | **Payload Malicious?**<br>**Match >= 75%?**<br>**BGV Clear?** | Candidate Match Card, Masked CV, Candidate Prep Brief, Formatted Offer Letter. |
| **Lane 4: Candidate** | 🟩 **Emerald / Green** | Consent authorization, attending interview rounds, reviewing CTC compensation, onboarding. | Job briefs, interview invites, formal offer letter. | **Accept Offer?**<br>**Request Counter?** | Signed Offer, Verified ATS Resume, BGV Verification Dossier, Day 1 Joining. |

---

## 🔄 Detailed Step-by-Step Flow Explanation

### Phase 1: Commercial Deal & Requisition Creation
1. **Agency Admin (Lane 1)** engages with the prospective client to define Master Service Agreement (MSA) terms:
   * **Fee Percentage:** 15.0% to 20.0% of annual CTC.
   * **Payment Terms:** 30 to 45 net days.
   * **Replacement Guarantee:** 60 to 90 calendar days.
2. If signed, **Corporate HR (Lane 2)** submits the formal Job Requisition into the portal (e.g., *Senior .NET Core Engineer, 4–6 yrs experience, 5 Openings, Budget: 20 LPA, Pune*).
3. **Agency Admin** assigns the requirement to the Lead Recruiter.

### Phase 2: Sourcing, Ingestion & 5-Factor Matching
4. **Recruiter (Lane 3)** launches sourcing campaigns across LinkedIn, Referrals, and Career Portals.
5. **Candidate (Lane 4)** provides GDPR / India DPDP consent and submits profile credentials.
6. **AI Parser** sanitizes against Prompt Injection payloads, deduplicates against existing records using E.164 phone numbers and hashed emails, and computes field-level confidence scores.
7. **Matching Engine** computes the explainable 5-factor fit score:
   $$\text{Total Score} = \text{Skills (50\%)} + \text{Exp (20\%)} + \text{Location (10\%)} + \text{Notice (10\%)} + \text{Budget (10\%)}$$
8. Candidates meeting or exceeding the 75% threshold (e.g. Rahul Verma at 95%) are marked as Shortlisted.

### Phase 3: Client Submission, Interviewing & Feedback Loop
9. **Recruiter (Lane 3)** generates a client-safe Masked CV (PII like phone/email hidden to protect agency business boundaries).
10. **Client (Lane 2)** inspects the profile in the Client Portal:
    * If rejected, the reason is logged and the candidate remains in the agency talent pool.
    * If shortlisted, Client schedules Round 1 (Technical Architecture Assessment).
11. **Candidate (Lane 4)** attends the Google Meet / In-person interview.
12. **Client (Lane 2)** fills the digital Interview Scorecard:
    * Technical Competence (1–5)
    * Communication & Leadership (1–5)
    * Recommendation: *Proceed to Next Round / Offer* or *Reject*.

### Phase 4: Offer, BGV & Placement Invoicing
13. Upon positive feedback, **Client (Lane 2)** approves the final compensation package.
14. **Recruiter (Lane 3)** normalizes the multi-currency offer (e.g., INR 18.00 LPA) and dispatches the official offer letter.
15. **Candidate (Lane 4)** reviews and accepts the offer, generating and downloading their verified ATS-friendly resume.
16. **Recruiter (Lane 3)** initiates Background Verification (BGV: Previous employment, criminal, and academic checks).
17. Upon clean BGV verification, the candidate joins on Day 1.
18. **Agency Admin (Lane 1)** issues the commercial placement invoice to the client company and tracks the 90-day replacement guarantee lifecycle.

---

## 🔒 Multi-Tenant Security Boundaries Across Lanes

```mermaid
flowchart LR
    subgraph CompanyA ["🏢 Company A: Apex Global Recruitment"]
        L1_A["Lane 1: Apex Admin"]
        L3_A["Lane 3: Apex Recruiters"]
        DATA_A[("Apex Database Records\n(Candidates, Jobs, Invoices)")]
    end

    subgraph CompanyB ["🔒 Company B: Vertex Search Partners"]
        L1_B["Lane 1: Vertex Admin"]
        L3_B["Lane 3: Vertex Recruiters"]
        DATA_B[("Vertex Database Records\n(Candidates, Jobs, Invoices)")]
    end

    subgraph SecurityBarrier ["🛡️ Multi-Tenant Isolation Barrier (EF Core & SQL Server RLS)"]
        BARRIER["Global Query Filter:\ne.OrganizationId == CurrentTenantId\nStrict Tenant Wall"]
    end

    L1_A & L3_A --> DATA_A
    L1_B & L3_B --> DATA_B

    DATA_A -.->|BLOCKED by Security Barrier| CompanyB
    DATA_B -.->|BLOCKED by Security Barrier| CompanyA
```
