using HomeGuard.Core.DTOs.Dashboard;

namespace HomeGuard.Core.Interfaces;

public interface IDashboardService
{
    Task<DashboardSummaryDto> GetSummaryAsync();
}
