export interface MenuItem {
  id: string;
  restaurantId: string;
  name: string;
  description: string;
  price: number;
  isAvailable: boolean;
  category: string;
  isVeg: boolean;
  imageUrl?: string;
  isBestSeller?: boolean;
}
