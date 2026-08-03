export const API_CONFIG = {
  // Set to true to use the local sessionStorage mock database.
  // Set to false to switch to real HttpClient requests pointing to your .NET backend.
  USE_MOCK_DATA: true,

  // Base URL of the backend API
  BASE_URL: 'https://localhost:7192/api',

  // API Endpoints
  ENDPOINTS: {
    tasks: '/tasks',
    userProfile: '/user/profile'
  }
};
