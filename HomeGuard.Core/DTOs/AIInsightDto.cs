namespace HomeGuard.Core.DTOs.AIInsights;

public class AIInsightDto
{
    public int Id { get; set; }

    public string Prediction { get; set; } = string.Empty;

    public string Explanation { get; set; } = string.Empty;

    public double ConfidenceScore { get; set; }

    public DateTime AnalyzedAt { get; set; }

    public int DeviceId { get; set; }

    public string DeviceName { get; set; } = string.Empty;
}
