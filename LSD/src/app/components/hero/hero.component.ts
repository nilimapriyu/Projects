import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { CompanyConfig } from '../../models/company.model';

@Component({
  selector: 'app-hero',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './hero.component.html',
  styleUrls: ['./hero.component.css']
})
export class HeroComponent {
  @Input() company!: CompanyConfig;
  @Output() techSelected = new EventEmitter<string>();
  @Output() ctaClick = new EventEmitter<string>();

  selectTech(techId: string): void {
    this.techSelected.emit(techId);
  }

  onCta(target: string): void {
    this.ctaClick.emit(target);
  }
}
