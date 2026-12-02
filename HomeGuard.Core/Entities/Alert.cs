using System;
using System.Collections.Generic;
using System.Text;


namespace HomeGuard.Core.Entities;

public class Alert
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;

    public string Severity { get; set; } = string.Empty;

    public bool IsRead { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Foreign Key
    public int AttackId { get; set; }

    // Navigation Property
    public Attack Attack { get; set; } = null!;
}

