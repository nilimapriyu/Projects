import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MarketQuote, WatchlistItem } from '../../core/models/trading.models';

@Component({
  selector: 'app-watchlist',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './watchlist.component.html',
  styleUrls: ['./watchlist.component.css']
})
export class WatchlistComponent {
  @Input() watchlist: WatchlistItem[] = [];
  @Input() quotes: Map<string, MarketQuote> = new Map();
  @Input() selectedSymbol: string = 'RELIANCE';

  @Output() selectSymbol = new EventEmitter<string>();
  @Output() addStock = new EventEmitter<{ symbol: string; token: string }>();

  isAddOpen: boolean = false;
  newSymbol: string = '';
  newToken: string = '';

  onSelect(symbol: string): void {
    this.selectSymbol.emit(symbol);
  }

  onAddStock(): void {
    if (!this.newSymbol.trim()) return;
    this.addStock.emit({ symbol: this.newSymbol.toUpperCase().trim(), token: this.newToken.trim() });
    this.newSymbol = '';
    this.newToken = '';
    this.isAddOpen = false;
  }
}
