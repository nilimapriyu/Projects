import { Injectable } from '@angular/core';

export interface DocSection {
  id: string;
  title: string;
  icon: string;
  badge?: string;
  summary: string;
  contentHtml: string;
  diagramSvg?: string;
}

@Injectable({
  providedIn: 'root'
})
export class DocumentationService {

  // --- SVG DIAGRAM 1: HIGH LEVEL ARCHITECTURE ---
  readonly architectureDiagramSvg: string = `
<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 950 560" width="100%" height="auto" style="max-width: 950px; background: #0b1120; border-radius: 8px; font-family: 'Inter', -apple-system, sans-serif;">
  <defs>
    <linearGradient id="gradClient" x1="0%" y1="0%" x2="100%" y2="100%">
      <stop offset="0%" stop-color="#1e3a8a"/>
      <stop offset="100%" stop-color="#0284c7"/>
    </linearGradient>
    <linearGradient id="gradServer" x1="0%" y1="0%" x2="100%" y2="100%">
      <stop offset="0%" stop-color="#312e81"/>
      <stop offset="100%" stop-color="#6366f1"/>
    </linearGradient>
    <linearGradient id="gradEngine" x1="0%" y1="0%" x2="100%" y2="100%">
      <stop offset="0%" stop-color="#064e3b"/>
      <stop offset="100%" stop-color="#10b981"/>
    </linearGradient>
    <linearGradient id="gradAI" x1="0%" y1="0%" x2="100%" y2="100%">
      <stop offset="0%" stop-color="#701a75"/>
      <stop offset="100%" stop-color="#d946ef"/>
    </linearGradient>
    <linearGradient id="gradBroker" x1="0%" y1="0%" x2="100%" y2="100%">
      <stop offset="0%" stop-color="#7c2d12"/>
      <stop offset="100%" stop-color="#ea580c"/>
    </linearGradient>
    <filter id="shadow" x="-5%" y="-5%" width="110%" height="115%">
      <feDropShadow dx="0" dy="4" stdDeviation="6" flood-color="#000" flood-opacity="0.5"/>
    </filter>
  </defs>

  <!-- Title -->
  <text x="475" y="35" text-anchor="middle" fill="#f8fafc" font-size="18" font-weight="800" letter-spacing="1">TRADEPULSE AI — END-TO-END SYSTEM ARCHITECTURE</text>
  <text x="475" y="55" text-anchor="middle" fill="#94a3b8" font-size="12">Angular 18 SPA • ASP.NET Core 9 Web API • SignalR Realtime Hub • SmartAPI Gateway</text>

  <!-- TIER 1: FRONTEND CLIENT TIER -->
  <rect x="30" y="80" width="260" height="440" rx="10" fill="#0f172a" stroke="#1e293b" stroke-width="2" filter="url(#shadow)"/>
  <rect x="30" y="80" width="260" height="42" rx="10" fill="url(#gradClient)"/>
  <text x="160" y="106" text-anchor="middle" fill="#ffffff" font-size="14" font-weight="700">🖥️ CLIENT TIER (Angular 18)</text>
  
  <rect x="45" y="135" width="230" height="45" rx="6" fill="#1e293b" stroke="#334155"/>
  <text x="60" y="155" fill="#38bdf8" font-size="11" font-weight="700">Equity Stocks Hub</text>
  <text x="60" y="170" fill="#94a3b8" font-size="10">Watchlist • NSE/BSE Switch • Ticks</text>

  <rect x="45" y="190" width="230" height="45" rx="6" fill="#1e293b" stroke="#334155"/>
  <text x="60" y="210" fill="#38bdf8" font-size="11" font-weight="700">TradingView Charts</text>
  <text x="60" y="225" fill="#94a3b8" font-size="10">Candlesticks • EMA 9/21 • RSI • 1M History</text>

  <rect x="45" y="245" width="230" height="45" rx="6" fill="#1e293b" stroke="#334155"/>
  <text x="60" y="265" fill="#fbbf24" font-size="11" font-weight="700">F&amp;O Options Desk</text>
  <text x="60" y="280" fill="#94a3b8" font-size="10">Chain Matrix • Greeks • PCR • Strike Ladder</text>

  <rect x="45" y="300" width="230" height="45" rx="6" fill="#1e293b" stroke="#334155"/>
  <text x="60" y="320" fill="#a78bfa" font-size="11" font-weight="700">Market Replay Emulator</text>
  <text x="60" y="335" fill="#94a3b8" font-size="10">Candle-by-Candle • Speed • Auto Buy/Sell</text>

  <rect x="45" y="355" width="230" height="45" rx="6" fill="#1e293b" stroke="#334155"/>
  <text x="60" y="375" fill="#34d399" font-size="11" font-weight="700">Historical Trades &amp; Signals</text>
  <text x="60" y="390" fill="#94a3b8" font-size="10">Hover Rationale • Multi-column Excel Export</text>

  <rect x="45" y="410" width="230" height="45" rx="6" fill="#1e293b" stroke="#334155"/>
  <text x="60" y="430" fill="#e879f9" font-size="11" font-weight="700">AI Copilot &amp; Global State</text>
  <text x="60" y="445" fill="#94a3b8" font-size="10">Stance Drawer • Test/Live Sync • Themes</text>

  <!-- CONNECTOR 1 -->
  <path d="M 290 300 L 350 300" stroke="#38bdf8" stroke-width="3" stroke-dasharray="6,4"/>
  <polygon points="350,296 360,300 350,304" fill="#38bdf8"/>
  <text x="325" y="285" text-anchor="middle" fill="#38bdf8" font-size="10" font-weight="700">WSS / JSON</text>

  <!-- TIER 2: SIGNALR & API GATEWAY -->
  <rect x="360" y="80" width="250" height="440" rx="10" fill="#0f172a" stroke="#1e293b" stroke-width="2" filter="url(#shadow)"/>
  <rect x="360" y="80" width="250" height="42" rx="10" fill="url(#gradServer)"/>
  <text x="485" y="106" text-anchor="middle" fill="#ffffff" font-size="14" font-weight="700">⚡ API &amp; SIGNALR HUB (.NET 9)</text>

  <rect x="375" y="135" width="220" height="45" rx="6" fill="#1e1b4b" stroke="#4338ca"/>
  <text x="390" y="155" fill="#a5b4fc" font-size="11" font-weight="700">TradingHub (SignalR WSS)</text>
  <text x="390" y="170" fill="#94a3b8" font-size="10">Live Ticks • Order Fills • P&amp;L Stream</text>

  <rect x="375" y="190" width="220" height="45" rx="6" fill="#1e1b4b" stroke="#4338ca"/>
  <text x="390" y="210" fill="#a5b4fc" font-size="11" font-weight="700">TradingControllers (REST)</text>
  <text x="390" y="225" fill="#94a3b8" font-size="10">Orders • Mode Toggle • SquareOff All</text>

  <rect x="375" y="245" width="220" height="45" rx="6" fill="#1e1b4b" stroke="#4338ca"/>
  <text x="390" y="265" fill="#a5b4fc" font-size="11" font-weight="700">FnoController &amp; Engine</text>
  <text x="390" y="280" fill="#94a3b8" font-size="10">Index Chains • Greeks • PCR • Presets</text>

  <rect x="375" y="300" width="220" height="45" rx="6" fill="#1e1b4b" stroke="#4338ca"/>
  <text x="390" y="320" fill="#a5b4fc" font-size="11" font-weight="700">EmulatorController</text>
  <text x="390" y="335" fill="#94a3b8" font-size="10">Tick Generator • Step Replay • Auto SL</text>

  <rect x="375" y="355" width="220" height="45" rx="6" fill="#1e1b4b" stroke="#4338ca"/>
  <text x="390" y="375" fill="#a5b4fc" font-size="11" font-weight="700">AiCopilotController</text>
  <text x="390" y="390" fill="#94a3b8" font-size="10">Market Stance Engine • Alert Recoms</text>

  <rect x="375" y="410" width="220" height="45" rx="6" fill="#1e1b4b" stroke="#4338ca"/>
  <text x="390" y="430" fill="#a5b4fc" font-size="11" font-weight="700">HistoricalDataController</text>
  <text x="390" y="445" fill="#94a3b8" font-size="10">1-Month Candles • Excel/CSV Exporter</text>

  <!-- CONNECTOR 2 -->
  <path d="M 610 300 L 670 300" stroke="#10b981" stroke-width="3" stroke-dasharray="6,4"/>
  <polygon points="670,296 680,300 670,304" fill="#10b981"/>
  <text x="645" y="285" text-anchor="middle" fill="#10b981" font-size="10" font-weight="700">Internal Bus</text>

  <!-- TIER 3: ENGINES & EXECUTION GATEWAY -->
  <rect x="680" y="80" width="240" height="440" rx="10" fill="#0f172a" stroke="#1e293b" stroke-width="2" filter="url(#shadow)"/>
  <rect x="680" y="80" width="240" height="42" rx="10" fill="url(#gradEngine)"/>
  <text x="800" y="106" text-anchor="middle" fill="#ffffff" font-size="14" font-weight="700">🛡️ CORE ENGINES &amp; BROKER</text>

  <rect x="695" y="135" width="210" height="50" rx="6" fill="#064e3b" stroke="#059669"/>
  <text x="710" y="155" fill="#6ee7b7" font-size="11" font-weight="700">TradingEngine (Execution)</text>
  <text x="710" y="172" fill="#d1fae5" font-size="10">Multi-Symbol Loop • Strategy Eval</text>

  <rect x="695" y="195" width="210" height="50" rx="6" fill="#064e3b" stroke="#059669"/>
  <text x="710" y="215" fill="#6ee7b7" font-size="11" font-weight="700">RiskManager &amp; Guardrails</text>
  <text x="710" y="232" fill="#d1fae5" font-size="10">5% Default SL • Capital Limits • Panic</text>

  <rect x="695" y="255" width="210" height="50" rx="6" fill="#064e3b" stroke="#059669"/>
  <text x="710" y="275" fill="#6ee7b7" font-size="11" font-weight="700">Technical Indicator Matrix</text>
  <text x="710" y="292" fill="#d1fae5" font-size="10">EMA 9/21 • RSI 14 • SuperTrend • PCR</text>

  <rect x="695" y="315" width="210" height="50" rx="6" fill="url(#gradAI)" stroke="#c084fc"/>
  <text x="710" y="335" fill="#ffffff" font-size="11" font-weight="700">AI Stance &amp; Sentiment</text>
  <text x="710" y="352" fill="#fdf4ff" font-size="10">Bullish / Bearish / Bypass Reasoning</text>

  <rect x="695" y="375" width="210" height="65" rx="6" fill="url(#gradBroker)" stroke="#fb923c"/>
  <text x="710" y="395" fill="#ffffff" font-size="11" font-weight="700">Execution Gateways</text>
  <text x="710" y="412" fill="#ffedd5" font-size="10">🧪 Paper Simulator (Virtual ₹10L)</text>
  <text x="710" y="428" fill="#ffedd5" font-size="10">🔴 Angel One SmartAPI (Live Money)</text>

  <!-- Bottom Badges -->
  <rect x="30" y="530" width="890" height="22" rx="4" fill="#1e293b"/>
  <text x="475" y="545" text-anchor="middle" fill="#94a3b8" font-size="10">Continuous Realtime Synchronization • Sub-millisecond Risk Pre-flight Checks • Multi-Exchange NSE/BSE Equities &amp; Derivatives</text>
</svg>
`;

