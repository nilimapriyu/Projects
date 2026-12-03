/**
 * Centralized Third-Party API and External Feeds Constants
 */
export const THIRD_PARTY_APIS = {
  // TradingView Real-Time Charting & Advanced Widget Feed
  TRADINGVIEW: {
    WIDGET_SCRIPT_URL: 'https://s3.tradingview.com/tv.js',
    DEFAULT_EXCHANGE: 'NSE',
    DEFAULT_TIMEZONE: 'Asia/Kolkata',
    DEFAULT_THEME: 'dark',
    DEFAULT_INTERVAL: '5',
    LOCALE: 'en',
    CONTAINER_ID_PREFIX: 'tradingview_chart_',
    STUDIES: [
      'RSI@tv-basicstudies',
      'MASimple@tv-basicstudies',
      'Volume@tv-basicstudies'
    ],
    formatSymbol: (symbol: string, exchange: string = 'NSE'): string => {
      const clean = (symbol || 'RELIANCE').trim().toUpperCase()
        .replace('.NS', '')
        .replace('.BO', '');
      return `${exchange}:${clean}`;
    }
  },

  // Angel One SmartAPI Production Endpoints
  ANGEL_ONE: {
    BASE_URL: 'https://apiconnect.angelone.in',
    LOGIN_URL: 'https://apiconnect.angelone.in/rest/auth/angelbroking/user/v1/loginByPassword',
    GENERATE_TOKEN_URL: 'https://apiconnect.angelone.in/rest/auth/angelbroking/jwt/v1/generateTokens',
    PROFILE_URL: 'https://apiconnect.angelone.in/rest/secure/angelbroking/user/v1/getProfile',
    PLACE_ORDER_URL: 'https://apiconnect.angelone.in/rest/secure/angelbroking/order/v1/placeOrder',
    ORDER_BOOK_URL: 'https://apiconnect.angelone.in/rest/secure/angelbroking/order/v1/getOrderBook',
    POSITIONS_URL: 'https://apiconnect.angelone.in/rest/secure/angelbroking/order/v1/getPosition',
    MARKET_QUOTE_URL: 'https://apiconnect.angelone.in/rest/secure/angelbroking/market/v1/quote/'
  },

  // Backend TradePulse API Endpoints
  BACKEND_API: {
    BASE_URL: 'http://localhost:5000/api',
    SIGNALR_HUB: 'http://localhost:5000/hubs/trading'
  }
} as const;
