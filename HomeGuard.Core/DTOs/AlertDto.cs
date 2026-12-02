namespace HomeGuard.Core.DTOs.Alerts;

public class AlertDto
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;

    public string Severity { get; set; } = string.Empty;

    public bool IsRead { get; set; }

    public DateTime CreatedAt { get; set; }

    public int AttackId { get; set; }

    public string AttackType { get; set; } = string.Empty;

    public string DeviceName { get; set; } = string.Empty;
}
