using System.ComponentModel.DataAnnotations;

namespace HomeGuard.Core.DTOs.Devices;

public class UpdateDeviceDto
{
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string DeviceType { get; set; } = string.Empty;

    [Required, MaxLength(45)]
    public string IpAddress { get; set; } = string.Empty;

    [MaxLength(17)]
    public string? MacAddress { get; set; }

    [Required]
    public int NetworkId { get; set; }
}

