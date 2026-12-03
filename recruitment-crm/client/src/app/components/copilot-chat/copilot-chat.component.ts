import { Component } from '@angular/core';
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
  selector: 'app-copilot-chat',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="copilot-container card">
      <div class="copilot-header">
        <div class="copilot-brand">
          <span class="bot-avatar">🤖</span>
          <div>
            <h3>Recruiter AI Copilot</h3>
            <span class="bot-status">● Live Database Reasoning Engine</span>
          </div>
        </div>

        <div class="quick-prompts">
          <button class="pill" (click)="askPrompt('Find top 5 .NET devs in Pune under 15 LPA with 15 days notice')">
            🔍 Top .NET in Pune (≤15d notice)
          </button>
          <button class="pill" (click)="askPrompt('Draft interview invitation email for candidate')">
            ✉️ Draft Interview Invite Email
          </button>
          <button class="pill" (click)="askPrompt('Generate candidate summary bio for client presentation')">
            📄 Candidate Executive Bio
          </button>
        </div>
      </div>

      <!-- Chat History Stream -->
      <div class="messages-stream">
        <div
          class="chat-bubble-wrap"
          *ngFor="let msg of messages"
          [class.user-wrap]="msg.sender === 'user'">
          
          <div class="avatar" *ngIf="msg.sender === 'copilot'">🤖</div>
          
          <div class="bubble" [ngClass]="msg.sender === 'user' ? 'bubble-user' : 'bubble-copilot'">
            <p class="bubble-text">{{ msg.text }}</p>

            <!-- Embedded Candidate List if Search Intent -->
            <div class="embedded-candidates" *ngIf="msg.responsePayload?.candidates?.length">
              <div class="cand-mini-card" *ngFor="let c of msg.responsePayload?.candidates">
                <div class="cand-main">
                  <b>{{ c.candidateName }}</b> ({{ c.experienceYears }} yrs exp) • {{ c.locationCity }}
                </div>
                <div class="cand-sub">
                  Notice: {{ c.noticePeriodDays }} days • Expected: {{ c.currencyCode }} {{ c.expectedSalary | number }}
                </div>
                <div class="cand-why">{{ c.explainabilitySummary }}</div>
              </div>
            </div>

            <!-- Drafted Email / Bio Code Block -->
            <div class="drafted-block" *ngIf="msg.responsePayload?.draftedText">
              <div class="block-top">
                <span>Drafted Content:</span>
                <button class="copy-btn" (click)="copyText(msg.responsePayload?.draftedText!)">Copy</button>
              </div>
              <pre>{{ msg.responsePayload?.draftedText }}</pre>
            </div>

            <span class="time">{{ msg.timestamp | date:'shortTime' }}</span>
          </div>
        </div>

        <div class="typing-indicator" *ngIf="isThinking">
          🤖 Recruiter Copilot is querying recruitment knowledge graph...
        </div>
      </div>

      <!-- Input Bar -->
      <div class="chat-input-bar">
        <input
          type="text"
          [(ngModel)]="userInput"
          (keydown.enter)="sendMessage()"
          placeholder="Ask Copilot anything: e.g. 'Find top .NET devs in Pune under 15 LPA'..." />
        <button class="btn btn-primary" [disabled]="!userInput.trim() || isThinking" (click)="sendMessage()">
          Send ↵
        </button>
      </div>
    </div>
  `,
  styles: [`
    .copilot-container {
      display: flex;
      flex-direction: column;
      height: 640px;
      padding: 0;
      overflow: hidden;
      background: var(--bg-surface);
    }

    .copilot-header {
      padding: 1rem 1.25rem;
      border-bottom: 1px solid var(--border-color);
      display: flex;
      justify-content: space-between;
      align-items: center;
      flex-wrap: wrap;
      gap: 0.75rem;
      background: rgba(59, 130, 246, 0.03);

      .copilot-brand {
        display: flex;
        align-items: center;
        gap: 0.75rem;

        .bot-avatar {
          font-size: 1.5rem;
          background: var(--primary-light);
          padding: 0.4rem;
          border-radius: var(--radius-sm);
        }

        h3 { font-size: 1.05rem; font-weight: 700; color: var(--text-primary); }
        .bot-status { font-size: 0.75rem; color: var(--success); font-weight: 600; }
      }

      .quick-prompts {
        display: flex;
        gap: 0.5rem;
        flex-wrap: wrap;

        .pill {
          background: var(--bg-card);
          border: 1px solid var(--border-color);
          padding: 0.25rem 0.65rem;
          border-radius: var(--radius-full);
          font-size: 0.725rem;
          color: var(--text-secondary);
          &:hover {
            border-color: var(--primary);
            color: var(--primary);
            background: var(--primary-light);
          }
        }
      }
    }

    .messages-stream {
      flex: 1;
      overflow-y: auto;
      padding: 1.25rem;
      display: flex;
      flex-direction: column;
      gap: 1rem;
    }

    .chat-bubble-wrap {
      display: flex;
      gap: 0.75rem;
      align-items: flex-start;
      max-width: 82%;

      &.user-wrap {
        align-self: flex-end;
        flex-direction: row-reverse;
      }

      .avatar { font-size: 1.25rem; }
    }

    .bubble {
      padding: 0.75rem 1rem;
      border-radius: var(--radius-md);
      font-size: 0.85rem;
      position: relative;

      &.bubble-user {
        background: linear-gradient(135deg, #3b82f6, #2563eb);
        color: #ffffff;
        border-bottom-right-radius: 2px;
      }

      &.bubble-copilot {
        background: var(--bg-card);
        color: var(--text-primary);
        border: 1px solid var(--border-color);
        border-bottom-left-radius: 2px;
      }

      .time {
        display: block;
        font-size: 0.65rem;
        opacity: 0.7;
        margin-top: 0.4rem;
        text-align: right;
      }
    }

    .embedded-candidates {
      display: flex;
      flex-direction: column;
      gap: 0.5rem;
      margin-top: 0.75rem;

      .cand-mini-card {
        background: var(--bg-surface);
        border: 1px solid var(--border-color);
        border-radius: var(--radius-sm);
        padding: 0.5rem 0.75rem;
        font-size: 0.785rem;

        .cand-sub { color: var(--text-muted); font-size: 0.725rem; }
        .cand-why { color: var(--primary); font-size: 0.725rem; margin-top: 0.2rem; }
      }
    }

    .drafted-block {
      background: var(--bg-surface);
      border: 1px solid var(--border-color);
      border-radius: var(--radius-sm);
      margin-top: 0.75rem;
      overflow: hidden;

      .block-top {
        display: flex;
        justify-content: space-between;
        align-items: center;
        padding: 0.35rem 0.75rem;
        background: rgba(0,0,0,0.1);
        font-size: 0.75rem;
        font-weight: 600;

        .copy-btn {
          background: transparent;
          color: var(--primary);
          font-size: 0.7rem;
          font-weight: 700;
        }
      }

      pre {
        padding: 0.75rem;
        white-space: pre-wrap;
        font-family: inherit;
        font-size: 0.775rem;
        line-height: 1.45;
        color: var(--text-secondary);
      }
    }

    .typing-indicator {
      font-size: 0.8rem;
      color: var(--primary);
      font-style: italic;
    }

    .chat-input-bar {
      padding: 0.75rem 1.25rem;
      border-top: 1px solid var(--border-color);
      display: flex;
      gap: 0.75rem;
      background: var(--bg-card);

      input { flex: 1; }
    }
  `]
})
export class CopilotChatComponent {
  public messages: ChatMessage[] = [
    {
      sender: 'copilot',
      text: "Hello! I am your AI Recruiter Copilot. Ask me queries like: 'Find top 5 .NET devs in Pune under 15 LPA', 'Draft client submission email', or 'Generate candidate summary bio'.",
      timestamp: new Date()
    }
  ];

  public userInput: string = '';
  public isThinking: boolean = false;

  constructor(private crmService: CrmService) {}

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
          text: "I encountered an error querying the recruitment engine: " + err.message,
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
}