  // --- SVG DIAGRAM 2: TRADING LIFECYCLE FLOW ---
  readonly projectFlowDiagramSvg: string = `
<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 950 480" width="100%" height="auto" style="max-width: 950px; background: #0b1120; border-radius: 8px; font-family: 'Inter', -apple-system, sans-serif;">
  <defs>
    <linearGradient id="flowGrad1" x1="0%" y1="0%" x2="100%" y2="0%">
      <stop offset="0%" stop-color="#0284c7"/>
      <stop offset="100%" stop-color="#3b82f6"/>
    </linearGradient>
    <linearGradient id="flowGrad2" x1="0%" y1="0%" x2="100%" y2="0%">
      <stop offset="0%" stop-color="#8b5cf6"/>
      <stop offset="100%" stop-color="#6366f1"/>
    </linearGradient>
    <linearGradient id="flowGrad3" x1="0%" y1="0%" x2="100%" y2="0%">
      <stop offset="0%" stop-color="#059669"/>
      <stop offset="100%" stop-color="#10b981"/>
    </linearGradient>
    <linearGradient id="flowGrad4" x1="0%" y1="0%" x2="100%" y2="0%">
      <stop offset="0%" stop-color="#d97706"/>
      <stop offset="100%" stop-color="#f59e0b"/>
    </linearGradient>
    <linearGradient id="flowGrad5" x1="0%" y1="0%" x2="100%" y2="0%">
      <stop offset="0%" stop-color="#dc2626"/>
      <stop offset="100%" stop-color="#ef4444"/>
    </linearGradient>
  </defs>

  <text x="475" y="32" text-anchor="middle" fill="#f8fafc" font-size="18" font-weight="800">AUTOMATED TRADING &amp; SIGNAL EXECUTION LIFECYCLE</text>
  <text x="475" y="52" text-anchor="middle" fill="#94a3b8" font-size="12">From Market Data Tick Ingestion to Risk Filtering, Execution, and Auto-Exits</text>

  <!-- STEP 1 -->
  <g transform="translate(40, 80)">
    <rect width="160" height="90" rx="8" fill="#1e293b" stroke="#38bdf8" stroke-width="2"/>
    <rect width="160" height="26" rx="8" fill="url(#flowGrad1)"/>
    <text x="80" y="18" text-anchor="middle" fill="#fff" font-size="11" font-weight="800">1. TICK INGESTION</text>
    <text x="15" y="44" fill="#cbd5e1" font-size="10">• NSE/BSE Equity feed</text>
    <text x="15" y="60" fill="#cbd5e1" font-size="10">• NIFTY/BANKNIFTY spot</text>
    <text x="15" y="76" fill="#cbd5e1" font-size="10">• WebSocket stream</text>
  </g>

  <!-- ARROW 1 -->
  <path d="M 200 125 L 225 125" stroke="#38bdf8" stroke-width="3"/>
  <polygon points="225,121 233,125 225,129" fill="#38bdf8"/>

  <!-- STEP 2 -->
  <g transform="translate(235, 80)">
    <rect width="160" height="90" rx="8" fill="#1e293b" stroke="#818cf8" stroke-width="2"/>
    <rect width="160" height="26" rx="8" fill="url(#flowGrad2)"/>
    <text x="80" y="18" text-anchor="middle" fill="#fff" font-size="11" font-weight="800">2. TECHNICAL MATRIX</text>
    <text x="15" y="44" fill="#cbd5e1" font-size="10">• EMA 9 &amp; 21 crossover</text>
    <text x="15" y="60" fill="#cbd5e1" font-size="10">• RSI(14) momentum</text>
    <text x="15" y="76" fill="#cbd5e1" font-size="10">• SuperTrend &amp; PCR</text>
  </g>

  <!-- ARROW 2 -->
  <path d="M 395 125 L 420 125" stroke="#818cf8" stroke-width="3"/>
  <polygon points="420,121 428,125 420,129" fill="#818cf8"/>

  <!-- STEP 3 -->
  <g transform="translate(430, 80)">
    <rect width="160" height="90" rx="8" fill="#1e293b" stroke="#34d399" stroke-width="2"/>
    <rect width="160" height="26" rx="8" fill="url(#flowGrad3)"/>
    <text x="80" y="18" text-anchor="middle" fill="#fff" font-size="11" font-weight="800">3. SIGNAL GENERATOR</text>
    <text x="15" y="44" fill="#cbd5e1" font-size="10">• BUY CALL / BUY PUT</text>
    <text x="15" y="60" fill="#cbd5e1" font-size="10">• Target &amp; SL calculated</text>
    <text x="15" y="76" fill="#cbd5e1" font-size="10">• Confidence score</text>
  </g>

  <!-- ARROW 3 -->
  <path d="M 590 125 L 615 125" stroke="#34d399" stroke-width="3"/>
  <polygon points="615,121 623,125 615,129" fill="#34d399"/>

  <!-- STEP 4: RISK GUARD -->
  <g transform="translate(625, 80)">
    <rect width="160" height="90" rx="8" fill="#1e293b" stroke="#fbbf24" stroke-width="2"/>
    <rect width="160" height="26" rx="8" fill="url(#flowGrad4)"/>
    <text x="80" y="18" text-anchor="middle" fill="#fff" font-size="11" font-weight="800">4. RISK PRE-FLIGHT</text>
    <text x="15" y="44" fill="#fde68a" font-size="10">• Capital limit check</text>
    <text x="15" y="60" fill="#fde68a" font-size="10">• Max loss tolerance</text>
    <text x="15" y="76" fill="#fde68a" font-size="10">• Global Test/Live gate</text>
  </g>

  <!-- ARROW 4 -->
  <path d="M 785 125 L 810 125" stroke="#fbbf24" stroke-width="3"/>
  <polygon points="810,121 818,125 810,129" fill="#fbbf24"/>

  <!-- STEP 5: ORDER EXECUTION -->
  <g transform="translate(820, 80)">
    <rect width="100" height="90" rx="8" fill="#1e293b" stroke="#f87171" stroke-width="2"/>
    <rect width="100" height="26" rx="8" fill="url(#flowGrad5)"/>
    <text x="50" y="18" text-anchor="middle" fill="#fff" font-size="11" font-weight="800">5. ORDER</text>
    <text x="10" y="48" fill="#cbd5e1" font-size="10">Paper fill</text>
    <text x="10" y="64" fill="#94a3b8" font-size="10">or SmartAPI</text>
    <text x="10" y="78" fill="#34d399" font-size="10">Live fill</text>
  </g>

  <!-- DOWNWARD BRANCHING & MONITORING CYCLE -->
  <path d="M 870 170 L 870 240 L 120 240 L 120 280" stroke="#64748b" stroke-width="2" stroke-dasharray="6,4" fill="none"/>
  <polygon points="116,280 120,290 124,280" fill="#64748b"/>
  <text x="500" y="232" text-anchor="middle" fill="#94a3b8" font-size="11" font-weight="600">POSITION ENTERED → ACTIVE REAL-TIME MONITORING LOOP</text>

  <!-- MONITORING TILES (LOWER ROW) -->
  <g transform="translate(40, 290)">
    <rect width="260" height="150" rx="8" fill="#0f172a" stroke="#1e293b" stroke-width="1.5"/>
    <rect width="260" height="30" rx="8" fill="#1e293b"/>
    <text x="130" y="20" text-anchor="middle" fill="#38bdf8" font-size="12" font-weight="700">🎯 DYNAMIC TRAILING TARGET</text>
    <text x="15" y="55" fill="#cbd5e1" font-size="11">• Real-time LTP tick polling</text>
    <text x="15" y="75" fill="#cbd5e1" font-size="11">• Trailing stop-loss ratcheting</text>
    <text x="15" y="95" fill="#cbd5e1" font-size="11">• Profit target lock-in</text>
    <text x="15" y="115" fill="#cbd5e1" font-size="11">• AI Copilot dynamic sentiment</text>
    <text x="15" y="135" fill="#34d399" font-size="11" font-weight="700">✓ Auto profit taking on target</text>
  </g>

  <g transform="translate(345, 290)">
    <rect width="260" height="150" rx="8" fill="#0f172a" stroke="#ef4444" stroke-width="1.5"/>
    <rect width="260" height="30" rx="8" fill="#7f1d1d"/>
    <text x="130" y="20" text-anchor="middle" fill="#fca5a5" font-size="12" font-weight="700">🛡️ 5% DEFAULT STOP-LOSS</text>
    <text x="15" y="55" fill="#cbd5e1" font-size="11">• Strict default 5% hard floor</text>
    <text x="15" y="75" fill="#cbd5e1" font-size="11">• Pre-calculated on order fill</text>
    <text x="15" y="95" fill="#cbd5e1" font-size="11">• No emotional hesitation</text>
    <text x="15" y="115" fill="#cbd5e1" font-size="11">• Automatic market square-off</text>
    <text x="15" y="135" fill="#f87171" font-size="11" font-weight="700">⚠ Immediate capital protection</text>
  </g>

  <g transform="translate(650, 290)">
    <rect width="260" height="150" rx="8" fill="#0f172a" stroke="#10b981" stroke-width="1.5"/>
    <rect width="260" height="30" rx="8" fill="#064e3b"/>
    <text x="130" y="20" text-anchor="middle" fill="#6ee7b7" font-size="12" font-weight="700">📊 P&amp;L LOGGING &amp; EXCEL</text>
    <text x="15" y="55" fill="#cbd5e1" font-size="11">• Real-time day P&amp;L tracking</text>
    <text x="15" y="75" fill="#cbd5e1" font-size="11">• Signal &amp; trade archive log</text>
    <text x="15" y="95" fill="#cbd5e1" font-size="11">• Hover rationale details stored</text>
    <text x="15" y="115" fill="#cbd5e1" font-size="11">• Multi-column Excel download</text>
    <text x="15" y="135" fill="#60a5fa" font-size="11" font-weight="700">📈 Tax &amp; audit compliant records</text>
  </g>
</svg>
`;

