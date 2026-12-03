# 🏊 Recruitment CRM - Interactive Process Flowchart Server

A dedicated, standalone flowchart web application that renders the **Multi-Country Recruitment CRM Cross-Functional Swimlane Diagram** in real time with **Live Auto-Reload**.

---

## 🚀 How to Run

### Option 1: Using npm
```bash
cd flowchart
npm start
```

### Option 2: Using the Shell Script
```bash
cd flowchart
./start.sh
```

### Option 3: Direct Node Execution
```bash
node flowchart/server.js
```

Then open your browser at:
👉 **`http://localhost:4300`**

---

## ⚡ How Live Changes Work (Automatic Sync)

Aap do tarike se flowchart me changes kar sakte hain, aur dono me **automatic live update** hoga:

### 1. In-Browser Live Editor
* Browser me `http://localhost:4300` open karein.
* Top bar me **"✏️ Edit Workflow"** button par click karein.
* Left pane me code editor open hoga. Jaise hi aap kisi step ka naam, diamond decision, ya connector change karenge, diagram **real-time me right side par bina refresh kiye auto-update** ho jayega!
* **"💾 Save to File"** click karne par aapke changes automatically `workflow.mmd` file me save ho jayenge.

### 2. External File Edit (VS Code / Terminal)
* Apne VS Code me `flowchart/workflow.mmd` file open karke edit karein aur save karein (`Cmd + S`).
* Server built-in Server-Sent Events (SSE) ke through browser ko notify karega, aur browser me flowchart **automatically bina page refresh kiye update** ho jayega!

---

## 🛠️ Features Included

* **Swimlane Roles Styled like Moqups:**
  * 🟨 **Lane 1:** Agency Admin (Commercials & MSA)
  * 🟥 **Lane 2:** Corporate HR & Client (Hiring Authority)
  * 🟪 **Lane 3:** Recruiter & AI Engine (Sourcing & Matching)
  * 🟩 **Lane 4:** Candidate (Applicant & Talent)
* **Interactive Canvas:** Fluid Mouse Pan & Zoom in/out/reset.
* **1-Click Export:** Download as high-resolution PNG or vector SVG.
* **Preset Templates:** Quick toggle between Swimlane, Multi-Tenant Isolation, 6-Role Matrix, and 5-Factor Matching engine.

