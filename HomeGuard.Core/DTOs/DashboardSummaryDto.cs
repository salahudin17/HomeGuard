using HomeGuard.Core.DTOs.Alerts;
using HomeGuard.Core.DTOs.Attacks;

namespace HomeGuard.Core.DTOs.Dashboard;

public class DashboardSummaryDto
{
    public int TotalDevices { get; set; }

    public int OnlineDevices { get; set; }

    public int OfflineDevices { get; set; }

    public int UnreadAlerts { get; set; }

    public int UnresolvedAttacks { get; set; }

    public List<AlertDto> RecentAlerts { get; set; } = new();

    public List<AttackDto> RecentAttacks { get; set; } = new();
}
