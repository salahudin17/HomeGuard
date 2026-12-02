using HomeGuard.Core.DTOs.Notifications;
using HomeGuard.Core.Entities;
using HomeGuard.Core.Interfaces;
using HomeGuard.Service.Mappings;

namespace HomeGuard.Service.Services;

public class NotificationService : INotificationService
{
    private readonly IUnitOfWork _unitOfWork;

    public NotificationService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<NotificationDto>> GetByUserIdAsync(int userId)
    {
        var notifications = await _unitOfWork.Repository<Notification>()
            .FindAsync(n => n.UserId == userId);

        return notifications
            .OrderByDescending(n => n.CreatedAt)
            .Select(n => n.ToDto())
            .ToList();
    }

    public async Task<int> GetUnreadCountAsync(int userId)
    {
        return await _unitOfWork.Repository<Notification>()
            .CountAsync(n => n.UserId == userId && !n.IsRead);
    }

    public async Task<bool> MarkAsReadAsync(int id)
    {
        var notification = await _unitOfWork.Repository<Notification>().GetByIdAsync(id);
        if (notification is null)
        {
            return false;
        }

        notification.IsRead = true;
        await _unitOfWork.SaveChangesAsync();

        return true;
    }
}
