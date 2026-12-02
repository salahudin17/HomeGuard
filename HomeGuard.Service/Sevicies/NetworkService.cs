using HomeGuard.Core.DTOs.Networks;
using HomeGuard.Core.Entities;
using HomeGuard.Core.Interfaces;
using HomeGuard.Service.Mappings;

namespace HomeGuard.Service.Services;

public class NetworkService : INetworkService
{
    private static readonly string[] Includes = { nameof(Network.Devices) };

    private readonly IUnitOfWork _unitOfWork;

    public NetworkService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<NetworkDto>> GetAllAsync()
    {
        var networks = await _unitOfWork.Repository<Network>().GetAllAsync(Includes);

        return networks.Select(n => n.ToDto()).ToList();
    }

    public async Task<NetworkDto?> GetByIdAsync(int id)
    {
        var network = await _unitOfWork.Repository<Network>().GetByIdAsync(id, Includes);

        return network?.ToDto();
    }

    public async Task<NetworkDto> CreateAsync(CreateNetworkDto dto, int userId)
    {
        var userExists = await _unitOfWork.Repository<User>().AnyAsync(u => u.Id == userId);
        if (!userExists)
        {
            throw new KeyNotFoundException($"User {userId} was not found.");
        }

        var repository = _unitOfWork.Repository<Network>();

        var network = dto.ToEntity(userId);
        await repository.AddAsync(network);
        await _unitOfWork.SaveChangesAsync();

        var created = await repository.GetByIdAsync(network.Id, Includes);
        return created!.ToDto();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var repository = _unitOfWork.Repository<Network>();

        var network = await repository.GetByIdAsync(id);
        if (network is null)
        {
            return false;
        }

        repository.Delete(network);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }
}
