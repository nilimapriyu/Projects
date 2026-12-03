import { Component, Input, Output, EventEmitter, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { DomSanitizer, SafeHtml } from '@angular/platform-browser';
import { CompanyConfig } from '../../models/company.model';

@Component({
  selector: 'app-footer',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './footer.component.html',
  styleUrls: ['./footer.component.css']
})
export class FooterComponent implements OnInit {
  private sanitizer = inject(DomSanitizer);

  @Input() company!: CompanyConfig;
  @Output() linkClicked = new EventEmitter<string>();

  safeLogo: SafeHtml = '';

  ngOnInit(): void {
    if (this.company && this.company.logoSvg) {
      this.safeLogo = this.sanitizer.bypassSecurityTrustHtml(this.company.logoSvg);
    }
  }

  onNavigate(target: string): void {
    this.linkClicked.emit(target);
  }
}
