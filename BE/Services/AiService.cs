using System.Net.Http.Json;
using BE.Models;
using BE.Repositories;

namespace BE.Services;

public class AiService : IAiService
{
    private readonly HttpClient _httpClient;
    private readonly IRestaurantRepository _restaurantRepository;
    private readonly IMenuRepository _menuRepository;
    private readonly ILogger<AiService> _logger;

    public AiService(
        HttpClient httpClient,
        IRestaurantRepository restaurantRepository,
        IMenuRepository menuRepository,
        ILogger<AiService> logger)
    {
        _httpClient = httpClient;
        _restaurantRepository = restaurantRepository;
        _menuRepository = menuRepository;
        _logger = logger;
    }

    public async Task<SmartSearchResponseDto> SmartSearchAsync(SmartSearchRequestDto request)
    {
        try
        {
            // If client didn't supply menu items, populate from DB
            if (request.AvailableItems == null || request.AvailableItems.Count == 0)
            {
                var restaurants = await _restaurantRepository.GetAllAsync(includePending: false);
                var allItems = new List<MenuItemAiDto>();

                foreach (var rest in restaurants)
                {
                    var items = await _menuRepository.GetByRestaurantIdAsync(rest.Id, onlyAvailable: true);
                    foreach (var it in items)
                    {
                        allItems.Add(new MenuItemAiDto
                        {
                            Id = it.Id.ToString(),
                            Name = it.Name,
                            Description = it.Description ?? string.Empty,
                            Price = it.Price,
                            Category = it.Category.ToString(),
                            IsVeg = it.IsVeg,
                            RestaurantName = rest.Name
                        });
                    }
                }
                request.AvailableItems = allItems;
            }

            _logger.LogInformation("Calling AI microservice for smart search with query: '{Query}', candidates: {Count}", 
                request.Query, request.AvailableItems.Count);

            var response = await _httpClient.PostAsJsonAsync("/api/ai/smart-search", request);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<SmartSearchResponseDto>();
            return result ?? new SmartSearchResponseDto { Query = request.Query };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to call AI microservice for SmartSearch '{Query}'", request.Query);
            return new SmartSearchResponseDto
            {
                Query = request.Query,
                TotalMatched = 0,
                Recommendations = new List<SmartSearchRecommendationDto>()
            };
        }
    }

    public async Task<EtaPredictionResponseDto> PredictEtaAsync(EtaPredictionRequestDto request)
    {
        try
        {
            _logger.LogInformation("Calling AI microservice for ETA prediction: Distance {Distance}km, Items {Count}", 
                request.DistanceKm, request.ItemCount);

            var response = await _httpClient.PostAsJsonAsync("/api/ai/predict-eta", request);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<EtaPredictionResponseDto>();
            return result ?? new EtaPredictionResponseDto { DistanceKm = request.DistanceKm, EstimatedMinutes = 30 };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to call AI microservice for ETA prediction");
            // Graceful fallback
            return new EtaPredictionResponseDto
            {
                DistanceKm = request.DistanceKm,
                EstimatedMinutes = Math.Max(25, (int)(request.DistanceKm * 4) + 15),
                ConfidenceScore = 0.5,
                Breakdown = new Dictionary<string, object> { { "note", "Fallback calculated due to AI service unavailability" } }
            };
        }
    }

    public async Task<ReviewAnalysisResponseDto> AnalyzeReviewsAsync(ReviewAnalysisRequestDto request)
    {
        try
        {
            _logger.LogInformation("Calling AI microservice for review sentiment analysis: {Count} reviews", 
                request.Reviews.Count);

            var response = await _httpClient.PostAsJsonAsync("/api/ai/sentiment-analysis", request);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<ReviewAnalysisResponseDto>();
            return result ?? new ReviewAnalysisResponseDto();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to call AI microservice for review analysis");
            return new ReviewAnalysisResponseDto
            {
                TotalReviewsAnalyzed = request.Reviews.Count,
                OverallSentiment = "Neutral",
                KeyHighlights = new List<string> { "Analysis service temporarily unavailable" }
            };
        }
    }
}

