using HomeGuard.Core.DTOs.Alerts;
using HomeGuard.Core.Entities;
using HomeGuard.Core.Interfaces;
using HomeGuard.Service.Mappings;

namespace HomeGuard.Service.Services;

public class AlertService : IAlertService
{
    private static readonly string[] Includes =
        { $"{nameof(Alert.Attack)}.{nameof(Attack.Device)}" };

    private readonly IUnitOfWork _unitOfWork;

    public AlertService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<AlertDto>> GetAllAsync(bool unreadOnly = false)
    {
        var repository = _unitOfWork.Repository<Alert>();

        var alerts = unreadOnly
            ? await repository.FindAsync(a => !a.IsRead, Includes)
            : await repository.GetAllAsync(Includes);

        return alerts
            .OrderByDescending(a => a.CreatedAt)
            .Select(a => a.ToDto())
            .ToList();
    }

    public async Task<AlertDto?> GetByIdAsync(int id)
    {
        var alert = await _unitOfWork.Repository<Alert>().GetByIdAsync(id, Includes);

        return alert?.ToDto();
    }

    public async Task<bool> MarkAsReadAsync(int id)
    {
        var alert = await _unitOfWork.Repository<Alert>().GetByIdAsync(id);
        if (alert is null)
        {
            return false;
        }

        alert.IsRead = true;
        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    public async Task<int> MarkAllAsReadAsync()
    {
        var repository = _unitOfWork.Repository<Alert>();

        var unread = await repository.FindAsync(a => !a.IsRead);

        foreach (var alert in unread)
        {
            alert.IsRead = true;
            repository.Update(alert);
        }

        await _unitOfWork.SaveChangesAsync();

        return unread.Count;
    }
}
