using HomeGuard.Core.DTOs.Notifications;

namespace HomeGuard.Core.Interfaces;

public interface INotificationService
{
    Task<IReadOnlyList<NotificationDto>> GetByUserIdAsync(int userId);

    Task<int> GetUnreadCountAsync(int userId);

    Task<bool> MarkAsReadAsync(int id);
}
