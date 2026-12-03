using BE.Models;

namespace BE.Services;

public interface IAiService
{
    Task<SmartSearchResponseDto> SmartSearchAsync(SmartSearchRequestDto request);
    Task<EtaPredictionResponseDto> PredictEtaAsync(EtaPredictionRequestDto request);
    Task<ReviewAnalysisResponseDto> AnalyzeReviewsAsync(ReviewAnalysisRequestDto request);
}

