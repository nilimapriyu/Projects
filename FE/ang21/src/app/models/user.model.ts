export interface User {
  id: string;
  name: string;
  email: string;
  role: 'Admin' | 'Hotel' | 'User' | 'DeliveryPartner';
   phoneNumber?: string;
  token: string;
  refreshToken: string;
}
