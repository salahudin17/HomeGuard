using HomeGuard.Core.DTOs.AIInsights;
using HomeGuard.Core.Entities;
using HomeGuard.Core.Interfaces;
using HomeGuard.Service.Mappings;

namespace HomeGuard.Service.Services;

public class AIInsightService : IAIInsightService
{
    private static readonly string[] Includes = { nameof(AIInsight.Device) };

    private readonly IUnitOfWork _unitOfWork;

    public AIInsightService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<AIInsightDto>> GetAllAsync()
    {
        var insights = await _unitOfWork.Repository<AIInsight>().GetAllAsync(Includes);

        return insights
            .OrderByDescending(i => i.AnalyzedAt)
            .Select(i => i.ToDto())
            .ToList();
    }

    public async Task<IReadOnlyList<AIInsightDto>> GetByDeviceIdAsync(int deviceId)
    {
        var insights = await _unitOfWork.Repository<AIInsight>()
            .FindAsync(i => i.DeviceId == deviceId, Includes);

        return insights
            .OrderByDescending(i => i.AnalyzedAt)
            .Select(i => i.ToDto())
            .ToList();
    }
}
