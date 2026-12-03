import { Component, Input, OnInit, OnChanges, SimpleChanges } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Order, OrderSide, OrderStatus, Position, TradingMode, BotStatus } from '../../core/models/trading.models';

@Component({
  selector: 'app-transactions',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './transactions.component.html',
  styleUrls: ['./transactions.component.css']
})
export class TransactionsComponent implements OnInit, OnChanges {
  @Input() orders: Order[] = [];
  @Input() positions: Position[] = [];
  @Input() status: BotStatus | null = null;

  OrderSide = OrderSide;
  OrderStatus = OrderStatus;
  TradingMode = TradingMode;

  // Filters
  filterMode: 'all' | 'live' | 'testing' = 'all';
  filterSide: 'all' | 'buy' | 'sell' = 'all';
  searchQuery: string = '';

  filteredOrders: Order[] = [];

  ngOnInit() {
    this.applyFilters();
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes['orders']) {
      this.applyFilters();
    }
  }

  setModeFilter(mode: 'all' | 'live' | 'testing') {
    this.filterMode = mode;
    this.applyFilters();
  }

  setSideFilter(side: 'all' | 'buy' | 'sell') {
    this.filterSide = side;
    this.applyFilters();
  }

  applyFilters() {
    this.filteredOrders = this.orders.filter(o => {
      // Mode filter
      if (this.filterMode === 'live' && o.mode !== TradingMode.AngelOne) return false;
      if (this.filterMode === 'testing' && o.mode !== TradingMode.Paper) return false;

      // Side filter
      if (this.filterSide === 'buy' && o.side !== OrderSide.Buy) return false;
      if (this.filterSide === 'sell' && o.side !== OrderSide.Sell) return false;

      // Search query
      if (this.searchQuery.trim()) {
        const q = this.searchQuery.toLowerCase().trim();
        const matchSymbol = o.symbol.toLowerCase().includes(q);
        const matchBrokerId = (o.brokerOrderId ?? '').toLowerCase().includes(q);
        const matchReject = (o.rejectReason ?? '').toLowerCase().includes(q);
        if (!matchSymbol && !matchBrokerId && !matchReject) return false;
      }

      return true;
    });
  }

  get totalTurnover(): number {
    return this.filteredOrders.reduce((sum, o) => sum + (o.price * o.quantity), 0);
  }

  get liveOrdersCount(): number {
    return this.orders.filter(o => o.mode === TradingMode.AngelOne).length;
  }

  get testingOrdersCount(): number {
    return this.orders.filter(o => o.mode === TradingMode.Paper).length;
  }

  get totalRealizedPnL(): number {
    return this.positions.reduce((sum, p) => sum + (p.realizedPnL || 0), 0);
  }

  exportToCsv() {
    if (this.filteredOrders.length === 0) return;

    const headers = ['Txn ID', 'Time (UTC)', 'Symbol', 'Mode', 'Side', 'Type', 'Quantity', 'Price (INR)', 'Total Value (INR)', 'Status', 'Broker Order ID', 'Reason'];
    const rows = this.filteredOrders.map(o => [
      `TXN-${o.id}`,
      o.createdAt,
      o.symbol,
      o.mode === TradingMode.AngelOne ? 'Live (Angel One)' : 'Testing Env (Paper)',
      o.side === OrderSide.Buy ? 'BUY' : 'SELL',
      o.type === 1 ? 'MARKET' : o.type === 2 ? 'LIMIT' : 'STOP_LOSS',
      o.quantity,
      o.price.toFixed(2),
      (o.price * o.quantity).toFixed(2),
      o.status === OrderStatus.Executed ? 'EXECUTED' : o.status === OrderStatus.Pending ? 'PENDING' : 'REJECTED',
      o.brokerOrderId ?? 'N/A',
      `"${o.rejectReason ?? 'Strategy Signal Execution'}"`
    ]);

    const csvContent = 'data:text/csv;charset=utf-8,' + [headers.join(','), ...rows.map(e => e.join(','))].join('\n');
    const encodedUri = encodeURI(csvContent);
    const link = document.createElement('a');
    link.setAttribute('href', encodedUri);
    link.setAttribute('download', `TradePulse_Transactions_${new Date().toISOString().slice(0, 10)}.csv`);
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
  }
}
