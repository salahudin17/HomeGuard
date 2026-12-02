using HomeGuard.Core.DTOs.Devices;

namespace HomeGuard.Core.Interfaces;

public interface IDeviceService
{
    Task<IReadOnlyList<DeviceDto>> GetAllAsync();

    Task<DeviceDto?> GetByIdAsync(int id);

    Task<DeviceDto> CreateAsync(CreateDeviceDto dto);

    Task<DeviceDto?> UpdateAsync(int id, UpdateDeviceDto dto);

    Task<bool> DeleteAsync(int id);
}