  // --- SVG DIAGRAM 3: EMULATOR REPLAY WORKFLOW ---
  readonly emulatorWorkflowSvg: string = `
<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 950 420" width="100%" height="auto" style="max-width: 950px; background: #0b1120; border-radius: 8px; font-family: 'Inter', -apple-system, sans-serif;">
  <text x="475" y="32" text-anchor="middle" fill="#f8fafc" font-size="18" font-weight="800">MARKET REPLAY EMULATOR WORKFLOW (TIME-TRAVEL ENGINE)</text>
  <text x="475" y="52" text-anchor="middle" fill="#94a3b8" font-size="12">1-Month Historical Ingestion • Sequential Candle Generator • Auto Signal Firing &amp; Execution</text>

  <!-- PROCESS BOX 1 -->
  <g transform="translate(30, 85)">
    <rect width="200" height="130" rx="8" fill="#131d33" stroke="#38bdf8" stroke-width="1.5"/>
    <rect width="200" height="28" rx="8" fill="#0284c7"/>
    <text x="100" y="19" text-anchor="middle" fill="#fff" font-size="11" font-weight="700">📅 1. DATE &amp; TIMEFRAME</text>
    <text x="12" y="52" fill="#cbd5e1" font-size="10">• Pick Target Date (e.g. 20th)</text>
    <text x="12" y="70" fill="#cbd5e1" font-size="10">• Select Interval (1m, 5m, 15m)</text>
    <text x="12" y="88" fill="#cbd5e1" font-size="10">• Select Stock or Index (NIFTY)</text>
    <text x="12" y="108" fill="#38bdf8" font-size="10">• 1-Month buffer preloaded</text>
  </g>

  <!-- ARROW 1 -->
  <path d="M 230 150 L 265 150" stroke="#38bdf8" stroke-width="3"/>
  <polygon points="265,146 275,150 265,154" fill="#38bdf8"/>

  <!-- PROCESS BOX 2 -->
  <g transform="translate(275, 85)">
    <rect width="200" height="130" rx="8" fill="#131d33" stroke="#818cf8" stroke-width="1.5"/>
    <rect width="200" height="28" rx="8" fill="#4f46e5"/>
    <text x="100" y="19" text-anchor="middle" fill="#fff" font-size="11" font-weight="700">⏱️ 2. STEP/PLAY STREAM</text>
    <text x="12" y="52" fill="#cbd5e1" font-size="10">• Candle-by-candle playback</text>
    <text x="12" y="70" fill="#cbd5e1" font-size="10">• Speed toggles (1x, 2x, 5x, 10x)</text>
    <text x="12" y="88" fill="#cbd5e1" font-size="10">• Pause &amp; manual single-step</text>
    <text x="12" y="108" fill="#a5b4fc" font-size="10">• Lightweight Charts update</text>
  </g>

  <!-- ARROW 2 -->
  <path d="M 475 150 L 510 150" stroke="#818cf8" stroke-width="3"/>
  <polygon points="510,146 520,150 510,154" fill="#818cf8"/>

  <!-- PROCESS BOX 3 -->
  <g transform="translate(520, 85)">
    <rect width="200" height="130" rx="8" fill="#131d33" stroke="#fbbf24" stroke-width="1.5"/>
    <rect width="200" height="28" rx="8" fill="#d97706"/>
    <text x="100" y="19" text-anchor="middle" fill="#fff" font-size="11" font-weight="700">🔔 3. REALTIME ALERTS</text>
    <text x="12" y="52" fill="#cbd5e1" font-size="10">• Indicator threshold triggers</text>
    <text x="12" y="70" fill="#cbd5e1" font-size="10">• Suitable Buy / Sell detection</text>
    <text x="12" y="88" fill="#cbd5e1" font-size="10">• Floating alert card pop-up</text>
    <text x="12" y="108" fill="#fde68a" font-size="10">• Target Profit &amp; SL calculated</text>
  </g>

  <!-- ARROW 3 -->
  <path d="M 720 150 L 755 150" stroke="#fbbf24" stroke-width="3"/>
  <polygon points="755,146 765,150 755,154" fill="#fbbf24"/>

  <!-- PROCESS BOX 4 -->
  <g transform="translate(765, 85)">
    <rect width="155" height="130" rx="8" fill="#131d33" stroke="#34d399" stroke-width="1.5"/>
    <rect width="155" height="28" rx="8" fill="#059669"/>
    <text x="77" y="19" text-anchor="middle" fill="#fff" font-size="11" font-weight="700">⚡ 4. AUTO EXECUTION</text>
    <text x="10" y="52" fill="#cbd5e1" font-size="10">• User Approval Mode</text>
    <text x="10" y="70" fill="#cbd5e1" font-size="10">• or Auto-Buy Mode</text>
    <text x="10" y="88" fill="#34d399" font-size="10">• Default 5% Stop-loss</text>
    <text x="10" y="108" fill="#a7f3d0" font-size="10">• Trailing take-profit</text>
  </g>

  <!-- LOWER PANEL: ANALYTICS & EXCEL -->
  <g transform="translate(30, 245)">
    <rect width="890" height="150" rx="8" fill="#0f172a" stroke="#1e293b" stroke-width="2"/>
    <rect width="890" height="32" rx="8" fill="#172554"/>
    <text x="445" y="21" text-anchor="middle" fill="#60a5fa" font-size="13" font-weight="800">5. PERFORMANCE REPORTING, HOVER DETAILS &amp; EXCEL EXPORT</text>

    <text x="25" y="60" fill="#f8fafc" font-size="12" font-weight="700">Interactive Hover Details Card:</text>
    <text x="25" y="80" fill="#94a3b8" font-size="11">Hovering over any historic or replay trade instantly displays entry price, exit price, target profit expectation, stop-loss trigger, strategy rationale, and net P&amp;L percentage.</text>

    <text x="25" y="110" fill="#f8fafc" font-size="12" font-weight="700">One-Click Excel (.xlsx) / CSV Export:</text>
    <text x="25" y="130" fill="#94a3b8" font-size="11">Directly downloads formatted multi-column trade journals with Symbol, Action (BUY CALL / BUY PE / STOCK), Entry, Exit, SL, TP, P&amp;L ₹, and Execution Timestamps.</text>
  </g>
</svg>
`;

