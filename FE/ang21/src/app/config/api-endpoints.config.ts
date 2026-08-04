export const API_CONFIG = {
  // Set to true to use the local sessionStorage mock database.
  // Set to false to switch to real HttpClient requests pointing to your .NET backend.
  USE_MOCK_DATA: false,

  // Base URL of the backend API
  BASE_URL: 'http://localhost:5198/api',

  // API Endpoints
  ENDPOINTS: {
    tasks: '/tasks',
    userProfile: '/user/profile'
  }
};
