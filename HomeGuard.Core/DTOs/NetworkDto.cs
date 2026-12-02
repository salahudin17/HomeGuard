namespace HomeGuard.Core.DTOs.Networks;

public class NetworkDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; }

    public int DeviceCount { get; set; }
}
