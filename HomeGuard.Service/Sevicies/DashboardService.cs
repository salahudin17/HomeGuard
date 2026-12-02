using HomeGuard.Core.DTOs.Dashboard;
using HomeGuard.Core.Entities;
using HomeGuard.Core.Interfaces;
using HomeGuard.Service.Mappings;

namespace HomeGuard.Service.Services;

public class DashboardService : IDashboardService
{
    private const int RecentItemsCount = 5;

    private readonly IUnitOfWork _unitOfWork;

    public DashboardService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<DashboardSummaryDto> GetSummaryAsync()
    {
        var devices = _unitOfWork.Repository<Device>();
        var alerts = _unitOfWork.Repository<Alert>();
        var attacks = _unitOfWork.Repository<Attack>();

        var totalDevices = await devices.CountAsync();
        var onlineDevices = await devices.CountAsync(d => d.IsOnline);
        var unreadAlerts = await alerts.CountAsync(a => !a.IsRead);
        var unresolvedAttacks = await attacks.CountAsync(a => !a.IsResolved);

        var allAlerts = await alerts.GetAllAsync($"{nameof(Alert.Attack)}.{nameof(Attack.Device)}");
        var allAttacks = await attacks.GetAllAsync(nameof(Attack.Device));

        return new DashboardSummaryDto
        {
            TotalDevices = totalDevices,
            OnlineDevices = onlineDevices,
            OfflineDevices = totalDevices - onlineDevices,
            UnreadAlerts = unreadAlerts,
            UnresolvedAttacks = unresolvedAttacks,
            RecentAlerts = allAlerts
                .OrderByDescending(a => a.CreatedAt)
                .Take(RecentItemsCount)
                .Select(a => a.ToDto())
                .ToList(),
            RecentAttacks = allAttacks
                .OrderByDescending(a => a.DetectedAt)
                .Take(RecentItemsCount)
                .Select(a => a.ToDto())
                .ToList()
        };
    }
}
