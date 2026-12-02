namespace HomeGuard.Core.DTOs.Devices;

public class DeviceDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string DeviceType { get; set; } = string.Empty;

    public string IpAddress { get; set; } = string.Empty;

    public string? MacAddress { get; set; }

    public bool IsOnline { get; set; }

    public DateTime LastSeen { get; set; }

    public int NetworkId { get; set; }

    public string NetworkName { get; set; } = string.Empty;
}
