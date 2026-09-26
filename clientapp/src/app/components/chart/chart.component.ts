import { Component, Input, OnChanges, SimpleChanges, ElementRef, ViewChild, AfterViewInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MarketQuote } from '../../core/models/trading.models';
import { THIRD_PARTY_APIS } from '../../core/constants/third-party-api.constants';

declare const TradingView: any;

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
  @Input() candles: any[] = [];

  public activeInterval: string = THIRD_PARTY_APIS.TRADINGVIEW.DEFAULT_INTERVAL;
  public containerId: string = 'tradingview_widget_box';
  private widgetInstance: any = null;

  public updateLiveCandle(_candle: any): void {
    // TradingView Advanced Widget streams live ticks directly from its exchange feed
  }

  ngAfterViewInit(): void {
    this.ensureScriptAndRender();
  }

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['symbol'] && !changes['symbol'].firstChange) {
      this.ensureScriptAndRender();
    }
  }

  public setInterval(interval: string): void {
    this.activeInterval = interval;
    this.ensureScriptAndRender();
  }

  private ensureScriptAndRender(): void {
    if (typeof TradingView !== 'undefined') {
      this.renderWidget();
    } else {
      const existing = document.getElementById('tv-script-tag');
      if (!existing) {
        const script = document.createElement('script');
        script.id = 'tv-script-tag';
        script.type = 'text/javascript';
        script.src = THIRD_PARTY_APIS.TRADINGVIEW.WIDGET_SCRIPT_URL;
        script.async = true;
        script.onload = () => this.renderWidget();
        document.head.appendChild(script);
      } else {
        existing.addEventListener('load', () => this.renderWidget());
      }
    }
  }

  private renderWidget(): void {
    const el = document.getElementById(this.containerId);
    if (el) {
      el.innerHTML = '';
    }

    const formattedSymbol = THIRD_PARTY_APIS.TRADINGVIEW.formatSymbol(this.symbol);

    try {
      this.widgetInstance = new TradingView.widget({
        autosize: true,
        symbol: formattedSymbol,
        interval: this.activeInterval,
        timezone: THIRD_PARTY_APIS.TRADINGVIEW.DEFAULT_TIMEZONE,
        theme: THIRD_PARTY_APIS.TRADINGVIEW.DEFAULT_THEME,
        style: '1', // Candlestick chart
        locale: THIRD_PARTY_APIS.TRADINGVIEW.LOCALE,
        toolbar_bg: '#090d16',
        enable_publishing: false,
        hide_top_toolbar: false,
        hide_legend: false,
        save_image: false,
        container_id: this.containerId,
        studies: [...THIRD_PARTY_APIS.TRADINGVIEW.STUDIES],
        allow_symbol_change: true,
        withdateranges: true,
        details: true,
        hotlist: false,
        calendar: false,
        show_popup_button: true,
        popup_width: '1000',
        popup_height: '650',
        overrides: {
          'paneProperties.background': '#090d16',
          'paneProperties.vertGridProperties.color': '#172033',
          'paneProperties.horzGridProperties.color': '#172033',
          'symbolWatermarkProperties.transparency': 90,
          'scalesProperties.textColor': '#94a3b8'
        }
      });
    } catch (err) {
      console.warn('TradingView Widget Render Exception:', err);
    }
  }

  ngOnDestroy(): void {
    this.widgetInstance = null;
  }
}
