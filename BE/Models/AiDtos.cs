using System.Text.Json.Serialization;

namespace BE.Models;

public class MenuItemAiDto
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;

    [JsonPropertyName("price")]
    public decimal Price { get; set; }

    [JsonPropertyName("category")]
    public string Category { get; set; } = string.Empty;

    [JsonPropertyName("is_veg")]
    public bool IsVeg { get; set; }

    [JsonPropertyName("restaurant_name")]
    public string RestaurantName { get; set; } = string.Empty;
}

public class SmartSearchRequestDto
{
    [JsonPropertyName("query")]
    public string Query { get; set; } = string.Empty;

    [JsonPropertyName("max_price")]
    public decimal? MaxPrice { get; set; }

    [JsonPropertyName("veg_only")]
    public bool? VegOnly { get; set; }

    [JsonPropertyName("available_items")]
    public List<MenuItemAiDto> AvailableItems { get; set; } = new();
}

public class SmartSearchRecommendationDto
{
    [JsonPropertyName("item_id")]
    public string ItemId { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("price")]
    public decimal Price { get; set; }

    [JsonPropertyName("restaurant_name")]
    public string? RestaurantName { get; set; }

    [JsonPropertyName("match_score")]
    public double MatchScore { get; set; }

    [JsonPropertyName("reason")]
    public string Reason { get; set; } = string.Empty;
}

public class SmartSearchResponseDto
{
    [JsonPropertyName("query")]
    public string Query { get; set; } = string.Empty;

    [JsonPropertyName("total_matched")]
    public int TotalMatched { get; set; }

    [JsonPropertyName("recommendations")]
    public List<SmartSearchRecommendationDto> Recommendations { get; set; } = new();
}

public class EtaPredictionRequestDto
{
    [JsonPropertyName("distance_km")]
    public double DistanceKm { get; set; }

    [JsonPropertyName("item_count")]
    public int ItemCount { get; set; } = 1;

    [JsonPropertyName("is_peak_hour")]
    public bool IsPeakHour { get; set; } = false;

    [JsonPropertyName("is_rainy")]
    public bool IsRainy { get; set; } = false;
}

public class EtaPredictionResponseDto
{
    [JsonPropertyName("distance_km")]
    public double DistanceKm { get; set; }

    [JsonPropertyName("estimated_minutes")]
    public int EstimatedMinutes { get; set; }

    [JsonPropertyName("confidence_score")]
    public double ConfidenceScore { get; set; }

    [JsonPropertyName("breakdown")]
    public Dictionary<string, object> Breakdown { get; set; } = new();
}

public class ReviewAnalysisRequestDto
{
    [JsonPropertyName("restaurant_name")]
    public string RestaurantName { get; set; } = "Restaurant";

    [JsonPropertyName("reviews")]
    public List<string> Reviews { get; set; } = new();
}

public class ReviewAnalysisResponseDto
{
    [JsonPropertyName("total_reviews_analyzed")]
    public int TotalReviewsAnalyzed { get; set; }

    [JsonPropertyName("overall_sentiment")]
    public string OverallSentiment { get; set; } = string.Empty;

    [JsonPropertyName("positive_percentage")]
    public double PositivePercentage { get; set; }

    [JsonPropertyName("key_highlights")]
    public List<string> KeyHighlights { get; set; } = new();

    [JsonPropertyName("areas_to_improve")]
    public List<string> AreasToImprove { get; set; } = new();
}

