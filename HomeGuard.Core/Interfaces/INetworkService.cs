using HomeGuard.Core.DTOs.Networks;

namespace HomeGuard.Core.Interfaces;

public interface INetworkService
{
    Task<IReadOnlyList<NetworkDto>> GetAllAsync();

    Task<NetworkDto?> GetByIdAsync(int id);

    // userId will come from the logged-in user's token once Identity is added
    Task<NetworkDto> CreateAsync(CreateNetworkDto dto, int userId);

    Task<bool> DeleteAsync(int id);
}
