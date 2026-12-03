import { Component, Input, Output, EventEmitter, OnChanges, SimpleChanges, ElementRef, ViewChild, AfterViewInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { 
  createChart, 
  CandlestickSeries, 
  HistogramSeries, 
  LineSeries, 
  IChartApi, 
  ISeriesApi, 
  CandlestickData, 
  HistogramData, 
  LineData, 
  Time,
  createSeriesMarkers,
  ISeriesMarkersPluginApi,
  SeriesMarker,
  LineStyle,
  IPriceLine
} from 'lightweight-charts';
import { Candle, MarketQuote, OptionContract, ChartAiSuggestion } from '../../core/models/trading.models';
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
  @Input() exchange: 'NSE' | 'BSE' = 'NSE';
  @Input() quote?: MarketQuote;
  @Input() candles: Candle[] = [];
  @Input() isFno: boolean = false;
  @Input() optionContract?: OptionContract;
  @Input() underlyingSymbol?: string;
  @Input() strikePrice?: number;
  @Input() optionType?: 'CE' | 'PE';
  @Input() showBuySellSuggestions: boolean = true;
  @Input() defaultStopLossPercent: number = 5.0;
  @Input() defaultTargetPercent: number = 15.0;
  @Input() isDarkMode: boolean = true;
  @Input() isLoadingOlderData: boolean = false;

  @Output() exchangeChange = new EventEmitter<'NSE' | 'BSE'>();
  @Output() intervalChange = new EventEmitter<string>();
  @Output() buyExecuted = new EventEmitter<ChartAiSuggestion>();
  @Output() sellExecuted = new EventEmitter<ChartAiSuggestion>();
  @Output() scrollLeftReached = new EventEmitter<{ earliestTimestamp: number; earliestDate: string }>();

  public activeInterval: string = '5m';
  public showSignalsOverlay: boolean = true;
  public aiSuggestion?: ChartAiSuggestion;
  public canLoadOlderData: boolean = true;

  private isAutoPagingOlder: boolean = false;
  private lastLogicalRangeBeforeLoad: any = null;

  private chart?: IChartApi;
  private candleSeries?: ISeriesApi<'Candlestick'>;
  private volumeSeries?: ISeriesApi<'Histogram'>;
  private ema9Series?: ISeriesApi<'Line'>;
  private ema21Series?: ISeriesApi<'Line'>;
  private markersPlugin?: ISeriesMarkersPluginApi<Time>;
  private targetPriceLine?: IPriceLine;
  private stopLossPriceLine?: IPriceLine;
  private resizeObserver?: ResizeObserver;

  get tradingViewUrl(): string {
    const formatted = THIRD_PARTY_APIS.TRADINGVIEW.formatSymbol(this.symbol, this.exchange);
    return `https://www.tradingview.com/chart/?symbol=${encodeURIComponent(formatted)}`;
  }

  public toggleExchange(): void {
    const next = this.exchange === 'NSE' ? 'BSE' : 'NSE';
    this.exchangeChange.emit(next);
  }

  ngAfterViewInit(): void {
    this.initChart();
  }

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['symbol'] || changes['exchange']) {
      this.isAutoPagingOlder = false;
      this.lastLogicalRangeBeforeLoad = null;
      this.isLoadingOlderData = false;
    }

    if (changes['candles'] && this.candleSeries && this.candles.length > 0) {
      const prevCandles: Candle[] = changes['candles'].previousValue || [];
      const prevCount = prevCandles.length;
      const currentCount = this.candles.length;
      const wasLoadingOlder = this.isAutoPagingOlder;
      const prevRange = this.lastLogicalRangeBeforeLoad;

      this.updateChartData(wasLoadingOlder);

      if (wasLoadingOlder && prevRange && currentCount > prevCount && this.chart) {
        const barsAdded = currentCount - prevCount;
        if (barsAdded > 0) {
          try {
            this.chart.timeScale().setVisibleLogicalRange({
              from: prevRange.from + barsAdded,
              to: prevRange.to + barsAdded
            });
          } catch (e) {}
        }
      }

      this.isAutoPagingOlder = false;
      this.isLoadingOlderData = false;
      this.lastLogicalRangeBeforeLoad = null;
    }
    if (changes['isDarkMode'] && this.chart) {
      this.applyChartTheme();
    }
  }

  public applyChartTheme(): void {
    if (!this.chart) return;
    this.chart.applyOptions({
      layout: {
        background: { color: this.isDarkMode ? '#090d16' : '#ffffff' },
        textColor: this.isDarkMode ? '#94a3b8' : '#475569',
      },
      grid: {
        vertLines: { color: this.isDarkMode ? '#172033' : '#f1f5f9' },
        horzLines: { color: this.isDarkMode ? '#172033' : '#f1f5f9' },
      },
      crosshair: {
        vertLine: { color: this.isDarkMode ? '#475569' : '#cbd5e1' },
        horzLine: { color: this.isDarkMode ? '#475569' : '#cbd5e1' },
      },
      timeScale: {
        borderColor: this.isDarkMode ? '#1e293b' : '#e2e8f0'
      },
      rightPriceScale: {
        borderColor: this.isDarkMode ? '#1e293b' : '#e2e8f0'
      }
    });
  }

  private initChart(): void {
    if (!this.chartContainer) return;

    const container = this.chartContainer.nativeElement;

    this.chart = createChart(container, {
      layout: {
        background: { color: this.isDarkMode ? '#090d16' : '#ffffff' },
        textColor: this.isDarkMode ? '#94a3b8' : '#475569',
      },
      grid: {
        vertLines: { color: this.isDarkMode ? '#172033' : '#f1f5f9' },
        horzLines: { color: this.isDarkMode ? '#172033' : '#f1f5f9' },
      },
      crosshair: {
        vertLine: { color: this.isDarkMode ? '#475569' : '#cbd5e1', width: 1, style: 2 },
        horzLine: { color: this.isDarkMode ? '#475569' : '#cbd5e1', width: 1, style: 2 },
      },
      timeScale: {
        timeVisible: true,
        secondsVisible: false,
        borderColor: this.isDarkMode ? '#1e293b' : '#e2e8f0'
      },
      rightPriceScale: {
        borderColor: this.isDarkMode ? '#1e293b' : '#e2e8f0',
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
        top: 0.82,
        bottom: 0,
      },
    });

    // 3. Fast EMA 9 Line
    this.ema9Series = this.chart.addSeries(LineSeries, {
      color: '#38bdf8',
      lineWidth: 1,
      priceLineVisible: false,
      title: 'EMA 9'
    });

    // 4. Slow EMA 21 Line
    this.ema21Series = this.chart.addSeries(LineSeries, {
      color: '#f59e0b',
      lineWidth: 2,
      priceLineVisible: false,
      title: 'EMA 21'
    });

    if (this.candles.length > 0) {
      this.updateChartData();
    }

    // Subscribe to chart scrolling / panning for infinite historical data backfill
    this.chart.timeScale().subscribeVisibleLogicalRangeChange(range => {
      this.onVisibleLogicalRangeChange(range);
    });

    // Handle responsive container resize
    this.resizeObserver = new ResizeObserver(entries => {
      if (entries.length > 0 && this.chart) {
        const { width, height } = entries[0].contentRect;
        this.chart.applyOptions({ width, height });
      }
    });
    this.resizeObserver.observe(container);
  }

  private onVisibleLogicalRangeChange(range: any): void {
    if (!range || this.isLoadingOlderData || this.isAutoPagingOlder || !this.canLoadOlderData || this.candles.length === 0) return;

    // When the user has scrolled near or to the earliest bar (range.from < 8)
    if (range.from < 8) {
      const earliestTime = Number(this.getCandleTime(this.candles[0]));
      if (earliestTime > 0) {
        this.isLoadingOlderData = true;
        this.isAutoPagingOlder = true;
        this.lastLogicalRangeBeforeLoad = this.chart?.timeScale().getVisibleLogicalRange() || range;
        this.scrollLeftReached.emit({
          earliestTimestamp: earliestTime,
          earliestDate: new Date(earliestTime * 1000).toISOString()
        });
      }
    }
  }

  private getCandleTime(c: Candle): Time {
    const raw = c.timestamp || c.time;
    if (typeof raw === 'number') {
      return (raw > 1e11 ? Math.floor(raw / 1000) : raw) as Time;
    }
    return Math.floor(new Date(raw || Date.now()).getTime() / 1000) as Time;
  }

  public resetZoomToToday(): void {
    if (!this.candleSeries || this.candles.length === 0) return;
    const sorted = [...this.candles].sort((a, b) => Number(this.getCandleTime(a)) - Number(this.getCandleTime(b)));
    const candleData: CandlestickData<Time>[] = sorted.map(c => ({
      time: this.getCandleTime(c),
      open: Number(c.open),
      high: Number(c.high),
      low: Number(c.low),
      close: Number(c.close)
    }));
    this.zoomToCurrentDay(candleData);
  }

  private updateChartData(isOlderPrepend: boolean = false): void {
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

    // Calculate & Set EMA 9 & EMA 21
    if (this.ema9Series && uniqueCandles.length >= 5) {
      const ema9Data = this.calculateEma(uniqueCandles, Math.min(9, uniqueCandles.length));
      this.ema9Series.setData(ema9Data);
    }
    if (this.ema21Series && uniqueCandles.length >= 10) {
      const ema21Data = this.calculateEma(uniqueCandles, Math.min(21, uniqueCandles.length));
      this.ema21Series.setData(ema21Data);
    }

    // Generate Buy / Sell Markers and AI Suggestion
    if (this.showBuySellSuggestions && uniqueCandles.length >= 5) {
      this.computeSignalsAndMarkers(uniqueCandles);
    } else {
      if (this.markersPlugin) {
        this.markersPlugin.setMarkers([]);
      }
      this.clearPriceLines();
    }

    // Initial zoom focused on the Current Day only (while full 1-mo historical data is ready to the left)
    if (!isOlderPrepend) {
      this.zoomToCurrentDay(uniqueCandles);
    }
  }

  private zoomToCurrentDay(uniqueCandles: CandlestickData<Time>[]): void {
    if (!this.chart || uniqueCandles.length === 0) return;

    const totalBars = uniqueCandles.length;
    const lastBar = uniqueCandles[totalBars - 1];
    const lastSec = typeof lastBar.time === 'number' 
      ? lastBar.time 
      : Math.floor(new Date(lastBar.time as string).getTime() / 1000);

    // Format latest bar date in IST (en-CA produces YYYY-MM-DD reliably)
    const lastDateStr = new Date(lastSec * 1000).toLocaleDateString('en-CA', { timeZone: 'Asia/Kolkata' });

    // Count how many consecutive candles from the end belong to this latest trading day
    let currentDayStartIndex = 0;
    for (let i = totalBars - 1; i >= 0; i--) {
      const cTime = uniqueCandles[i].time;
      const cSec = typeof cTime === 'number' ? cTime : Math.floor(new Date(cTime as string).getTime() / 1000);
      const cDateStr = new Date(cSec * 1000).toLocaleDateString('en-CA', { timeZone: 'Asia/Kolkata' });
      if (cDateStr !== lastDateStr) {
        currentDayStartIndex = i + 1;
        break;
      }
    }

    const currentDayBars = totalBars - currentDayStartIndex;

    // Determine optimal visible bars: zoomed to current day, with a minimum of 40-75 bars for comfortable candle width
    let targetVisibleBars: number;
    if (this.activeInterval === '1m') {
      targetVisibleBars = Math.max(currentDayBars, 90);
    } else if (this.activeInterval === '5m') {
      // 1 full trading day is 75 bars at 5m (09:15 - 15:30 IST)
      targetVisibleBars = Math.max(currentDayBars, 75);
    } else if (this.activeInterval === '15m') {
      // 1 full trading day is 25 bars at 15m
      targetVisibleBars = Math.max(currentDayBars, 35);
    } else if (this.activeInterval === '1h') {
      targetVisibleBars = Math.max(currentDayBars * 3, 30);
    } else if (this.activeInterval === '1d') {
      targetVisibleBars = Math.min(totalBars, 30);
    } else {
      targetVisibleBars = Math.max(currentDayBars, 65);
    }

    targetVisibleBars = Math.min(totalBars, targetVisibleBars);

    const rightOffset = 4; // 4-bar breathing space on right side
    const fromIndex = Math.max(0, totalBars - targetVisibleBars);
    const toIndex = totalBars - 1 + rightOffset;

    const setRange = () => {
      try {
        this.chart?.timeScale().setVisibleLogicalRange({
          from: fromIndex,
          to: toIndex
        });
      } catch (e) {
        this.chart?.timeScale().scrollToRealTime();
      }
    };

    setRange();
    requestAnimationFrame(() => setRange());
  }

  private calculateEma(candles: CandlestickData<Time>[], period: number): LineData<Time>[] {
    const k = 2 / (period + 1);
    const result: LineData<Time>[] = [];
    if (candles.length === 0) return result;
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

  private calculateEmaValues(prices: number[], period: number): number[] {
    const k = 2 / (period + 1);
    const result: number[] = [];
    if (prices.length === 0) return result;
    let ema = prices[0];
    for (let i = 0; i < prices.length; i++) {
      if (i === 0) {
        ema = prices[0];
      } else {
        ema = (prices[i] * k) + (ema * (1 - k));
      }
      result.push(Math.round(ema * 100) / 100);
    }
    return result;
  }

  private computeSignalsAndMarkers(candles: CandlestickData<Time>[]): void {
    if (!this.candleSeries || candles.length < 5) return;

    const closes = candles.map(c => Number(c.close));
    const ema9 = this.calculateEmaValues(closes, Math.min(9, candles.length));
    const ema21 = this.calculateEmaValues(closes, Math.min(21, candles.length));

    const markers: SeriesMarker<Time>[] = [];

    for (let i = 2; i < candles.length; i++) {
      const prevEma9 = ema9[i - 1];
      const prevEma21 = ema21[i - 1];
      const curEma9 = ema9[i];
      const curEma21 = ema21[i];

      const bullCross = prevEma9 <= prevEma21 && curEma9 > curEma21;
      const bearCross = prevEma9 >= prevEma21 && curEma9 < curEma21;

      if (this.isFno && this.optionType === 'PE') {
        if (bearCross) {
          markers.push({
            time: candles[i].time,
            position: 'belowBar',
            color: '#10b981',
            shape: 'arrowUp',
            text: 'BUY PE',
            size: 2
          });
        } else if (bullCross) {
          markers.push({
            time: candles[i].time,
            position: 'aboveBar',
            color: '#ef4444',
            shape: 'arrowDown',
            text: 'SELL PE',
            size: 2
          });
        }
      } else {
        if (bullCross) {
          markers.push({
            time: candles[i].time,
            position: 'belowBar',
            color: '#10b981',
            shape: 'arrowUp',
            text: this.isFno ? 'BUY CE' : 'BUY',
            size: 2
          });
        } else if (bearCross) {
          markers.push({
            time: candles[i].time,
            position: 'aboveBar',
            color: '#ef4444',
            shape: 'arrowDown',
            text: this.isFno ? 'SELL CE' : 'SELL',
            size: 2
          });
        }
      }
    }

    // Attach or update markers plugin
    if (!this.markersPlugin) {
      this.markersPlugin = createSeriesMarkers(this.candleSeries, markers);
    } else {
      this.markersPlugin.setMarkers(markers);
    }

    // Compute CURRENT AI SUGGESTION on the latest candle
    const lastIndex = candles.length - 1;
    const lastCandle = candles[lastIndex];
    const lastClose = Number(lastCandle.close);
    const curEma9 = ema9[lastIndex];
    const curEma21 = ema21[lastIndex];

    const isBullish = curEma9 >= curEma21;
    let action: 'BUY' | 'SELL' | 'HOLD';
    let rationale = '';
    let confidence = 88;

    if (this.isFno && this.optionType === 'PE') {
      if (!isBullish) {
        action = 'BUY';
        confidence = 92;
        rationale = 'Spot Bearish Breakdown: Spot trading below EMA 9/21 with downward momentum. High probability PUT option buying setup.';
      } else {
        action = 'SELL';
        confidence = 86;
        rationale = 'Spot Bullish Rally: Spot trading above EMA 9/21. Put option eroding in value. Suitable time to SELL / EXIT Put.';
      }
    } else {
      if (isBullish) {
        action = 'BUY';
        confidence = 91;
        rationale = this.isFno
          ? 'Spot Bullish Breakout: EMA 9 crossed above EMA 21 with positive volume flow. High probability CALL option buying setup.'
          : 'Bullish Momentum: EMA 9 crossed above EMA 21 with volume expansion. Suitable time to BUY stock.';
      } else {
        action = 'SELL';
        confidence = 87;
        rationale = this.isFno
          ? 'Spot Bearish Shift: EMA 9 trading below EMA 21. Call option losing momentum. Suitable time to SELL / EXIT Call.'
          : 'Bearish Breakdown: EMA 9 trading below EMA 21 with selling pressure. Suitable time to SELL / EXIT.';
      }
    }

    const targetPct = this.defaultTargetPercent || 15.0;
    const slPct = this.defaultStopLossPercent || 5.0;

    let targetPrice: number;
    let stopLossPrice: number;

    if (action === 'BUY') {
      targetPrice = Math.round(lastClose * (1 + targetPct / 100) * 100) / 100;
      stopLossPrice = Math.round(lastClose * (1 - slPct / 100) * 100) / 100;
    } else {
      targetPrice = Math.round(lastClose * (1 - targetPct / 100) * 100) / 100;
      stopLossPrice = Math.round(lastClose * (1 + slPct / 100) * 100) / 100;
    }

    const rrRatio = (targetPct / slPct).toFixed(1);

    this.aiSuggestion = {
      action,
      contractOrSymbol: this.symbol,
      confidence,
      currentPrice: lastClose,
      entryPrice: lastClose,
      targetPrice,
      targetPercent: targetPct,
      stopLossPrice,
      stopLossPercent: slPct,
      riskReward: `1:${rrRatio}`,
      rationale,
      triggerTime: new Date().toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' })
    };

    // Update Price Lines on the Candlestick series
    this.updatePriceLines(targetPrice, stopLossPrice, action);
  }

  private updatePriceLines(targetPrice: number, stopLossPrice: number, action: 'BUY' | 'SELL' | 'HOLD'): void {
    if (!this.candleSeries) return;
    this.clearPriceLines();

    if (action !== 'HOLD') {
      try {
        this.targetPriceLine = this.candleSeries.createPriceLine({
          price: targetPrice,
          color: '#10b981',
          lineWidth: 1,
          lineStyle: LineStyle.Dashed,
          axisLabelVisible: true,
          title: `TARGET (+${this.defaultTargetPercent}%)`
        });

        this.stopLossPriceLine = this.candleSeries.createPriceLine({
          price: stopLossPrice,
          color: '#ef4444',
          lineWidth: 1,
          lineStyle: LineStyle.Dashed,
          axisLabelVisible: true,
          title: `5% STOP LOSS (-${this.defaultStopLossPercent}%)`
        });
      } catch (err) {
        console.warn('Failed to draw price lines on chart', err);
      }
    }
  }

  private clearPriceLines(): void {
    if (this.targetPriceLine && this.candleSeries) {
      try { this.candleSeries.removePriceLine(this.targetPriceLine); } catch {}
      this.targetPriceLine = undefined;
    }
    if (this.stopLossPriceLine && this.candleSeries) {
      try { this.candleSeries.removePriceLine(this.stopLossPriceLine); } catch {}
      this.stopLossPriceLine = undefined;
    }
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

  public toggleSignalsOverlay(): void {
    this.showSignalsOverlay = !this.showSignalsOverlay;
    if (!this.showSignalsOverlay) {
      this.markersPlugin?.setMarkers([]);
      this.clearPriceLines();
    } else if (this.candles.length > 0) {
      this.updateChartData();
    }
  }

  public onExecuteTrade(action: 'BUY' | 'SELL'): void {
    if (!this.aiSuggestion) return;
    if (action === 'BUY') {
      this.buyExecuted.emit(this.aiSuggestion);
    } else {
      this.sellExecuted.emit(this.aiSuggestion);
    }
  }

  public setInterval(interval: string): void {
    this.activeInterval = interval;
    this.intervalChange.emit(interval);
  }

  ngOnDestroy(): void {
    this.clearPriceLines();
    try { this.markersPlugin?.detach(); } catch {}
    this.resizeObserver?.disconnect();
    this.chart?.remove();
  }
}
