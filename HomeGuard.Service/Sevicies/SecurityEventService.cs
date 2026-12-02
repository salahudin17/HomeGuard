using HomeGuard.Core.DTOs.SecurityEvents;
using HomeGuard.Core.Entities;
using HomeGuard.Core.Interfaces;
using HomeGuard.Service.Mappings;

namespace HomeGuard.Service.Services;

public class SecurityEventService : ISecurityEventService
{
    private static readonly string[] Includes = { nameof(SecurityEvent.Device) };

    private readonly IUnitOfWork _unitOfWork;

    public SecurityEventService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<SecurityEventDto>> GetAllAsync()
    {
        var events = await _unitOfWork.Repository<SecurityEvent>().GetAllAsync(Includes);

        return events
            .OrderByDescending(e => e.Timestamp)
            .Select(e => e.ToDto())
            .ToList();
    }

    public async Task<IReadOnlyList<SecurityEventDto>> GetByDeviceIdAsync(int deviceId)
    {
        var events = await _unitOfWork.Repository<SecurityEvent>()
            .FindAsync(e => e.DeviceId == deviceId, Includes);

        return events
            .OrderByDescending(e => e.Timestamp)
            .Select(e => e.ToDto())
            .ToList();
    }
}