  // --- SVG DIAGRAM 4: F&O OPTION CHAIN FLOW ---
  readonly fnoOptionsLadderSvg: string = `
<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 950 420" width="100%" height="auto" style="max-width: 950px; background: #0b1120; border-radius: 8px; font-family: 'Inter', -apple-system, sans-serif;">
  <text x="475" y="32" text-anchor="middle" fill="#f8fafc" font-size="18" font-weight="800">F&amp;O OPTIONS CHAIN MATRIX &amp; STRIKE LADDER ARCHITECTURE</text>
  <text x="475" y="52" text-anchor="middle" fill="#94a3b8" font-size="12">PCR Sentiment Analysis • Strike Ladder ITM/ATM/OTM • Greek Sensitivities • Instant CE/PE Execution</text>

  <!-- UNDERLYINGS -->
  <g transform="translate(40, 85)">
    <rect width="250" height="300" rx="8" fill="#0f172a" stroke="#1e293b" stroke-width="2"/>
    <rect width="250" height="32" rx="8" fill="#0284c7"/>
    <text x="125" y="21" text-anchor="middle" fill="#fff" font-size="12" font-weight="700">INDEX UNDERLYINGS &amp; PCR</text>
    
    <rect x="15" y="48" width="220" height="50" rx="6" fill="#1e293b"/>
    <text x="25" y="70" fill="#f8fafc" font-size="11" font-weight="700">NIFTY 50</text>
    <text x="25" y="86" fill="#94a3b8" font-size="10">Lot Size: 25 • PCR: 1.15 (Bullish)</text>

    <rect x="15" y="108" width="220" height="50" rx="6" fill="#1e293b"/>
    <text x="25" y="130" fill="#f8fafc" font-size="11" font-weight="700">BANKNIFTY</text>
    <text x="25" y="146" fill="#94a3b8" font-size="10">Lot Size: 15 • PCR: 0.85 (Bearish)</text>

    <rect x="15" y="168" width="220" height="50" rx="6" fill="#1e293b"/>
    <text x="25" y="190" fill="#f8fafc" font-size="11" font-weight="700">FINNIFTY</text>
    <text x="25" y="206" fill="#94a3b8" font-size="10">Lot Size: 40 • PCR: 1.02 (Neutral)</text>

    <rect x="15" y="228" width="220" height="60" rx="6" fill="#1e293b"/>
    <text x="25" y="248" fill="#fbbf24" font-size="11" font-weight="700">PCR Sentiment Matrix:</text>
    <text x="25" y="264" fill="#34d399" font-size="10">&gt; 1.2 : Strong Bullish (Call Buying)</text>
    <text x="25" y="278" fill="#f87171" font-size="10">&lt; 0.8 : Strong Bearish (Put Buying)</text>
  </g>

  <!-- ARROW 1 -->
  <path d="M 290 235 L 340 235" stroke="#38bdf8" stroke-width="3"/>
  <polygon points="340,231 350,235 340,239" fill="#38bdf8"/>

  <!-- STRIKE LADDER TABLE -->
  <g transform="translate(350, 85)">
    <rect width="560" height="300" rx="8" fill="#0f172a" stroke="#1e293b" stroke-width="2"/>
    <rect width="560" height="32" rx="8" fill="#1e293b"/>
    <text x="280" y="21" text-anchor="middle" fill="#f8fafc" font-size="12" font-weight="700">OPTION CHAIN MATRIX &amp; ACTION DESK</text>

    <!-- Column Headers -->
    <rect x="10" y="42" width="220" height="24" fill="rgba(16, 185, 129, 0.15)"/>
    <text x="120" y="58" text-anchor="middle" fill="#34d399" font-size="11" font-weight="700">CALLS (CE)</text>

    <rect x="230" y="42" width="100" height="24" fill="#172033"/>
    <text x="280" y="58" text-anchor="middle" fill="#fbbf24" font-size="11" font-weight="700">STRIKE</text>

    <rect x="330" y="42" width="220" height="24" fill="rgba(239, 68, 68, 0.15)"/>
    <text x="440" y="58" text-anchor="middle" fill="#f87171" font-size="11" font-weight="700">PUTS (PE)</text>

    <!-- Row 1 ITM Call / OTM Put -->
    <rect x="10" y="72" width="540" height="34" fill="#131c31" stroke="#1e293b"/>
    <text x="20" y="94" fill="#34d399" font-size="11" font-weight="600">LTP: ₹185.40 • Δ 0.72</text>
    <rect x="160" y="78" width="60" height="22" rx="4" fill="#16a34a"/>
    <text x="190" y="93" text-anchor="middle" fill="#fff" font-size="10" font-weight="700">BUY CE</text>
    <text x="280" y="94" text-anchor="middle" fill="#f8fafc" font-size="12" font-weight="700">24,800</text>
    <rect x="340" y="78" width="60" height="22" rx="4" fill="#dc2626"/>
    <text x="370" y="93" text-anchor="middle" fill="#fff" font-size="10" font-weight="700">BUY PE</text>
    <text x="410" y="94" fill="#f87171" font-size="11" font-weight="600">LTP: ₹45.20 • Δ -0.28</text>

    <!-- Row 2 ATM Highlight -->
    <rect x="10" y="112" width="540" height="40" fill="rgba(56, 189, 248, 0.12)" stroke="#0284c7" stroke-width="1.5"/>
    <text x="20" y="136" fill="#34d399" font-size="11" font-weight="700">LTP: ₹120.50 • Δ 0.51</text>
    <rect x="160" y="120" width="60" height="24" rx="4" fill="#16a34a"/>
    <text x="190" y="136" text-anchor="middle" fill="#fff" font-size="10" font-weight="700">BUY CE</text>
    <rect x="245" y="118" width="70" height="28" rx="4" fill="#0284c7"/>
    <text x="280" y="133" text-anchor="middle" fill="#fff" font-size="11" font-weight="800">24,900</text>
    <text x="280" y="144" text-anchor="middle" fill="#fbbf24" font-size="8" font-weight="800">ATM STRIKE</text>
    <rect x="340" y="120" width="60" height="24" rx="4" fill="#dc2626"/>
    <text x="370" y="136" text-anchor="middle" fill="#fff" font-size="10" font-weight="700">BUY PE</text>
    <text x="410" y="136" fill="#f87171" font-size="11" font-weight="700">LTP: ₹118.90 • Δ -0.49</text>

    <!-- Row 3 OTM Call / ITM Put -->
    <rect x="10" y="158" width="540" height="34" fill="#131c31" stroke="#1e293b"/>
    <text x="20" y="180" fill="#34d399" font-size="11" font-weight="600">LTP: ₹65.10 • Δ 0.31</text>
    <rect x="160" y="164" width="60" height="22" rx="4" fill="#16a34a"/>
    <text x="190" y="179" text-anchor="middle" fill="#fff" font-size="10" font-weight="700">BUY CE</text>
    <text x="280" y="180" text-anchor="middle" fill="#f8fafc" font-size="12" font-weight="700">25,000</text>
    <rect x="340" y="164" width="60" height="22" rx="4" fill="#dc2626"/>
    <text x="370" y="179" text-anchor="middle" fill="#fff" font-size="10" font-weight="700">BUY PE</text>
    <text x="410" y="180" fill="#f87171" font-size="11" font-weight="600">LTP: ₹195.80 • Δ -0.69</text>

    <!-- Strategy Presets -->
    <text x="20" y="222" fill="#fbbf24" font-size="11" font-weight="700">1-Click Strategy Presets Bar:</text>
    <rect x="20" y="235" width="115" height="26" rx="4" fill="#1e293b" stroke="#334155"/>
    <text x="77" y="252" text-anchor="middle" fill="#34d399" font-size="10" font-weight="700">🐂 Bull Call Spread</text>

    <rect x="145" y="235" width="115" height="26" rx="4" fill="#1e293b" stroke="#334155"/>
    <text x="202" y="252" text-anchor="middle" fill="#f87171" font-size="10" font-weight="700">🐻 Bear Put Spread</text>

    <rect x="270" y="235" width="105" height="26" rx="4" fill="#1e293b" stroke="#334155"/>
    <text x="322" y="252" text-anchor="middle" fill="#38bdf8" font-size="10" font-weight="700">⚖️ Long Straddle</text>

    <rect x="385" y="235" width="110" height="26" rx="4" fill="#1e293b" stroke="#334155"/>
    <text x="440" y="252" text-anchor="middle" fill="#c084fc" font-size="10" font-weight="700">🚀 Hero or Zero</text>
  </g>
</svg>
`;

