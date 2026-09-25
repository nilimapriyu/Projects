import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { OrderSide, Position, TradingMode } from '../../core/models/trading.models';

@Component({
  selector: 'app-positions',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './positions.component.html',
  styleUrls: ['./positions.component.css']
})
export class PositionsComponent {
  @Input() positions: Position[] = [];
  @Output() closePosition = new EventEmitter<number>();

  OrderSide = OrderSide;
  TradingMode = TradingMode;

  onClose(id: number): void {
    this.closePosition.emit(id);
  }
}
