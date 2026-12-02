using HomeGuard.Core.DTOs.Attacks;
using HomeGuard.Core.Entities;
using HomeGuard.Core.Interfaces;
using HomeGuard.Service.Mappings;

namespace HomeGuard.Service.Services;

public class AttackService : IAttackService
{
    private static readonly string[] Includes = { nameof(Attack.Device) };

    private readonly IUnitOfWork _unitOfWork;

    public AttackService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<AttackDto>> GetAllAsync(bool unresolvedOnly = false)
    {
        var repository = _unitOfWork.Repository<Attack>();

        var attacks = unresolvedOnly
            ? await repository.FindAsync(a => !a.IsResolved, Includes)
            : await repository.GetAllAsync(Includes);

        return attacks
            .OrderByDescending(a => a.DetectedAt)
            .Select(a => a.ToDto())
            .ToList();
    }

    public async Task<AttackDto?> GetByIdAsync(int id)
    {
        var attack = await _unitOfWork.Repository<Attack>().GetByIdAsync(id, Includes);

        return attack?.ToDto();
    }

    public async Task<bool> ResolveAsync(int id)
    {
        var attack = await _unitOfWork.Repository<Attack>().GetByIdAsync(id);
        if (attack is null)
        {
            return false;
        }

        attack.IsResolved = true;
        await _unitOfWork.SaveChangesAsync();

        return true;
    }
}
