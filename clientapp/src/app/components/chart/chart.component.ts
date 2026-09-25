import { Component, Input, OnChanges, SimpleChanges, ElementRef, ViewChild, AfterViewInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { createChart, CandlestickSeries, IChartApi, ISeriesApi, CandlestickData, Time } from 'lightweight-charts';
import { Candle, MarketQuote } from '../../core/models/trading.models';

@Component({
  selector: 'app-chart',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './chart.component.html',
  styleUrls: ['./chart.component.css']
})
export class ChartComponent implements AfterViewInit, OnChanges, OnDestroy {
  @ViewChild('chartContainer', { static: false }) chartContainer?: ElementRef;

  @Input() symbol: string = 'RELIANCE';
  @Input() quote?: MarketQuote;
  @Input() candles: Candle[] = [];

  private chart?: IChartApi;
  private candleSeries?: ISeriesApi<'Candlestick'>;
  public activeInterval: string = '5m';

  ngAfterViewInit(): void {
    this.initChart();
  }

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['candles'] && this.candleSeries && this.candles.length > 0) {
      this.updateChartData();
    }
  }

  private initChart(): void {
    if (!this.chartContainer) return;

    this.chart = createChart(this.chartContainer.nativeElement, {
      layout: {
        background: { color: '#090d16' },
        textColor: '#94a3b8',
      },
      grid: {
        vertLines: { color: '#172033' },
        horzLines: { color: '#172033' },
      },
      crosshair: {
        vertLine: { color: '#334155', width: 1, style: 2 },
        horzLine: { color: '#334155', width: 1, style: 2 },
      },
      timeScale: {
        timeVisible: true,
        secondsVisible: false,
        borderColor: '#1e293b'
      },
      rightPriceScale: {
        borderColor: '#1e293b'
      },
      autoSize: true
    });

    this.candleSeries = this.chart.addSeries(CandlestickSeries, {
      upColor: '#10b981',
      downColor: '#ef4444',
      borderVisible: false,
      wickUpColor: '#10b981',
      wickDownColor: '#ef4444'
    });

    if (this.candles.length > 0) {
      this.updateChartData();
    }
  }

  private updateChartData(): void {
    if (!this.candleSeries || this.candles.length === 0) return;

    const data: CandlestickData<Time>[] = this.candles.map(c => ({
      time: (typeof c.time === 'string' ? Math.floor(new Date(c.time).getTime() / 1000) : c.time) as Time,
      open: c.open,
      high: c.high,
      low: c.low,
      close: c.close
    }));

    // Ensure sorted by time
    data.sort((a, b) => Number(a.time) - Number(b.time));
    this.candleSeries.setData(data);
  }

  public updateLiveCandle(candle: Candle): void {
    if (!this.candleSeries) return;

    this.candleSeries.update({
      time: (typeof candle.time === 'string' ? Math.floor(new Date(candle.time).getTime() / 1000) : candle.time) as Time,
      open: candle.open,
      high: candle.high,
      low: candle.low,
      close: candle.close
    });
  }

  public setInterval(interval: string): void {
    this.activeInterval = interval;
  }

  ngOnDestroy(): void {
    this.chart?.remove();
  }
}