  // --- SVG DIAGRAM 5: AI COPILOT DECISION MATRIX ---
  readonly aiCopilotMatrixSvg: string = `
<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 950 400" width="100%" height="auto" style="max-width: 950px; background: #0b1120; border-radius: 8px; font-family: 'Inter', -apple-system, sans-serif;">
  <text x="475" y="32" text-anchor="middle" fill="#f8fafc" font-size="18" font-weight="800">AI MARKET COPILOT INTERACTIVE DECISION MATRIX</text>
  <text x="475" y="52" text-anchor="middle" fill="#94a3b8" font-size="12">Multi-Index Telemetry • Real-time Stance Evaluation • Risk Defense &amp; Trade Recommendation</text>

  <!-- STANCE 1: BULLISH -->
  <g transform="translate(40, 80)">
    <rect width="260" height="290" rx="8" fill="#0f172a" stroke="#10b981" stroke-width="2"/>
    <rect width="260" height="34" rx="8" fill="#064e3b"/>
    <text x="130" y="22" text-anchor="middle" fill="#6ee7b7" font-size="13" font-weight="800">🟢 BULLISH STANCE</text>
    <text x="20" y="58" fill="#cbd5e1" font-size="11" font-weight="600">Market Signals:</text>
    <text x="20" y="78" fill="#94a3b8" font-size="10">• NIFTY &amp; BANKNIFTY above 21 EMA</text>
    <text x="20" y="96" fill="#94a3b8" font-size="10">• RSI &gt; 58 with rising momentum</text>
    <text x="20" y="114" fill="#94a3b8" font-size="10">• PCR &gt; 1.15 with heavy PE writing</text>

    <rect x="15" y="130" width="230" height="90" rx="6" fill="#131c31" stroke="#1e293b"/>
    <text x="25" y="150" fill="#38bdf8" font-size="10" font-weight="700">AI PROPOSED TRADE:</text>
    <text x="25" y="168" fill="#f8fafc" font-size="12" font-weight="800">NIFTY 24900 CALL (CE)</text>
    <text x="25" y="186" fill="#34d399" font-size="10">Target: ₹155.00 (+28%)</text>
    <text x="25" y="204" fill="#f87171" font-size="10">Stop-Loss: ₹114.00 (Hard 5% rule)</text>

    <rect x="20" y="235" width="220" height="30" rx="5" fill="#10b981"/>
    <text x="130" y="255" text-anchor="middle" fill="#ffffff" font-size="11" font-weight="800">✓ 1-CLICK ACCEPT TRADE</text>
  </g>

  <!-- STANCE 2: BEARISH -->
  <g transform="translate(345, 80)">
    <rect width="260" height="290" rx="8" fill="#0f172a" stroke="#ef4444" stroke-width="2"/>
    <rect width="260" height="34" rx="8" fill="#7f1d1d"/>
    <text x="130" y="22" text-anchor="middle" fill="#fca5a5" font-size="13" font-weight="800">🔴 BEARISH STANCE</text>
    <text x="20" y="58" fill="#cbd5e1" font-size="11" font-weight="600">Market Signals:</text>
    <text x="20" y="78" fill="#94a3b8" font-size="10">• Spot breaks below 9 &amp; 21 EMA</text>
    <text x="20" y="96" fill="#94a3b8" font-size="10">• RSI &lt; 42 with negative slope</text>
    <text x="20" y="114" fill="#94a3b8" font-size="10">• PCR &lt; 0.82 with heavy CE writing</text>

    <rect x="15" y="130" width="230" height="90" rx="6" fill="#131c31" stroke="#1e293b"/>
    <text x="25" y="150" fill="#38bdf8" font-size="10" font-weight="700">AI PROPOSED TRADE:</text>
    <text x="25" y="168" fill="#f8fafc" font-size="12" font-weight="800">BANKNIFTY 52000 PUT (PE)</text>
    <text x="25" y="186" fill="#34d399" font-size="10">Target: ₹240.00 (+30%)</text>
    <text x="25" y="204" fill="#f87171" font-size="10">Stop-Loss: ₹175.00 (Hard 5% rule)</text>

    <rect x="20" y="235" width="220" height="30" rx="5" fill="#dc2626"/>
    <text x="130" y="255" text-anchor="middle" fill="#ffffff" font-size="11" font-weight="800">✓ 1-CLICK ACCEPT TRADE</text>
  </g>

  <!-- STANCE 3: BYPASS / SIDEWAYS -->
  <g transform="translate(650, 80)">
    <rect width="260" height="290" rx="8" fill="#0f172a" stroke="#f59e0b" stroke-width="2"/>
    <rect width="260" height="34" rx="8" fill="#78350f"/>
    <text x="130" y="22" text-anchor="middle" fill="#fde68a" font-size="13" font-weight="800">🟡 BYPASS / NO-TRADE</text>
    <text x="20" y="58" fill="#cbd5e1" font-size="11" font-weight="600">Market Signals:</text>
    <text x="20" y="78" fill="#94a3b8" font-size="10">• Flat choppy range-bound action</text>
    <text x="20" y="96" fill="#94a3b8" font-size="10">• RSI between 45 and 55</text>
    <text x="20" y="114" fill="#94a3b8" font-size="10">• High India VIX / event risk</text>

    <rect x="15" y="130" width="230" height="90" rx="6" fill="#131c31" stroke="#1e293b"/>
    <text x="25" y="150" fill="#fbbf24" font-size="10" font-weight="700">PROTECTIVE RECOMMENDATION:</text>
    <text x="25" y="168" fill="#fbbf24" font-size="12" font-weight="800">PRESERVE CAPITAL</text>
    <text x="25" y="186" fill="#cbd5e1" font-size="10">Theta decay risk elevated.</text>
    <text x="25" y="204" fill="#38bdf8" font-size="10">Wait for confirmed breakout.</text>

    <rect x="20" y="235" width="220" height="30" rx="5" fill="#334155"/>
    <text x="130" y="255" text-anchor="middle" fill="#e2e8f0" font-size="11" font-weight="800">HOLD &amp; MONITOR ONLY</text>
  </g>
</svg>
`;

