using HomeGuard.Core.DTOs.Devices;
using HomeGuard.Core.Entities;
using HomeGuard.Core.Interfaces;
using HomeGuard.Service.Mappings;

namespace HomeGuard.Service.Services;

public class DeviceService : IDeviceService
{
    private readonly IUnitOfWork _unitOfWork;

    public DeviceService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<DeviceDto>> GetAllAsync()
    {
        var devices = await _unitOfWork.Repository<Device>()
            .GetAllAsync(nameof(Device.Network));

        return devices.Select(d => d.ToDto()).ToList();
    }

    public async Task<DeviceDto?> GetByIdAsync(int id)
    {
        var device = await _unitOfWork.Repository<Device>()
            .GetByIdAsync(id, nameof(Device.Network));

        return device?.ToDto();
    }

    public async Task<DeviceDto> CreateAsync(CreateDeviceDto dto)
    {
        await EnsureNetworkExistsAsync(dto.NetworkId);

        var repository = _unitOfWork.Repository<Device>();

        var device = dto.ToEntity();
        await repository.AddAsync(device);
        await _unitOfWork.SaveChangesAsync();

        var created = await repository.GetByIdAsync(device.Id, nameof(Device.Network));
        return created!.ToDto();
    }

    public async Task<DeviceDto?> UpdateAsync(int id, UpdateDeviceDto dto)
    {
        var repository = _unitOfWork.Repository<Device>();

        var device = await repository.GetByIdAsync(id);
        if (device is null)
        {
            return null;
        }

        await EnsureNetworkExistsAsync(dto.NetworkId);

        device.Name = dto.Name;
        device.DeviceType = dto.DeviceType;
        device.IpAddress = dto.IpAddress;
        device.MacAddress = dto.MacAddress;
        device.NetworkId = dto.NetworkId;

        await _unitOfWork.SaveChangesAsync();

        var updated = await repository.GetByIdAsync(id, nameof(Device.Network));
        return updated!.ToDto();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var repository = _unitOfWork.Repository<Device>();

        var device = await repository.GetByIdAsync(id);
        if (device is null)
        {
            return false;
        }

        repository.Delete(device);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    private async Task EnsureNetworkExistsAsync(int networkId)
    {
        var exists = await _unitOfWork.Repository<Network>()
            .AnyAsync(n => n.Id == networkId);

        if (!exists)
        {
            throw new KeyNotFoundException($"Network {networkId} was not found.");
        }
    }
}
