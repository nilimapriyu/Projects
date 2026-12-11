import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatListModule } from '@angular/material/list';
import { ReportingApiService } from '../../core/services/reporting-api.service';
import { FolderDto, ReportDto } from '../../core/models/reporting.model';

@Component({
  selector: 'app-folders',
  standalone: true,
  imports: [
    FormsModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatFormFieldModule,
    MatInputModule,
    MatListModule
  ],
  template: `
    <div class="explorer-header">
      <h1>Clinical Reports Library</h1>
      <div class="actions">
        <mat-form-field appearance="outline" subscriptSizing="dynamic">
          <mat-label>Search report folders</mat-label>
          <input matInput [(ngModel)]="searchTerm" (keyup.enter)="loadFolders()" />
        </mat-form-field>
        <mat-form-field appearance="outline" subscriptSizing="dynamic">
          <mat-label>New clinical folder</mat-label>
          <input matInput [(ngModel)]="newFolderName" />
        </mat-form-field>
        <button mat-flat-button color="primary" (click)="createFolder()" [disabled]="!newFolderName.trim()">
          <mat-icon>create_new_folder</mat-icon>
          Create Folder
        </button>
      </div>
    </div>

    @if (errorMessage()) {
      <div class="error-banner">
        <mat-icon>error_outline</mat-icon>
        <span>{{ errorMessage() }}</span>
      </div>
    }

    <div class="explorer-grid">
      <mat-card appearance="outlined">
        <mat-card-header>
          <mat-card-title>Folders</mat-card-title>
        </mat-card-header>
        <mat-card-content>
          <mat-nav-list>
            @for (folder of folders(); track folder.id) {
              <a mat-list-item (click)="selectFolder(folder)">
                <mat-icon matListItemIcon>folder</mat-icon>
                <span matListItemTitle>{{ folder.name }}</span>
                <span matListItemLine>{{ folder.reportCount }} reports</span>
                <button mat-icon-button matListItemMeta (click)="deleteFolder(folder.id, $event)" aria-label="Delete folder">
                  <mat-icon>delete</mat-icon>
                </button>
              </a>
            }
          </mat-nav-list>
        </mat-card-content>
      </mat-card>

      <mat-card appearance="outlined">
        <mat-card-header>
          <mat-card-title>{{ selectedFolder()?.name ?? 'Select a folder' }}</mat-card-title>
        </mat-card-header>
        <mat-card-content>
          @if (selectedFolder()) {
            @if (reports().length === 0) {
              <p class="empty">No reports in this folder yet.</p>
            } @else {
              <mat-list>
                @for (report of reports(); track report.id) {
                  <mat-list-item>
                    <mat-icon matListItemIcon>description</mat-icon>
                    <span matListItemTitle>{{ report.title }}</span>
                    <span matListItemLine>{{ report.description || 'No description' }}</span>
                  </mat-list-item>
                }
              </mat-list>
            }
          } @else {
            <p class="empty">Choose a folder on the left to view its reports.</p>
          }
        </mat-card-content>
      </mat-card>
    </div>
  `,
  styles: [`
    .explorer-header {
      display: flex;
      flex-wrap: wrap;
      justify-content: space-between;
      align-items: center;
      gap: 1rem;
      margin-bottom: 1.5rem;
    }
    .actions {
      display: flex;
      flex-wrap: wrap;
      align-items: center;
      gap: 0.75rem;
    }
    .explorer-grid {
      display: grid;
      grid-template-columns: 1fr 1.5fr;
      gap: 1rem;
    }
    .empty { color: #64748b; padding: 1rem 0; }
    .error-banner {
      display: flex;
      align-items: center;
      gap: 0.5rem;
      padding: 0.75rem 1rem;
      margin-bottom: 1rem;
      border-radius: 8px;
      background: #fef2f2;
      color: #b91c1c;
      border: 1px solid #fecaca;
    }
    @media (max-width: 900px) {
      .explorer-grid { grid-template-columns: 1fr; }
    }
  `]
})
export class FoldersComponent implements OnInit {
  private readonly reportingApi = inject(ReportingApiService);

  readonly folders = signal<FolderDto[]>([]);
  readonly reports = signal<ReportDto[]>([]);
  readonly selectedFolder = signal<FolderDto | null>(null);
  readonly errorMessage = signal<string | null>(null);

  searchTerm = '';
  newFolderName = '';

  ngOnInit(): void {
    this.loadFolders();
  }

  loadFolders(): void {
    this.errorMessage.set(null);
    this.reportingApi.getFolders(this.searchTerm || undefined).subscribe({
      next: (res) => {
        if (res.success && res.data) {
          this.folders.set(res.data);
        }
      },
      error: (err) => {
        this.errorMessage.set(
          err.status === 401
            ? 'Unauthorized (401): Please configure Okta OIDC and sign in with a valid JWT token.'
            : err.error?.message || 'Failed to load folders.'
        );
      }
    });
  }

  createFolder(): void {
    const name = this.newFolderName.trim();
    if (!name) return;

    this.errorMessage.set(null);
    this.reportingApi.createFolder(name).subscribe({
      next: (res) => {
        if (res.success) {
          this.newFolderName = '';
          this.loadFolders();
        }
      },
      error: (err) => {
        this.errorMessage.set(
          err.status === 401
            ? 'Unauthorized (401): Please configure Okta OIDC and sign in with a valid JWT token to create folders.'
            : err.error?.message || 'Failed to create folder.'
        );
      }
    });
  }

  selectFolder(folder: FolderDto): void {
    this.selectedFolder.set(folder);
    this.reportingApi.getReports(folder.id).subscribe({
      next: (res) => {
        if (res.success && res.data) {
          this.reports.set(res.data);
        }
      }
    });
  }

  deleteFolder(id: string, event: Event): void {
    event.stopPropagation();
    this.reportingApi.deleteFolder(id).subscribe({
      next: () => {
        if (this.selectedFolder()?.id === id) {
          this.selectedFolder.set(null);
          this.reports.set([]);
        }
        this.loadFolders();
      }
    });
  }
}