  // --- SECTIONS FOR INTERACTIVE IN-APP MANUAL ---
  getDocumentationSections(): DocSection[] {
    return [
      {
        id: 'overview',
        title: 'Executive Summary & System Architecture',
        icon: '🏛️',
        badge: 'Core Architecture',
        summary: 'Complete technical architecture of TradePulse AI across client, server, SignalR WebSocket streaming, and broker gateways.',
        diagramSvg: this.architectureDiagramSvg,
        contentHtml: `
          <h3>1. Executive Summary</h3>
          <p><strong>TradePulse AI</strong> is a full-stack, enterprise-grade automated algorithmic trading terminal and quantitative market intelligence platform engineered for the Indian equity (NSE &amp; BSE) and derivatives (F&amp;O) markets.</p>
          <p>The system pairs ultra-responsive Angular 18 frontend interfaces with an asynchronous, high-throughput ASP.NET Core 9 backend. Market updates are propagated bidirectionally over WebSockets via SignalR, enabling sub-millisecond technical analysis, instantaneous risk verification, and real-time execution.</p>

          <h3>2. Multi-Tier Architecture Overview</h3>
          <table border="1" cellpadding="6" cellspacing="0" style="width: 100%; border-collapse: collapse; margin-top: 10px;">
            <thead>
              <tr style="background: #1e293b; color: #fff;">
                <th>Tier</th>
                <th>Technology</th>
                <th>Responsibilities</th>
              </tr>
            </thead>
            <tbody>
              <tr>
                <td><strong>Presentation (Client)</strong></td>
                <td>Angular 18, RxJS 7, TradingView Lightweight Charts</td>
                <td>Cockpit Header, 4 Hubs (Stocks, F&amp;O Desk, Emulator, History), Real-time Candlesticks, Multi-Exchange NSE/BSE Switcher, AI Copilot Stance Drawer, Dark/Light Themes.</td>
              </tr>
              <tr>
                <td><strong>Transport &amp; Gateway</strong></td>
                <td>SignalR WebSockets, HTTP REST Controllers</td>
                <td>Low-latency bidirectional push of live quotes, order state transitions, position P&amp;L updates, tick replay events, and AI trade alerts.</td>
              </tr>
              <tr>
                <td><strong>Core Processing (Server)</strong></td>
                <td>ASP.NET Core 9, C# 13, Concurrent Collections</td>
                <td><code>TradingEngine</code>, <code>RiskManager</code>, <code>MarketDataService</code>, <code>BacktestEngine</code>, <code>FnoEngine</code>, <code>AiCopilotEngine</code>.</td>
              </tr>
              <tr>
                <td><strong>Broker Gateway</strong></td>
                <td>Angel One SmartAPI &amp; Paper Simulator</td>
                <td>Dual-execution mode allowing paper simulation (virtual ₹10,00,000 balance) or live money routing via TOTP authenticated SmartAPI.</td>
              </tr>
            </tbody>
          </table>
        `
      },
      {
        id: 'project-flow',
        title: 'Automated Trading & Execution Flow',
        icon: '🔄',
        badge: 'Lifecycle',
        summary: 'End-to-end lifecycle from market tick arrival to indicator computation, risk filtering, execution, and trailing exits.',
        diagramSvg: this.projectFlowDiagramSvg,
        contentHtml: `
          <h3>1. Trading Execution Pipeline</h3>
          <p>Every tick ingested by the system follows a deterministic, 5-phase sequential lifecycle:</p>
          <ol>
            <li><strong>Tick Ingestion:</strong> Continuous market prices streamed from NSE/BSE or synthetic high-frequency simulators.</li>
            <li><strong>Technical Evaluation:</strong> EMA 9/21 crossovers, RSI 14 oscillator readings, and SuperTrend direction flags are computed per candle.</li>
            <li><strong>Signal Generation:</strong> The strategy engine yields BUY CALL, BUY PUT, or STOCK ACCUMULATE signals with target profit and risk parameters.</li>
            <li><strong>Risk Pre-Flight Verification:</strong> The order is intercepted by the <code>RiskManager</code> to verify that total capital limits, max loss thresholds, and the 5% stop-loss guardrail are strictly honored.</li>
            <li><strong>Execution &amp; Lifecycle Management:</strong> The order is filled in the active environment (Paper simulator or Angel One SmartAPI). The active position is continuously tracked until profit target or trailing stop-loss is triggered.</li>
          </ol>

          <h3>2. Real-Time Risk Safeguards</h3>
          <ul>
            <li><strong>Default 5% Stop-Loss:</strong> Every order automatically receives a non-negotiable 5% stop-loss calculated from entry price. If market price hits this threshold, position is liquidated immediately.</li>
            <li><strong>Strict Capital Ceiling:</strong> The user can define strict total money limits (e.g. ₹25,000, ₹50,000, ₹1 Lakh, ₹2 Lakh, ₹5 Lakh). Any trade exceeding this allocation is rejected before reaching the broker.</li>
            <li><strong>Emergency Panic Square-Off:</strong> Instant one-click liquidation of all open equity and option positions across all exchanges.</li>
          </ul>
        `
      },
      {
        id: 'emulator',
        title: 'Market Replay Emulator (Time Travel)',
        icon: '🎮',
        badge: 'Interactive Simulator',
        summary: 'Step-by-step historical tick replay engine for training, strategy testing, and simulated auto-trading.',
        diagramSvg: this.emulatorWorkflowSvg,
        contentHtml: `
          <h3>1. Replay Engine Capabilities</h3>
          <p>The <strong>Market Replay Emulator</strong> simulates real-time live trading on historic trading sessions. Users can pick any historical date (e.g. 20th of the month) and interval (1m, 5m, 15m) to replay candles one-by-one.</p>

          <h3>2. Key Controls &amp; Capabilities</h3>
          <ul>
            <li><strong>Sequential Candle Playback:</strong> Play, pause, or step through candles one at a time.</li>
            <li><strong>Speed Multipliers:</strong> 1x (realistic 1-sec ticks), 2x, 5x, and 10x high-speed simulation.</li>
            <li><strong>Real-Time Buy/Sell Signal Notifications:</strong> As conditions form, floating toast notifications alert the trader to purchase CE/PE or Stocks with expected profit and stop-loss targets.</li>
            <li><strong>Automated Execution Toggle:</strong> When "Auto-Execution" is toggled ON, the emulator automatically buys and sells whenever good or bad setups occur, enforcing the mandatory 5% stop-loss.</li>
            <li><strong>Multi-column Excel Export:</strong> Download full backtest trade logs into formatted Excel/CSV spreadsheets.</li>
          </ul>
        `
      },
      {
        id: 'fno-desk',
        title: 'F&O Derivatives Desk & Option Chain Matrix',
        icon: '⚡',
        badge: 'Options Matrix',
        summary: 'Real-time option chain for NIFTY, BANKNIFTY, and FINNIFTY with Greeks, PCR analysis, and 1-click orders.',
        diagramSvg: this.fnoOptionsLadderSvg,
        contentHtml: `
          <h3>1. Option Chain &amp; Strike Ladder</h3>
          <p>The F&amp;O desk offers deep derivatives analytics for major Indian indices:</p>
          <ul>
            <li><strong>NIFTY 50:</strong> Lot size 25</li>
            <li><strong>BANKNIFTY:</strong> Lot size 15</li>
            <li><strong>FINNIFTY:</strong> Lot size 40</li>
          </ul>

          <h3>2. Real-Time Greeks &amp; Analytics</h3>
          <ul>
            <li><strong>Delta (Δ):</strong> Option price sensitivity to underlying index movements.</li>
            <li><strong>Theta (θ):</strong> Time decay rate per day.</li>
            <li><strong>Put-Call Ratio (PCR):</strong> Real-time ratio of Put Open Interest to Call Open Interest, indicating institutional bias.</li>
            <li><strong>ATM Highlight:</strong> Instant visual recognition of the At-The-Money strike band.</li>
            <li><strong>1-Click Quick Order:</strong> <code>BUY CE</code> and <code>BUY PE</code> buttons execute contracts directly with stop-loss protection.</li>
            <li><strong>Quick Chart View:</strong> Dedicated <code>📈 Chart</code> button opens contract price charts instantly.</li>
          </ul>
        `
      },
      {
        id: 'ai-copilot',
        title: 'AI Market Copilot & Decision Matrix',
        icon: '🤖',
        badge: 'Intelligence',
        summary: 'AI-driven market stance evaluation (Bullish, Bearish, Bypass), context trade proposals, and interactive chat.',
        diagramSvg: this.aiCopilotMatrixSvg,
        contentHtml: `
          <h3>1. Real-Time Market Stance Engine</h3>
          <p>Upon opening, the AI Copilot scans market breadth, advance-decline momentum, and key index levels to establish the day's market bias:</p>
          <ul>
            <li><strong>🟢 BULLISH:</strong> Momentum is upward; AI proposes high-probability Call Option (CE) contracts.</li>
            <li><strong>🔴 BEARISH:</strong> Selling pressure dominates; AI suggests Put Option (PE) hedging or short setups.</li>
            <li><strong>🟡 BYPASS (No-Trade):</strong> Range-bound chop or high volatility; AI cautions against options buying due to theta erosion.</li>
          </ul>

          <h3>2. Interactive Context-Aware Trade Proposals</h3>
          <p>When viewing any stock or option contract, the AI Copilot generates actionable trade cards detailing:</p>
          <ul>
            <li>Suggested Contract (e.g. NIFTY 24900 CE)</li>
            <li>Optimal Entry Price</li>
            <li>Expected Profit Target</li>
            <li>Strict 5% Stop-loss Level</li>
            <li>Risk Rating &amp; Rationale</li>
          </ul>
          <p>Users can review and click <strong>"✓ Accept &amp; Execute Trade"</strong> for automated execution with continuous exit monitoring.</p>
        `
      },
      {
        id: 'multi-exchange',
        title: 'Multi-Exchange & Global Environment Control',
        icon: '🌐',
        badge: 'Operations',
        summary: 'Single global toggle for Paper vs Live Money, plus seamless switching between NSE and BSE stocks.',
        contentHtml: `
          <h3>1. Global Environment Segmented Toggle</h3>
          <p>A single global segmented control in the top cockpit header governs the entire application:</p>
          <ul>
            <li><strong>🧪 TEST (PAPER):</strong> Simulates all orders, options, and emulator trades using virtual capital with zero financial risk.</li>
            <li><strong>🔴 LIVE MONEY:</strong> Routes real orders through Angel One SmartAPI using authenticated broker credentials.</li>
          </ul>
          <p>Switching this toggle instantly updates all tabs, order panels, emulator modes, and AI trade cards simultaneously.</p>

          <h3>2. Multi-Exchange Support (NSE vs BSE)</h3>
          <p>Traders can toggle stocks between NSE (National Stock Exchange) and BSE (Bombay Stock Exchange) with a single click. The chart and watchlist seamlessly flip quotes, order book liquidity, and exchange prefixes.</p>
        `
      },
      {
        id: 'api-reference',
        title: 'API Reference & WebSocket Specs',
        icon: '🔌',
        badge: 'Developer Docs',
        summary: 'Comprehensive REST endpoints and SignalR WebSocket hub specifications for developers.',
        contentHtml: `
          <h3>1. REST Endpoints</h3>
          <table border="1" cellpadding="6" cellspacing="0" style="width: 100%; border-collapse: collapse; margin-top: 10px;">
            <thead>
              <tr style="background: #1e293b; color: #fff;">
                <th>Method</th>
                <th>Endpoint</th>
                <th>Description</th>
              </tr>
            </thead>
            <tbody>
              <tr><td><code>GET</code></td><td><code>/api/trading/status</code></td><td>Retrieves overall bot state, P&amp;L, balance, and active positions.</td></tr>
              <tr><td><code>POST</code></td><td><code>/api/trading/start</code></td><td>Activates the automated trading engine loop.</td></tr>
              <tr><td><code>POST</code></td><td><code>/api/trading/pause</code></td><td>Pauses trade evaluation.</td></tr>
              <tr><td><code>POST</code></td><td><code>/api/trading/toggle-mode</code></td><td>Switches between Paper simulator and Angel One Live mode.</td></tr>
              <tr><td><code>POST</code></td><td><code>/api/trading/square-off</code></td><td>Emergency liquidation of all active positions.</td></tr>
              <tr><td><code>GET</code></td><td><code>/api/fno/chain?underlying={sym}</code></td><td>Returns option chain matrix, Greeks, and PCR.</td></tr>
              <tr><td><code>POST</code></td><td><code>/api/fno/order</code></td><td>Dispatches options market order (CE/PE).</td></tr>
              <tr><td><code>POST</code></td><td><code>/api/emulator/start</code></td><td>Initializes candle replay on chosen date and interval.</td></tr>
              <tr><td><code>POST</code></td><td><code>/api/emulator/step</code></td><td>Advances replay by one historical candle.</td></tr>
              <tr><td><code>GET</code></td><td><code>/api/emulator/trades/export</code></td><td>Exports replay trade history to formatted Excel/CSV.</td></tr>
              <tr><td><code>GET</code></td><td><code>/api/ai/stance</code></td><td>Returns current AI market stance (Bullish/Bearish/Bypass).</td></tr>
            </tbody>
          </table>

          <h3>2. SignalR WebSocket Events (<code>/tradingHub</code>)</h3>
          <ul>
            <li><code>ReceiveStockUpdate</code>: Real-time price quote broadcasts.</li>
            <li><code>ReceiveSignal</code>: Automated strategy buy/sell alerts.</li>
            <li><code>ReceiveOrder</code>: Order fill acknowledgments and status changes.</li>
            <li><code>ReceivePositionUpdate</code>: Real-time MTM position P&amp;L updates.</li>
            <li><code>ReceiveEmulatorCandle</code>: Real-time candle delivery during time-travel replay.</li>
          </ul>
        `
      }
    ];
  }

