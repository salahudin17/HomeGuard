using System;
using System.Collections.Generic;
using System.Text;


namespace HomeGuard.Core.Entities;

public class Device
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string DeviceType { get; set; } = string.Empty;

    public string IpAddress { get; set; } = string.Empty;

    public string? MacAddress { get; set; }

    public bool IsOnline { get; set; }

    public DateTime LastSeen { get; set; }

    // Foreign Key
    public int NetworkId { get; set; }

    // Navigation Property
    public Network Network { get; set; } = null!;
}
