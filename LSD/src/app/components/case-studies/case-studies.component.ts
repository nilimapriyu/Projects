import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { CaseStudyItem } from '../../models/company.model';

@Component({
  selector: 'app-case-studies',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './case-studies.component.html',
  styleUrls: ['./case-studies.component.css']
})
export class CaseStudiesComponent {
  @Input() caseStudies: CaseStudyItem[] = [];
  @Output() studySelected = new EventEmitter<CaseStudyItem>();

  onSelect(study: CaseStudyItem): void {
    this.studySelected.emit(study);
  }
}
