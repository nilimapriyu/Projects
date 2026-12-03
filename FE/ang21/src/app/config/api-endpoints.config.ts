export const API_CONFIG = {
  USE_MOCK_DATA: false,
  BASE_URL: 'http://localhost:5198/api',
  ENDPOINTS: {
    login: '/auth/login',
    register: '/auth/register',
    refresh: '/auth/refresh',
    revoke: '/auth/revoke',
    restaurants: '/restaurants',
    menu: '/menu',
    orders: '/orders',
    uploads: '/uploads',
    export: '/export',
    ai: '/ai'
  }
};
