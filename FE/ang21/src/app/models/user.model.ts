export interface User {
  id: string;
  name: string;
  email: string;
  role: 'Admin' | 'Hotel' | 'User' | 'DeliveryPartner';
  token: string;
  refreshToken: string;
}
