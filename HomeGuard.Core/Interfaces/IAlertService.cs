using HomeGuard.Core.DTOs.Alerts;

namespace HomeGuard.Core.Interfaces;

public interface IAlertService
{
    Task<IReadOnlyList<AlertDto>> GetAllAsync(bool unreadOnly = false);

    Task<AlertDto?> GetByIdAsync(int id);

    Task<bool> MarkAsReadAsync(int id);

    Task<int> MarkAllAsReadAsync();
}
