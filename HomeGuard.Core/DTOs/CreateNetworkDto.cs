using System.ComponentModel.DataAnnotations;

namespace HomeGuard.Core.DTOs.Networks;

public class CreateNetworkDto
{
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }
}
