import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-tech-stack',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './tech-stack.component.html',
  styleUrls: ['./tech-stack.component.css']
})
export class TechStackComponent {
  @Input() techList: any[] = [];
  @Input() selectedId: string = 'dotnet';
  @Output() techSelected = new EventEmitter<string>();
  @Output() categoryChanged = new EventEmitter<string>();

  activeCategory: 'all' | 'backend' | 'frontend' | 'cloud' = 'all';

  get filteredList(): any[] {
    if (this.activeCategory === 'all') {
      return this.techList;
    }
    return this.techList.filter(item => item.category === this.activeCategory);
  }

  get selectedItem(): any {
    return this.techList.find(t => t.id === this.selectedId) || this.techList[0];
  }

  setCategory(category: 'all' | 'backend' | 'frontend' | 'cloud'): void {
    this.activeCategory = category;
    this.categoryChanged.emit(category);
  }

  onSelect(id: string): void {
    this.selectedId = id;
    this.techSelected.emit(id);
  }
}
