import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { TeamMember } from '../../models/company.model';

@Component({
  selector: 'app-team',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './team.component.html',
  styleUrls: ['./team.component.css']
})
export class TeamComponent {
  @Input() members: TeamMember[] = [];
  @Output() memberSelected = new EventEmitter<TeamMember>();

  onSelect(member: TeamMember): void {
    this.memberSelected.emit(member);
  }
}
