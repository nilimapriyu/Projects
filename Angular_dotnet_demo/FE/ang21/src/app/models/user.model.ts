export interface User {
  id: string;
  userCode?: string;
  name: string;
  email: string;
  role: 'Admin' | 'Hotel' | 'User' | 'DeliveryPartner';
   phoneNumber?: string;
   profileImageUrl?: string | null;
  token: string;
  refreshToken: string;
}
