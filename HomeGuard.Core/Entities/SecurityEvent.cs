using System;
using System.Collections.Generic;
using System.Text;


namespace HomeGuard.Core.Entities;

public class SecurityEvent
{
    public int Id { get; set; }

    public string EventType { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    public string SourceIp { get; set; } = string.Empty;

    public string Severity { get; set; } = string.Empty;

    // Foreign Key
    public int DeviceId { get; set; }

    // Navigation Property
    public Device Device { get; set; } = null!;
}

