import { Component, Input, Output, EventEmitter, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { DomSanitizer, SafeHtml } from '@angular/platform-browser';
import { CompanyConfig } from '../../models/company.model';

@Component({
  selector: 'app-navbar',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './navbar.component.html',
  styleUrls: ['./navbar.component.css']
})
export class NavbarComponent implements OnInit {
  private sanitizer = inject(DomSanitizer);

  @Input() company!: CompanyConfig;
  @Input() currentTheme: 'light' | 'dark' = 'light';
  @Output() navClick = new EventEmitter<string>();
  @Output() requestQuote = new EventEmitter<void>();
  @Output() themeToggle = new EventEmitter<void>();

  safeLogo: SafeHtml = '';
  isMobileMenuOpen: boolean = false;

  ngOnInit(): void {
    if (this.company && this.company.logoSvg) {
      this.safeLogo = this.sanitizer.bypassSecurityTrustHtml(this.company.logoSvg);
    }
  }

  toggleMobileMenu(): void {
    this.isMobileMenuOpen = !this.isMobileMenuOpen;
  }

  closeMobileMenu(): void {
    this.isMobileMenuOpen = false;
  }

  onLinkClick(target: string): void {
    this.navClick.emit(target);
    this.closeMobileMenu();
  }

  onQuoteClick(): void {
    this.requestQuote.emit();
    this.closeMobileMenu();
  }

  onThemeClick(): void {
    this.themeToggle.emit();
  }
}
