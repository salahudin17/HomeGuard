using HomeGuard.Core.DTOs.SecurityEvents;

namespace HomeGuard.Core.Interfaces;

public interface ISecurityEventService
{
    Task<IReadOnlyList<SecurityEventDto>> GetAllAsync();

    Task<IReadOnlyList<SecurityEventDto>> GetByDeviceIdAsync(int deviceId);
}
