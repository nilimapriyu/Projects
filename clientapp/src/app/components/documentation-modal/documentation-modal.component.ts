import { Component, OnInit, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { DomSanitizer, SafeHtml } from '@angular/platform-browser';
import { DocumentationService, DocSection } from '../../core/services/documentation.service';

@Component({
  selector: 'app-documentation-modal',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './documentation-modal.component.html',
  styleUrls: ['./documentation-modal.component.css']
})
export class DocumentationModalComponent implements OnInit {
  @Input() isOpen: boolean = false;
  @Input() isDarkMode: boolean = true;
  @Output() close = new EventEmitter<void>();

  sections: DocSection[] = [];
  selectedSectionId: string = 'overview';

  constructor(
    private docService: DocumentationService,
    private sanitizer: DomSanitizer
  ) {}

  ngOnInit(): void {
    this.sections = this.docService.getDocumentationSections();
    if (this.sections.length > 0) {
      this.selectedSectionId = this.sections[0].id;
    }
  }

  get activeSection(): DocSection | undefined {
    return this.sections.find(s => s.id === this.selectedSectionId) || this.sections[0];
  }

  selectSection(id: string): void {
    this.selectedSectionId = id;
  }

  sanitizeHtml(content: string): SafeHtml {
    return this.sanitizer.bypassSecurityTrustHtml(content);
  }

  sanitizeSvg(svg?: string): SafeHtml {
    if (!svg) return '';
    return this.sanitizer.bypassSecurityTrustHtml(svg);
  }

  downloadWord(): void {
    this.docService.downloadWordDocument();
  }

  downloadPdf(): void {
    this.docService.downloadPdfDocument();
  }

  onClose(): void {
    this.close.emit();
  }
}
