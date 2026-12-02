using System;
using System.Collections.Generic;
using System.Text;
#region
//namespace HomeGuard.Core.Entities;

//public class Network
//{
//    public int Id { get; set; }

//    public string Name { get; set; } = string.Empty;

//    public string? Description { get; set; }

//    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

//    // Navigation Property
//    public ICollection<Device> Devices { get; set; }
//        = new List<Device>();
//}
#endregion
namespace HomeGuard.Core.Entities;

public class Network
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Foreign Key
    public int UserId { get; set; }

    // Navigation Properties
    public User User { get; set; } = null!;

    public ICollection<Device> Devices { get; set; }
        = new List<Device>();
}

