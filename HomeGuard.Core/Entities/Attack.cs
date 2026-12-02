using System;
using System.Collections.Generic;
using System.Text;


namespace HomeGuard.Core.Entities;

public class Attack
{
    public int Id { get; set; }

    public string AttackType { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string Severity { get; set; } = string.Empty;

    public DateTime DetectedAt { get; set; } = DateTime.UtcNow;

    public bool IsResolved { get; set; }

    // Foreign Key
    public int DeviceId { get; set; }

    // Navigation Property
    public Device Device { get; set; } = null!;
}
