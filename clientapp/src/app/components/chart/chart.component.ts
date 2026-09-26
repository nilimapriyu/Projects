import { Component, Input, Output, EventEmitter, OnChanges, SimpleChanges, ElementRef, ViewChild, AfterViewInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { createChart, CandlestickSeries, HistogramSeries, LineSeries, IChartApi, ISeriesApi, CandlestickData, HistogramData, LineData, Time } from 'lightweight-charts';
import { Candle, MarketQuote } from '../../core/models/trading.models';
import { THIRD_PARTY_APIS } from '../../core/constants/third-party-api.constants';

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

  @Output() intervalChange = new EventEmitter<string>();

  public activeInterval: string = '5m';
  private chart?: IChartApi;
  private candleSeries?: ISeriesApi<'Candlestick'>;
  private volumeSeries?: ISeriesApi<'Histogram'>;
  private emaSeries?: ISeriesApi<'Line'>;
  private resizeObserver?: ResizeObserver;

  get tradingViewUrl(): string {
    const formatted = THIRD_PARTY_APIS.TRADINGVIEW.formatSymbol(this.symbol);
    return `https://www.tradingview.com/chart/?symbol=${encodeURIComponent(formatted)}`;
  }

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

    const container = this.chartContainer.nativeElement;

    this.chart = createChart(container, {
      layout: {
        background: { color: '#090d16' },
        textColor: '#94a3b8',
      },
      grid: {
        vertLines: { color: '#172033' },
        horzLines: { color: '#172033' },
      },
      crosshair: {
        vertLine: { color: '#475569', width: 1, style: 2 },
        horzLine: { color: '#475569', width: 1, style: 2 },
      },
      timeScale: {
        timeVisible: true,
        secondsVisible: false,
        borderColor: '#1e293b'
      },
      rightPriceScale: {
        borderColor: '#1e293b',
        autoScale: true,
      },
      autoSize: true
    });

    // 1. Candlestick Series (TradingView Style)
    this.candleSeries = this.chart.addSeries(CandlestickSeries, {
      upColor: '#10b981',
      downColor: '#ef4444',
      borderVisible: false,
      wickUpColor: '#10b981',
      wickDownColor: '#ef4444'
    });

    // 2. Volume Histogram Overlay
    this.volumeSeries = this.chart.addSeries(HistogramSeries, {
      priceFormat: { type: 'volume' },
      priceScaleId: '',
    });
    this.volumeSeries.priceScale().applyOptions({
      scaleMargins: {
        top: 0.8,
        bottom: 0,
      },
    });

    // 3. 20-period EMA Indicator Line
    this.emaSeries = this.chart.addSeries(LineSeries, {
      color: '#f59e0b',
      lineWidth: 2,
      priceLineVisible: false,
      title: 'EMA 20'
    });

    if (this.candles.length > 0) {
      this.updateChartData();
    }

    // Handle responsive container resize
    this.resizeObserver = new ResizeObserver(entries => {
      if (entries.length > 0 && this.chart) {
        const { width, height } = entries[0].contentRect;
        this.chart.applyOptions({ width, height });
      }
    });
    this.resizeObserver.observe(container);
  }

  private getCandleTime(c: Candle): Time {
    const raw = c.timestamp || c.time;
    if (typeof raw === 'number') {
      return (raw > 1e11 ? Math.floor(raw / 1000) : raw) as Time;
    }
    return Math.floor(new Date(raw || Date.now()).getTime() / 1000) as Time;
  }

  private updateChartData(): void {
    if (!this.candleSeries || this.candles.length === 0) return;

    // Convert and sort candles chronologically
    const sorted = [...this.candles].sort((a, b) => Number(this.getCandleTime(a)) - Number(this.getCandleTime(b)));

    const candleData: CandlestickData<Time>[] = sorted.map(c => ({
      time: this.getCandleTime(c),
      open: Number(c.open),
      high: Number(c.high),
      low: Number(c.low),
      close: Number(c.close)
    }));

    // Deduplicate timestamps if needed
    const uniqueCandles: CandlestickData<Time>[] = [];
    const seenTimes = new Set<number>();
    for (const item of candleData) {
      const t = Number(item.time);
      if (!seenTimes.has(t)) {
        seenTimes.add(t);
        uniqueCandles.push(item);
      }
    }

    this.candleSeries.setData(uniqueCandles);

    // Set Volume Data
    if (this.volumeSeries) {
      const volumeData: HistogramData<Time>[] = sorted.map(c => ({
        time: this.getCandleTime(c),
        value: Number(c.volume || 1000),
        color: Number(c.close) >= Number(c.open) ? 'rgba(16, 185, 129, 0.45)' : 'rgba(239, 68, 68, 0.45)'
      }));

      const uniqueVolume: HistogramData<Time>[] = [];
      const seenVolTimes = new Set<number>();
      for (const item of volumeData) {
        const t = Number(item.time);
        if (!seenVolTimes.has(t)) {
          seenVolTimes.add(t);
          uniqueVolume.push(item);
        }
      }
      this.volumeSeries.setData(uniqueVolume);
    }

    // Calculate & Set 20 EMA
    if (this.emaSeries && uniqueCandles.length >= 5) {
      const emaData = this.calculateEma(uniqueCandles, Math.min(20, Math.floor(uniqueCandles.length / 2)));
      this.emaSeries.setData(emaData);
    }

    this.chart?.timeScale().fitContent();
  }

  private calculateEma(candles: CandlestickData<Time>[], period: number): LineData<Time>[] {
    const k = 2 / (period + 1);
    const result: LineData<Time>[] = [];
    let ema = candles[0].close;

    for (let i = 0; i < candles.length; i++) {
      const price = candles[i].close;
      if (i === 0) {
        ema = price;
      } else {
        ema = (price * k) + (ema * (1 - k));
      }
      result.push({
        time: candles[i].time,
        value: Math.round(ema * 100) / 100
      });
    }

    return result;
  }

  public updateLiveCandle(candle: Candle): void {
    if (!this.candleSeries) return;

    const time = this.getCandleTime(candle);

    this.candleSeries.update({
      time,
      open: Number(candle.open),
      high: Number(candle.high),
      low: Number(candle.low),
      close: Number(candle.close)
    });

    if (this.volumeSeries) {
      this.volumeSeries.update({
        time,
        value: Number(candle.volume || 1000),
        color: Number(candle.close) >= Number(candle.open) ? 'rgba(16, 185, 129, 0.5)' : 'rgba(239, 68, 68, 0.5)'
      });
    }
  }

  public setInterval(interval: string): void {
    this.activeInterval = interval;
    this.intervalChange.emit(interval);
  }

  ngOnDestroy(): void {
    this.resizeObserver?.disconnect();
    this.chart?.remove();
  }
}
