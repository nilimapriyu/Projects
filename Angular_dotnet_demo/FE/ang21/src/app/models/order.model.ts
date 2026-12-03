export interface OrderItem {
  id: string;
  menuItemId: string;
  menuItemName: string;
  quantity: number;
  price: number;
}

export interface Order {
  id: string;
   orderNumber?: string; 
  customerId: string;
  customerName: string;
  restaurantId: string;
  restaurantName: string;
  deliveryPartnerId?: string;
  deliveryPartnerName?: string;
  status: 'Placed' | 'Preparing' | 'OutForDelivery' | 'Delivered' | 'Cancelled';
  totalAmount: number;
  deliveryAddress: string;
  createdAt: string;
  items: OrderItem[];
}
