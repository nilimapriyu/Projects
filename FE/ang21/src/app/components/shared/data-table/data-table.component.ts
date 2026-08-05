import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ColumnConfig, ActionConfig } from '../../../models/table-config.model';

@Component({
  selector: 'app-data-table',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './data-table.component.html',
  styleUrls: ['./data-table.component.scss']
})
export class DataTableComponent {
  @Input() data: any[] = [];
  @Input() columns: ColumnConfig[] = [];
  @Input() actions: ActionConfig[] = [];
  
  @Output() actionClicked = new EventEmitter<{ action: string; item: any }>();

  public getCellValue(item: any, field: string): any {
    return item[field];
  }

  public shouldShowAction(action: ActionConfig, item: any): boolean {
    if (action.showIf) {
      return action.showIf(item);
    }
    return true;
  }

  public onActionClick(actionName: string, item: any): void {
    this.actionClicked.emit({ action: actionName, item });
  }
}