  // --- DOWNLOAD AS WORD DOCUMENT (.doc) ---
  downloadWordDocument(): void {
    const sections = this.getDocumentationSections();
    const currentDate = new Date().toLocaleDateString('en-US', { year: 'numeric', month: 'long', day: 'numeric' });

    let bodyHtml = `
      <div class="header-cover">
        <h1 style="color: #1e3a8a; font-size: 26pt; margin-bottom: 4pt;">TradePulse AI</h1>
        <h2 style="color: #0284c7; font-size: 16pt; margin-top: 0; font-weight: normal;">Complete Platform Documentation &amp; Technical Reference Manual</h2>
        <p style="color: #64748b; font-size: 11pt;">Version 2.5.0 • Published: ${currentDate} • NSE &amp; BSE Algorithmic Trading Terminal</p>
        <hr style="border: 0; border-top: 2pt solid #3b82f6; margin: 15pt 0 25pt 0;"/>
      </div>

      <div class="toc-box" style="background-color: #f8fafc; border: 1pt solid #cbd5e1; padding: 15pt; border-radius: 6pt; margin-bottom: 25pt;">
        <h3 style="margin-top: 0; color: #0f172a; font-size: 14pt;">Table of Contents</h3>
        <ol style="margin-bottom: 0; font-size: 11pt; line-height: 1.6;">
    `;

    sections.forEach(s => {
      bodyHtml += `<li><a href="#section-${s.id}" style="color: #2563eb; text-decoration: none;"><strong>${s.title}</strong></a> — <span style="color: #64748b;">${s.summary}</span></li>`;
    });

    bodyHtml += `
        </ol>
      </div>
    `;

    sections.forEach((s, idx) => {
      bodyHtml += `
        <div class="doc-section" id="section-${s.id}" style="margin-top: 25pt; page-break-before: ${idx > 0 ? 'always' : 'auto'};">
          <h2 style="color: #1e3a8a; border-bottom: 1.5pt solid #cbd5e1; padding-bottom: 6pt; font-size: 18pt;">
            ${s.icon} Chapter ${idx + 1}: ${s.title}
          </h2>
          <p style="font-size: 11pt; color: #475569; font-style: italic; margin-bottom: 15pt;">${s.summary}</p>
      `;

      if (s.diagramSvg) {
        bodyHtml += `
          <div class="diagram-wrap" style="text-align: center; margin: 15pt 0; background: #0b1120; padding: 12pt; border-radius: 8pt; border: 1pt solid #1e293b;">
            <p style="color: #94a3b8; font-size: 10pt; font-weight: bold; margin-top: 0; margin-bottom: 8pt;">Figure ${idx + 1}: ${s.title} Architectural Diagram</p>
            ${s.diagramSvg}
          </div>
        `;
      }

      bodyHtml += `
          <div class="section-content" style="font-size: 11pt; line-height: 1.6; color: #1e293b;">
            ${s.contentHtml}
          </div>
        </div>
      `;
    });

    const fullDocHtml = `
<html xmlns:o='urn:schemas-microsoft-com:office:office' xmlns:w='urn:schemas-microsoft-com:office:word' xmlns='http://www.w3.org/TR/REC-html40'>
<head>
  <meta charset='utf-8'>
  <title>TradePulse AI - Complete Documentation</title>
  <!--[if gte mso 9]>
  <xml>
    <w:WordDocument>
      <w:View>Print</w:View>
      <w:Zoom>100</w:Zoom>
      <w:DoNotOptimizeForBrowser/>
    </w:WordDocument>
  </xml>
  <![endif]-->
  <style>
    @page Section1 {
      size: 8.5in 11.0in;
      margin: 1.0in;
      mso-header-margin: 0.5in;
      mso-footer-margin: 0.5in;
    }
    div.Section1 { page: Section1; }
    body { font-family: 'Calibri', 'Segoe UI', Arial, sans-serif; font-size: 11pt; color: #1e293b; line-height: 1.5; background: #ffffff; }
    h1 { color: #1e3a8a; font-size: 24pt; font-weight: bold; }
    h2 { color: #1e40af; font-size: 16pt; font-weight: bold; margin-top: 20pt; }
    h3 { color: #0f172a; font-size: 13pt; font-weight: bold; margin-top: 14pt; }
    p, li { font-size: 11pt; line-height: 1.5; }
    table { border-collapse: collapse; width: 100%; margin: 12pt 0; }
    th { background-color: #1e293b; color: #ffffff; padding: 6pt 10pt; font-weight: bold; border: 1pt solid #334155; text-align: left; }
    td { padding: 6pt 10pt; border: 1pt solid #cbd5e1; }
    code { font-family: 'Courier New', monospace; background-color: #f1f5f9; padding: 2pt 4pt; border-radius: 3pt; color: #0f172a; font-size: 10pt; }
    .page-break { page-break-before: always; }
  </style>
</head>
<body>
  <div class="Section1">
    ${bodyHtml}
  </div>
</body>
</html>
    `;

    const blob = new Blob(['\ufeff', fullDocHtml], { type: 'application/msword;charset=utf-8' });
    const url = URL.createObjectURL(blob);
    const link = document.createElement('a');
    link.href = url;
    link.download = 'TradePulse_AI_Complete_Documentation.doc';
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
    URL.revokeObjectURL(url);
  }

