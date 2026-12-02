namespace HomeGuard.Core.DTOs.SecurityEvents;

public class SecurityEventDto
{
    public int Id { get; set; }

    public string EventType { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public DateTime Timestamp { get; set; }

    public string SourceIp { get; set; } = string.Empty;

    public string Severity { get; set; } = string.Empty;

    public int DeviceId { get; set; }

    public string DeviceName { get; set; } = string.Empty;
}
