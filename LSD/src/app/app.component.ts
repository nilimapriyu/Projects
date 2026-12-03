import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { DomSanitizer, SafeHtml } from '@angular/platform-browser';
import { 
  COMPANY_CONFIG, 
  TEAM_MEMBERS,
  TECH_STACK, 
  SERVICES, 
  CASE_STUDIES, 
  TESTIMONIALS, 
  PROCESS_STEPS 
} from './data/company-data';
import { CompanyConfig, TeamMember, CaseStudyItem, TestimonialItem } from './models/company.model';

// Child components with @Input and @Output decorators
import { NavbarComponent } from './components/navbar/navbar.component';
import { HeroComponent } from './components/hero/hero.component';
import { TechStackComponent } from './components/tech-stack/tech-stack.component';
import { ServicesComponent } from './components/services/services.component';
import { TeamComponent } from './components/team/team.component';
import { CaseStudiesComponent } from './components/case-studies/case-studies.component';
import { ProcessComponent } from './components/process/process.component';
import { TestimonialsComponent } from './components/testimonials/testimonials.component';
import { ContactComponent } from './components/contact/contact.component';
import { FooterComponent } from './components/footer/footer.component';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [
    CommonModule,
    NavbarComponent,
    HeroComponent,
    TechStackComponent,
    ServicesComponent,
    TeamComponent,
    CaseStudiesComponent,
    ProcessComponent,
    TestimonialsComponent,
    ContactComponent,
    FooterComponent
  ],
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.css']
})
export class AppComponent implements OnInit {
  private sanitizer = inject(DomSanitizer);

  company: CompanyConfig = COMPANY_CONFIG;
  teamMembers: TeamMember[] = TEAM_MEMBERS;
  caseStudies: CaseStudyItem[] = CASE_STUDIES;
  testimonials: TestimonialItem[] = TESTIMONIALS;
  processSteps = PROCESS_STEPS;

  sanitizedTech: any[] = [];
  sanitizedServices: any[] = [];
  selectedTechId: string = 'dotnet';

  // Theme Management (Light / Dark mode)
  currentTheme: 'light' | 'dark' = 'light';

  ngOnInit(): void {
    // Initialize Theme
    const savedTheme = localStorage.getItem('lsg_theme') as 'light' | 'dark' | null;
    if (savedTheme === 'dark' || savedTheme === 'light') {
      this.currentTheme = savedTheme;
    } else {
      this.currentTheme = 'light';
    }
    this.applyTheme(this.currentTheme);

    // Sanitize SVGs
    this.sanitizedTech = TECH_STACK.map(item => ({
      ...item,
      safeSvg: this.sanitizer.bypassSecurityTrustHtml(item.primarySvg)
    }));

    this.sanitizedServices = SERVICES.map(s => ({
      ...s,
      safeIcon: this.sanitizer.bypassSecurityTrustHtml(s.iconSvg)
    }));
  }

  onToggleTheme(): void {
    this.currentTheme = this.currentTheme === 'light' ? 'dark' : 'light';
    this.applyTheme(this.currentTheme);
    localStorage.setItem('lsg_theme', this.currentTheme);
  }

  private applyTheme(theme: 'light' | 'dark'): void {
    document.documentElement.setAttribute('data-theme', theme);
  }

  onNavigate(target: string): void {
    const el = document.getElementById(target);
    if (el) {
      el.scrollIntoView({ behavior: 'smooth' });
    }
  }

  onSelectTech(techId: string): void {
    this.selectedTechId = techId;
    this.onNavigate('tech-stack');
  }

  onRequestQuote(): void {
    this.onNavigate('contact');
  }

  onServiceInquiry(service: any): void {
    this.onNavigate('contact');
  }

  onMemberSelected(member: TeamMember): void {
    this.onNavigate('contact');
  }

  onStudySelected(study: CaseStudyItem): void {
    this.onNavigate('contact');
  }

  onFormSubmit(data: any): void {
    console.log('Project inquiry submitted for:', data);
  }
}
