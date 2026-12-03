export interface SmartSearchRecommendation {
  item_id: string;
  name: string;
  price: number;
  restaurant_name?: string;
  match_score: number;
  reason: string;
}

export interface SmartSearchResponse {
  query: string;
  total_matched: number;
  recommendations: SmartSearchRecommendation[];
}

export interface EtaPredictionRequest {
  distance_km: number;
  item_count: number;
  is_peak_hour?: boolean;
  is_rainy?: boolean;
}

export interface EtaPredictionResponse {
  distance_km: number;
  estimated_minutes: number;
  confidence_score: number;
  breakdown: {
    kitchen_prep_minutes?: number;
    transit_minutes?: number;
    peak_traffic_buffer_minutes?: number;
    weather_buffer_minutes?: number;
    [key: string]: any;
  };
}