  // --- DOWNLOAD AS PDF / PRINT MANUAL ---
  downloadPdfDocument(): void {
    const sections = this.getDocumentationSections();
    const currentDate = new Date().toLocaleDateString('en-US', { year: 'numeric', month: 'long', day: 'numeric' });

    let sectionsHtml = '';
    sections.forEach((s, idx) => {
      sectionsHtml += `
        <div class="doc-chapter" style="page-break-before: ${idx > 0 ? 'always' : 'auto'}; margin-bottom: 30px;">
          <div class="chapter-header">
            <span class="chapter-tag">Chapter ${idx + 1}</span>
            <h2 class="chapter-title">${s.icon} ${s.title}</h2>
            <p class="chapter-summary">${s.summary}</p>
          </div>

          ${s.diagramSvg ? `
            <div class="diagram-box">
              <div class="diagram-caption">Figure ${idx + 1}: ${s.title} Architecture &amp; Flow Diagram</div>
              ${s.diagramSvg}
            </div>
          ` : ''}

          <div class="chapter-body">
            ${s.contentHtml}
          </div>
        </div>
      `;
    });

    const printHtml = `
<!DOCTYPE html>
<html>
<head>
  <meta charset="utf-8">
  <title>TradePulse AI - Complete Documentation</title>
  <style>
    @import url('https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700;800&family=JetBrains+Mono:wght@400;600&display=swap');
    
    @page {
      size: A4 portrait;
      margin: 15mm;
    }
    
    * { box-sizing: border-box; }
    body {
      font-family: 'Inter', -apple-system, sans-serif;
      color: #0f172a;
      line-height: 1.5;
      font-size: 10pt;
      margin: 0;
      padding: 0;
      background: #ffffff;
    }

    .print-bar {
      position: sticky;
      top: 0;
      background: #0f172a;
      color: #ffffff;
      padding: 10px 20px;
      display: flex;
      justify-content: space-between;
      align-items: center;
      box-shadow: 0 4px 12px rgba(0,0,0,0.2);
      z-index: 9999;
    }

    .btn-print {
      background: #10b981;
      color: #fff;
      border: none;
      padding: 8px 18px;
      font-weight: 700;
      border-radius: 6px;
      cursor: pointer;
      font-size: 14px;
    }
    .btn-close {
      background: #334155;
      color: #fff;
      border: none;
      padding: 8px 14px;
      border-radius: 6px;
      cursor: pointer;
    }

    .document-container {
      max-width: 900px;
      margin: 0 auto;
      padding: 30px 20px;
    }

    .cover-title {
      font-size: 26pt;
      font-weight: 800;
      color: #1e3a8a;
      margin: 0 0 6px 0;
      letter-spacing: -0.5px;
    }
    .cover-sub {
      font-size: 14pt;
      color: #0284c7;
      margin: 0 0 15px 0;
      font-weight: 600;
    }
    .cover-meta {
      font-size: 10pt;
      color: #64748b;
      margin-bottom: 25px;
      padding-bottom: 15px;
      border-bottom: 2px solid #e2e8f0;
    }

    .chapter-tag {
      font-size: 9pt;
      font-weight: 800;
      color: #2563eb;
      text-transform: uppercase;
      letter-spacing: 0.5px;
    }
    .chapter-title {
      font-size: 16pt;
      font-weight: 800;
      color: #0f172a;
      margin: 4px 0 6px 0;
    }
    .chapter-summary {
      font-size: 10pt;
      color: #64748b;
      font-style: italic;
      margin: 0 0 15px 0;
    }

    .diagram-box {
      margin: 15px 0 20px 0;
      padding: 12px;
      background: #0b1120;
      border-radius: 8px;
      border: 1px solid #1e293b;
      text-align: center;
    }
    .diagram-caption {
      font-size: 9pt;
      font-weight: 700;
      color: #94a3b8;
      margin-bottom: 8px;
    }

    table {
      width: 100%;
      border-collapse: collapse;
      margin: 12px 0;
      font-size: 9pt;
    }
    th {
      background: #1e293b;
      color: #ffffff;
      padding: 6px 10px;
      font-weight: 700;
      text-align: left;
    }
    td {
      padding: 6px 10px;
      border-bottom: 1px solid #e2e8f0;
    }
    tr:nth-child(even) td { background: #f8fafc; }

    code {
      font-family: 'JetBrains Mono', monospace;
      font-size: 8.5pt;
      background: #f1f5f9;
      color: #0f172a;
      padding: 2px 5px;
      border-radius: 4px;
    }

    @media print {
      .print-bar { display: none !important; }
      .document-container { padding: 0 !important; }
      body { -webkit-print-color-adjust: exact; print-color-adjust: exact; }
    }
  </style>
</head>
<body>
  <div class="print-bar">
    <div><strong>📄 TradePulse AI Documentation &amp; User Manual</strong> (Ready to Save as PDF)</div>
    <div>
      <button class="btn-print" onclick="window.print()">🖨️ Print / Save as PDF</button>
      <button class="btn-close" onclick="window.close()">✕ Close</button>
    </div>
  </div>

  <div class="document-container">
    <div class="cover-header">
      <h1 class="cover-title">TradePulse AI</h1>
      <div class="cover-sub">Comprehensive Application Manual, System Architecture &amp; Flow Diagrams</div>
      <div class="cover-meta">Version 2.5.0 • Published: ${currentDate} • Multi-Exchange NSE/BSE Equity &amp; F&amp;O Derivatives Terminal</div>
    </div>

    ${sectionsHtml}
  </div>
</body>
</html>
    `;

    const printWindow = window.open('', '_blank');
    if (printWindow) {
      printWindow.document.open();
      printWindow.document.write(printHtml);
      printWindow.document.close();
      // Allow DOM and SVGs to settle, then open print dialog
      setTimeout(() => {
        printWindow.focus();
      }, 500);
    }
  }
}
