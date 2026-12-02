using System;
using System.Collections.Generic;
using System.Text;


namespace HomeGuard.Core.Entities;

public class AIInsight
{
    public int Id { get; set; }

    public string Prediction { get; set; } = string.Empty;

    public string Explanation { get; set; } = string.Empty;

    public double ConfidenceScore { get; set; }

    public DateTime AnalyzedAt { get; set; } = DateTime.UtcNow;

    // Foreign Key
    public int DeviceId { get; set; }

    // Navigation Property
    public Device Device { get; set; } = null!;
}

