import { Component, Input, Output, EventEmitter, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Subject, Subscription } from 'rxjs';
import { debounceTime, distinctUntilChanged, switchMap } from 'rxjs/operators';
import { MarketQuote, MarketSearchItem, WatchlistItem } from '../../core/models/trading.models';
import { ApiService } from '../../core/services/api.service';

@Component({
  selector: 'app-watchlist',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './watchlist.component.html',
  styleUrls: ['./watchlist.component.css']
})
export class WatchlistComponent implements OnInit, OnDestroy {
  @Input() watchlist: WatchlistItem[] = [];
  @Input() quotes: Map<string, MarketQuote> = new Map();
  @Input() selectedSymbol: string = 'RELIANCE';
  @Input() exchange: 'NSE' | 'BSE' = 'NSE';

  @Output() selectSymbol = new EventEmitter<string>();
  @Output() addStock = new EventEmitter<{ symbol: string; token: string }>();

  searchQuery: string = '';
  searchResults: MarketSearchItem[] = [];
  isSearching: boolean = false;
  showDropdown: boolean = false;

  private searchSubject = new Subject<string>();
  private sub?: Subscription;

  constructor(private apiService: ApiService) {}

  ngOnInit(): void {
    this.sub = this.searchSubject.pipe(
      debounceTime(200),
      distinctUntilChanged(),
      switchMap(query => {
        this.isSearching = true;
        return this.apiService.searchInstruments(query, this.exchange);
      })
    ).subscribe({
      next: (results) => {
        this.searchResults = results;
        this.isSearching = false;
        this.showDropdown = results.length > 0;
      },
      error: () => {
        this.isSearching = false;
      }
    });
  }

  ngOnDestroy(): void {
    this.sub?.unsubscribe();
  }

  onSearchInput(): void {
    if (!this.searchQuery.trim()) {
      this.searchResults = [];
      this.showDropdown = false;
      return;
    }
    this.searchSubject.next(this.searchQuery.trim());
  }

  onSelectSearchResult(item: MarketSearchItem): void {
    this.addStock.emit({ symbol: item.symbol, token: item.instrumentToken });
    this.selectSymbol.emit(item.symbol);
    this.searchQuery = '';
    this.showDropdown = false;
  }

  onSelect(symbol: string): void {
    this.selectSymbol.emit(symbol);
  }

  closeDropdown(): void {
    setTimeout(() => {
      this.showDropdown = false;
    }, 250);
  }
}
