import { Component, ElementRef, ViewChild, AfterViewChecked } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { CrmService } from '../../services/crm.service';
import { CopilotQueryResponse } from '../../models/crm.models';

interface ChatMessage {
  sender: 'user' | 'copilot';
  text: string;
  responsePayload?: CopilotQueryResponse;
  timestamp: Date;
}

@Component({
  selector: 'app-floating-copilot',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <!-- Floating Collapsed Trigger Button on Right Side -->
    <div
      class="floating-copilot-trigger"
      *ngIf="!isOpen"
      (click)="toggleOpen()"
      title="Open AI Recruiter Copilot">
      <div class="bot-badge">
        <span class="bot-icon">🤖</span>
        <span class="pulse-ring"></span>
      </div>
      <div class="trigger-label">
        <span class="title">AI Copilot</span>
        <span class="status">● Online</span>
      </div>
    </div>

    <!-- Small Floating Copilot Window on Right Side -->
    <div class="floating-copilot-window" *ngIf="isOpen" [class.is-minimized]="isMinimized">
      <!-- Window Header -->
      <div class="window-header">
        <div class="header-brand">
          <span class="brand-avatar">🤖</span>
          <div class="brand-info">
            <h4>Recruiter AI Copilot</h4>
            <span class="live-tag">● Live Database Reasoning</span>
          </div>
        </div>

        <div class="header-actions">
          <button class="win-btn" (click)="toggleMinimize()" title="Minimize / Expand">
            {{ isMinimized ? '▢' : '—' }}
          </button>
          <button class="win-btn win-close" (click)="toggleOpen()" title="Close Copilot">
            ✕
          </button>
        </div>
      </div>

      <!-- Quick Prompt Pills Bar (Visible when not minimized) -->
      <div class="quick-prompts-bar" *ngIf="!isMinimized">
        <button class="q-pill" (click)="askPrompt('Find top 5 .NET devs in Pune under 15 LPA with 15 days notice')">
          🔍 Top .NET in Pune (≤15d)
        </button>
        <button class="q-pill" (click)="askPrompt('Draft interview invitation email for candidate')">
          ✉️ Draft Invite Email
        </button>
        <button class="q-pill" (click)="askPrompt('Generate candidate summary bio for client presentation')">
          📄 Candidate Pitch Bio
        </button>
      </div>

      <!-- Messages Stream (Visible when not minimized) -->
      <div class="messages-stream" *ngIf="!isMinimized" #scrollStream>
        <div
          class="msg-row"
          *ngFor="let msg of messages"
          [class.msg-user]="msg.sender === 'user'">
          
          <div class="sender-avatar" *ngIf="msg.sender === 'copilot'">🤖</div>

          <div class="msg-bubble" [ngClass]="msg.sender === 'user' ? 'bubble-user' : 'bubble-copilot'">
            <p class="bubble-text">{{ msg.text }}</p>

            <!-- Embedded Candidate List if Search Intent -->
            <div class="embedded-candidates" *ngIf="msg.responsePayload?.candidates?.length">
              <div class="cand-mini-item" *ngFor="let c of msg.responsePayload?.candidates">
                <div class="c-top">
                  <strong>{{ c.candidateName }}</strong>
                  <span class="c-score">{{ c.totalScore }}% Match</span>
                </div>
                <div class="c-meta">
                  {{ c.experienceYears }} yrs exp • {{ c.locationCity }} • Notice: {{ c.noticePeriodDays }}d
                </div>
                <div class="c-why">{{ c.explainabilitySummary }}</div>
              </div>
            </div>

            <!-- Drafted Content Code Block -->
            <div class="drafted-block" *ngIf="msg.responsePayload?.draftedText">
              <div class="draft-head">
                <span>Drafted Content:</span>
                <button class="copy-btn" (click)="copyText(msg.responsePayload?.draftedText!)">Copy</button>
              </div>
              <pre>{{ msg.responsePayload?.draftedText }}</pre>
            </div>

            <span class="msg-time">{{ msg.timestamp | date:'shortTime' }}</span>
          </div>
        </div>

        <div class="thinking-loader" *ngIf="isThinking">
          <span class="thinking-dot"></span>
          <span>Copilot is querying recruitment knowledge graph...</span>
        </div>
      </div>

      <!-- Input Bar (Visible when not minimized) -->
      <div class="input-bar" *ngIf="!isMinimized">
        <input
          type="text"
          [(ngModel)]="userInput"
          (keydown.enter)="sendMessage()"
          placeholder="Ask Copilot: e.g. 'Find top candidates'..." />
        <button class="btn-send" [disabled]="!userInput.trim() || isThinking" (click)="sendMessage()">
          Send ↵
        </button>
      </div>
    </div>
  `,
  styles: [`
    /* Floating Collapsed Pill on Right Side */
    .floating-copilot-trigger {
      position: fixed;
      bottom: 28px;
      right: 28px;
      z-index: 999;
      display: flex;
      align-items: center;
      gap: 0.65rem;
      background: linear-gradient(135deg, #1e293b, #0f172a);
      border: 1.5px solid rgba(59, 130, 246, 0.5);
      border-radius: 36px;
      padding: 8px 18px 8px 10px;
      cursor: pointer;
      box-shadow: 0 10px 25px rgba(0, 0, 0, 0.4), 0 0 15px rgba(59, 130, 246, 0.25);
      transition: all 0.25s cubic-bezier(0.16, 1, 0.3, 1);

      &:hover {
        transform: translateY(-3px) scale(1.03);
        border-color: #3b82f6;
        box-shadow: 0 14px 30px rgba(0, 0, 0, 0.5), 0 0 20px rgba(59, 130, 246, 0.4);
      }
    }

    .bot-badge {
      position: relative;
      width: 38px;
      height: 38px;
      border-radius: 50%;
      background: linear-gradient(135deg, #3b82f6, #8b5cf6);
      display: flex;
      align-items: center;
      justify-content: center;
    }
    .bot-icon { font-size: 1.25rem; }

    .pulse-ring {
      position: absolute;
      top: -2px; left: -2px; right: -2px; bottom: -2px;
      border-radius: 50%;
      border: 2px solid #3b82f6;
      animation: pulseGlow 2s infinite;
      pointer-events: none;
    }

    @keyframes pulseGlow {
      0% { transform: scale(1); opacity: 0.8; }
      50% { transform: scale(1.15); opacity: 0; }
      100% { transform: scale(1); opacity: 0; }
    }

    .trigger-label {
      display: flex;
      flex-direction: column;
      line-height: 1.2;

      .title {
        font-size: 0.85rem;
        font-weight: 700;
        color: #f8fafc;
        letter-spacing: 0.3px;
      }
      .status {
        font-size: 0.675rem;
        font-weight: 600;
        color: #10b981;
      }
    }

    /* Small Floating Window on Right Side */
    .floating-copilot-window {
      position: fixed;
      bottom: 24px;
      right: 24px;
      width: 390px;
      height: 570px;
      max-height: 85vh;
      z-index: 1000;
      background: #111827;
      border: 1px solid rgba(59, 130, 246, 0.4);
      border-radius: 16px;
      box-shadow: 0 20px 45px rgba(0, 0, 0, 0.6), 0 0 25px rgba(59, 130, 246, 0.2);
      display: flex;
      flex-direction: column;
      overflow: hidden;
      animation: slideUp 0.25s cubic-bezier(0.16, 1, 0.3, 1);
      backdrop-filter: blur(12px);

      &.is-minimized {
        height: 60px !important;
      }

      @media (max-width: 480px) {
        width: calc(100vw - 32px);
        right: 16px;
        bottom: 16px;
      }
    }

    @keyframes slideUp {
      from { opacity: 0; transform: translateY(20px) scale(0.96); }
      to { opacity: 1; transform: translateY(0) scale(1); }
    }

    /* Window Header */
    .window-header {
      padding: 0.85rem 1rem;
      background: rgba(17, 24, 39, 0.95);
      border-bottom: 1px solid rgba(255, 255, 255, 0.08);
      display: flex;
      justify-content: space-between;
      align-items: center;
      flex-shrink: 0;
    }

    .header-brand {
      display: flex;
      align-items: center;
      gap: 0.65rem;

      .brand-avatar {
        font-size: 1.3rem;
        background: linear-gradient(135deg, #3b82f6, #8b5cf6);
        width: 32px;
        height: 32px;
        border-radius: 8px;
        display: flex;
        align-items: center;
        justify-content: center;
      }

      .brand-info h4 {
        margin: 0;
        font-size: 0.925rem;
        font-weight: 700;
        color: #f8fafc;
      }
      .live-tag {
        font-size: 0.675rem;
        font-weight: 600;
        color: #10b981;
      }
    }

    .header-actions {
      display: flex;
      gap: 0.35rem;

      .win-btn {
        background: rgba(255, 255, 255, 0.06);
        border: 1px solid rgba(255, 255, 255, 0.1);
        color: #94a3b8;
        width: 26px;
        height: 26px;
        border-radius: 6px;
        cursor: pointer;
        display: flex;
        align-items: center;
        justify-content: center;
        font-size: 0.8rem;
        transition: all 0.15s;

        &:hover {
          color: #f8fafc;
          background: rgba(255, 255, 255, 0.15);
        }
        &.win-close:hover {
          background: #ef4444;
          color: #fff;
          border-color: #ef4444;
        }
      }
    }

    /* Quick Prompts Bar */
    .quick-prompts-bar {
      padding: 0.5rem 0.75rem;
      background: rgba(15, 23, 42, 0.6);
      border-bottom: 1px solid rgba(255, 255, 255, 0.06);
      display: flex;
      gap: 0.4rem;
      overflow-x: auto;
      white-space: nowrap;
      flex-shrink: 0;

      &::-webkit-scrollbar { height: 3px; }
      &::-webkit-scrollbar-thumb { background: #374151; border-radius: 2px; }

      .q-pill {
        background: rgba(255, 255, 255, 0.05);
        border: 1px solid rgba(255, 255, 255, 0.1);
        color: #cbd5e1;
        padding: 0.2rem 0.55rem;
        border-radius: 12px;
        font-size: 0.675rem;
        font-weight: 500;
        cursor: pointer;
        transition: all 0.15s;
        flex-shrink: 0;

        &:hover {
          background: rgba(59, 130, 246, 0.2);
          border-color: #3b82f6;
          color: #60a5fa;
        }
      }
    }

    /* Messages Stream */
    .messages-stream {
      flex: 1;
      overflow-y: auto;
      padding: 0.85rem;
      display: flex;
      flex-direction: column;
      gap: 0.75rem;
      background: #0b1120;

      &::-webkit-scrollbar { width: 5px; }
      &::-webkit-scrollbar-thumb { background: #1e293b; border-radius: 4px; }
    }

    .msg-row {
      display: flex;
      gap: 0.5rem;
      align-items: flex-start;
      max-width: 90%;

      &.msg-user {
        align-self: flex-end;
        flex-direction: row-reverse;
      }
    }

    .sender-avatar {
      font-size: 1.1rem;
      margin-top: 2px;
    }

    .msg-bubble {
      padding: 0.6rem 0.85rem;
      border-radius: 12px;
      font-size: 0.8rem;
      line-height: 1.4;
      position: relative;
      word-break: break-word;

      .bubble-text {
        margin: 0;
      }

      &.bubble-user {
        background: linear-gradient(135deg, #2563eb, #1d4ed8);
        color: #ffffff;
        border-bottom-right-radius: 3px;
      }

      &.bubble-copilot {
        background: #1f2937;
        color: #f3f4f6;
        border: 1px solid rgba(255, 255, 255, 0.08);
        border-bottom-left-radius: 3px;
      }

      .msg-time {
        display: block;
        font-size: 0.6rem;
        opacity: 0.6;
        margin-top: 0.35rem;
        text-align: right;
      }
    }

    /* Embedded Candidate Mini-Card */
    .embedded-candidates {
      margin-top: 0.5rem;
      display: flex;
      flex-direction: column;
      gap: 0.4rem;
    }
    .cand-mini-item {
      background: #111827;
      border: 1px solid rgba(59, 130, 246, 0.3);
      padding: 0.4rem 0.6rem;
      border-radius: 6px;
      font-size: 0.725rem;

      .c-top {
        display: flex;
        justify-content: space-between;
        color: #f8fafc;
      }
      .c-score {
        color: #10b981;
        font-weight: 700;
        font-size: 0.675rem;
      }
      .c-meta {
        color: #94a3b8;
        font-size: 0.675rem;
        margin-top: 0.15rem;
      }
      .c-why {
        color: #38bdf8;
        font-size: 0.65rem;
        margin-top: 0.2rem;
      }
    }

    /* Drafted Block */
    .drafted-block {
      margin-top: 0.5rem;
      background: #0f172a;
      border: 1px solid rgba(255, 255, 255, 0.1);
      border-radius: 6px;
      overflow: hidden;

      .draft-head {
        display: flex;
        justify-content: space-between;
        align-items: center;
        padding: 0.3rem 0.6rem;
        background: rgba(255, 255, 255, 0.05);
        font-size: 0.675rem;
        font-weight: 600;
        color: #94a3b8;
      }
      .copy-btn {
        background: #3b82f6;
        border: none;
        color: #fff;
        padding: 0.15rem 0.45rem;
        border-radius: 3px;
        font-size: 0.65rem;
        cursor: pointer;
      }
      pre {
        margin: 0;
        padding: 0.5rem 0.6rem;
        font-family: inherit;
        font-size: 0.7rem;
        color: #e2e8f0;
        white-space: pre-wrap;
      }
    }

    .thinking-loader {
      display: flex;
      align-items: center;
      gap: 0.5rem;
      font-size: 0.725rem;
      color: #38bdf8;
      font-style: italic;
      padding: 0.25rem 0;
    }
    .thinking-dot {
      width: 6px;
      height: 6px;
      border-radius: 50%;
      background: #38bdf8;
      animation: pulseDot 1s infinite;
    }
    @keyframes pulseDot {
      0% { transform: scale(0.8); opacity: 0.5; }
      50% { transform: scale(1.4); opacity: 1; }
      100% { transform: scale(0.8); opacity: 0.5; }
    }

    /* Input Bar */
    .input-bar {
      padding: 0.65rem 0.75rem;
      background: #111827;
      border-top: 1px solid rgba(255, 255, 255, 0.08);
      display: flex;
      gap: 0.5rem;
      flex-shrink: 0;

      input {
        flex: 1;
        background: #1f2937;
        border: 1px solid rgba(255, 255, 255, 0.12);
        color: #f8fafc;
        padding: 0.4rem 0.75rem;
        border-radius: 8px;
        font-size: 0.8rem;
        outline: none;

        &:focus {
          border-color: #3b82f6;
        }
      }

      .btn-send {
        background: #3b82f6;
        border: none;
        color: #fff;
        font-weight: 700;
        font-size: 0.775rem;
        padding: 0.4rem 0.75rem;
        border-radius: 8px;
        cursor: pointer;
        transition: background 0.15s;

        &:hover:not(:disabled) {
          background: #2563eb;
        }
        &:disabled {
          opacity: 0.5;
          cursor: not-allowed;
        }
      }
    }
  `]
})
export class FloatingCopilotComponent implements AfterViewChecked {
  @ViewChild('scrollStream') private scrollStream?: ElementRef;

  public isOpen: boolean = false;
  public isMinimized: boolean = false;
  public userInput: string = '';
  public isThinking: boolean = false;

  public messages: ChatMessage[] = [
    {
      sender: 'copilot',
      text: "👋 Hi! I'm your AI Recruiter Copilot. Ask me queries like: 'Find top 5 .NET devs in Pune under 15 LPA', 'Draft client submission email', or 'Generate candidate summary bio'.",
      timestamp: new Date()
    }
  ];

  constructor(private crmService: CrmService) {}

  ngAfterViewChecked(): void {
    if (this.isOpen && !this.isMinimized) {
      this.scrollToBottom();
    }
  }

  public toggleOpen(): void {
    this.isOpen = !this.isOpen;
    if (this.isOpen) {
      this.isMinimized = false;
    }
  }

  public toggleMinimize(): void {
    this.isMinimized = !this.isMinimized;
  }

  public askPrompt(promptText: string): void {
    this.userInput = promptText;
    this.sendMessage();
  }

  public sendMessage(): void {
    if (!this.userInput.trim() || this.isThinking) return;

    const query = this.userInput.trim();
    this.messages.push({
      sender: 'user',
      text: query,
      timestamp: new Date()
    });

    this.userInput = '';
    this.isThinking = true;

    this.crmService.queryCopilot(query).subscribe({
      next: res => {
        this.messages.push({
          sender: 'copilot',
          text: res.answer,
          responsePayload: res,
          timestamp: new Date()
        });
        this.isThinking = false;
      },
      error: err => {
        this.messages.push({
          sender: 'copilot',
          text: "I encountered an error querying the recruitment engine: " + (err.message || 'Server timeout'),
          timestamp: new Date()
        });
        this.isThinking = false;
      }
    });
  }

  public copyText(text: string): void {
    navigator.clipboard.writeText(text);
    alert('Copied drafted text to clipboard!');
  }

  private scrollToBottom(): void {
    try {
      if (this.scrollStream) {
        this.scrollStream.nativeElement.scrollTop = this.scrollStream.nativeElement.scrollHeight;
      }
    } catch (err) {}
  }
}

