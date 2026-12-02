using HomeGuard.Core.DTOs.AIInsights;

namespace HomeGuard.Core.Interfaces;

public interface IAIInsightService
{
    Task<IReadOnlyList<AIInsightDto>> GetAllAsync();

    Task<IReadOnlyList<AIInsightDto>> GetByDeviceIdAsync(int deviceId);
}
