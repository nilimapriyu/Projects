import { Component, Input, Output, EventEmitter, ChangeDetectorRef, inject } from '@angular/core';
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
  private cdr = inject(ChangeDetectorRef);

  @Input() data: any[] = [];
  @Input() columns: ColumnConfig[] = [];
  @Input() actions: ActionConfig[] = [];
  
  @Output() actionClicked = new EventEmitter<{ action: string; item: any }>();

  // 📐 Custom column widths
  public colWidths: { [key: number]: number } = {};
  public isResizing = false;

  public getCellValue(item: any, field: string): any {
    if (field === 'id' || field === 'orderNumber') {
      return item.orderNumber || (item.id ? `#ORD-${item.id.substring(0, 6).toUpperCase()}` : item[field]);
    }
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

  // 🖱️ Mouse Drag to Resize Column
  public onResizeStart(event: MouseEvent, colIndex: number, thElement: HTMLElement): void {
    event.preventDefault();
    event.stopPropagation();
    this.isResizing = true;

    const startX = event.pageX;
    const startWidth = thElement.getBoundingClientRect().width;

    document.body.style.cursor = 'col-resize';
    document.body.style.userSelect = 'none';

    const onMouseMove = (moveEvent: MouseEvent) => {
      if (!this.isResizing) return;
      const deltaX = moveEvent.pageX - startX;
      const newWidth = Math.max(70, Math.round(startWidth + deltaX));
      
      // Direct DOM update for instant responsive drag
      thElement.style.width = `${newWidth}px`;
      thElement.style.minWidth = `${newWidth}px`;
      this.colWidths[colIndex] = newWidth;
      this.cdr.detectChanges();
    };

    const onMouseUp = () => {
      this.isResizing = false;
      document.body.style.cursor = '';
      document.body.style.userSelect = '';
      document.removeEventListener('mousemove', onMouseMove);
      document.removeEventListener('mouseup', onMouseUp);
      this.cdr.detectChanges();
    };

    document.addEventListener('mousemove', onMouseMove);
    document.addEventListener('mouseup', onMouseUp);
  }
}