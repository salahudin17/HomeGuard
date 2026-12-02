using HomeGuard.Core.DTOs.Attacks;

namespace HomeGuard.Core.Interfaces;

public interface IAttackService
{
    Task<IReadOnlyList<AttackDto>> GetAllAsync(bool unresolvedOnly = false);

    Task<AttackDto?> GetByIdAsync(int id);

    Task<bool> ResolveAsync(int id);
}
