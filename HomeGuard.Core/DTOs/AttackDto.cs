namespace HomeGuard.Core.DTOs.Attacks;

public class AttackDto
{
    public int Id { get; set; }

    public string AttackType { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string Severity { get; set; } = string.Empty;

    public DateTime DetectedAt { get; set; }

    public bool IsResolved { get; set; }

    public int DeviceId { get; set; }

    public string DeviceName { get; set; } = string.Empty;
}
