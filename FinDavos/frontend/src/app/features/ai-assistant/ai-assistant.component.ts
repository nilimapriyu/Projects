import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatTabsModule } from '@angular/material/tabs';
import { AiApiService, ChatResponse, GenerateSqlResponse, GeneratedReportDraft } from '../../core/services/ai-api.service';

@Component({
  selector: 'app-ai-assistant',
  standalone: true,
  imports: [
    FormsModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatFormFieldModule,
    MatInputModule,
    MatTabsModule
  ],
  template: `
    <h1>Clinical &amp; Hospital AI Assistant</h1>
    <p class="disclaimer">AI-generated content is informational only. A qualified clinician must review any clinical output before it is used for patient care.</p>
    <mat-tab-group>
      <mat-tab label="AI Chatbot">
        <mat-card appearance="outlined" class="tab-card">
          <div class="chat-log">
            @for (m of chatMessages(); track $index) {
              <div class="msg" [class.assistant]="m.sender === 'Assistant'">
                <strong>{{ m.sender }}:</strong> {{ m.text }}
              </div>
            }
          </div>
          <div class="input-row">
            <mat-form-field appearance="outline" class="grow" subscriptSizing="dynamic">
              <mat-label>Ask about authorized hospital operations and clinical datasets</mat-label>
              <input matInput [(ngModel)]="chatInput" (keyup.enter)="sendChat()" />
            </mat-form-field>
            <button mat-flat-button color="primary" (click)="sendChat()" [disabled]="!chatInput.trim()">Send</button>
          </div>
        </mat-card>
      </mat-tab>

      <mat-tab label="Natural Language to SQL">
        <mat-card appearance="outlined" class="tab-card">
          <div class="input-row">
            <mat-form-field appearance="outline" class="grow" subscriptSizing="dynamic">
              <mat-label>e.g. Summarize bed occupancy by hospital department</mat-label>
              <input matInput [(ngModel)]="sqlQuestion" />
            </mat-form-field>
            <button mat-flat-button color="primary" (click)="runNl2Sql()" [disabled]="!sqlQuestion.trim()">Generate &amp; Run</button>
          </div>
          @if (sqlResult()) {
            <pre class="sql-box">{{ sqlResult()!.generatedSql }}</pre>
            <p class="disclaimer">{{ sqlResult()!.disclaimer }}</p>
          }
        </mat-card>
      </mat-tab>

      <mat-tab label="AI Report Generator">
        <mat-card appearance="outlined" class="tab-card">
          <div class="input-row">
            <mat-form-field appearance="outline" class="grow" subscriptSizing="dynamic">
              <mat-label>e.g. Create a monthly outpatient visits report by department</mat-label>
              <input matInput [(ngModel)]="reportPrompt" />
            </mat-form-field>
            <button mat-flat-button color="primary" (click)="generateReport()" [disabled]="!reportPrompt.trim()">Generate Draft</button>
          </div>
          @if (reportDraft()) {
            <div class="draft-box">
              <strong>{{ reportDraft()!.suggestedTitle }}</strong>
              <p>{{ reportDraft()!.disclaimer }}</p>
            </div>
          }
        </mat-card>
      </mat-tab>
    </mat-tab-group>
  `,
  styles: [`
    .tab-card { margin-top: 1rem; padding: 1rem; }
    .chat-log { min-height: 200px; display: flex; flex-direction: column; gap: 0.5rem; margin-bottom: 1rem; }
    .msg { padding: 0.5rem 0.75rem; border-radius: 6px; background: #f1f5f9; }
    .msg.assistant { background: #eff6ff; }
    .input-row { display: flex; gap: 0.75rem; align-items: center; }
    .grow { flex: 1; }
    .sql-box { background: #0f172a; color: #e2e8f0; padding: 0.75rem; border-radius: 6px; margin-top: 1rem; overflow-x: auto; }
    .disclaimer { color: #64748b; font-size: 0.85rem; margin-top: 0.5rem; }
    .draft-box { margin-top: 1rem; padding: 0.75rem; border: 1px solid #cbd5e1; border-radius: 6px; }
    .disclaimer { color: #64748b; font-size: 0.875rem; margin: 0.5rem 0 1rem; }
  `]
})
export class AiAssistantComponent {
  private readonly aiApi = inject(AiApiService);

  readonly chatMessages = signal<{ sender: string; text: string }[]>([]);
  readonly sqlResult = signal<GenerateSqlResponse | null>(null);
  readonly reportDraft = signal<GeneratedReportDraft | null>(null);

  chatInput = '';
  sessionId?: string;
  sqlQuestion = '';
  reportPrompt = '';

  sendChat(): void {
    const text = this.chatInput.trim();
    if (!text) return;
    this.chatMessages.update(m => [...m, { sender: 'You', text }]);
    this.chatInput = '';

    this.aiApi.chat(text, this.sessionId).subscribe(res => {
      if (res.success && res.data) {
        this.sessionId = res.data.sessionId;
        this.chatMessages.update(m => [...m, { sender: 'Assistant', text: `${res.data!.reply} (${res.data!.disclaimer})` }]);
      }
    });
  }

  runNl2Sql(): void {
    this.aiApi.generateSql(this.sqlQuestion).subscribe(res => {
      if (res.success && res.data) this.sqlResult.set(res.data);
    });
  }

  generateReport(): void {
    this.aiApi.generateReport(this.reportPrompt).subscribe(res => {
      if (res.success && res.data) this.reportDraft.set(res.data);
    });
  }
}
