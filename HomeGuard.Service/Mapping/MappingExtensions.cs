using HomeGuard.Core.DTOs.AIInsights;
using HomeGuard.Core.DTOs.Alerts;
using HomeGuard.Core.DTOs.Attacks;
using HomeGuard.Core.DTOs.Devices;
using HomeGuard.Core.DTOs.Networks;
using HomeGuard.Core.DTOs.Notifications;
using HomeGuard.Core.DTOs.SecurityEvents;
using HomeGuard.Core.Entities;

namespace HomeGuard.Service.Mappings;

public static class MappingExtensions
{
    // Device
    public static DeviceDto ToDto(this Device device) => new()
    {
        Id = device.Id,
        Name = device.Name,
        DeviceType = device.DeviceType,
        IpAddress = device.IpAddress,
        MacAddress = device.MacAddress,
        IsOnline = device.IsOnline,
        LastSeen = device.LastSeen,
        NetworkId = device.NetworkId,
        NetworkName = device.Network?.Name ?? string.Empty
    };

    public static Device ToEntity(this CreateDeviceDto dto) => new()
    {
        Name = dto.Name,
        DeviceType = dto.DeviceType,
        IpAddress = dto.IpAddress,
        MacAddress = dto.MacAddress,
        NetworkId = dto.NetworkId,
        IsOnline = false,
        LastSeen = DateTime.UtcNow
    };

    // Alert (needs Attack.Device loaded)
    public static AlertDto ToDto(this Alert alert) => new()
    {
        Id = alert.Id,
        Title = alert.Title,
        Message = alert.Message,
        Severity = alert.Severity,
        IsRead = alert.IsRead,
        CreatedAt = alert.CreatedAt,
        AttackId = alert.AttackId,
        AttackType = alert.Attack?.AttackType ?? string.Empty,
        DeviceName = alert.Attack?.Device?.Name ?? string.Empty
    };

    // Attack (needs Device loaded)
    public static AttackDto ToDto(this Attack attack) => new()
    {
        Id = attack.Id,
        AttackType = attack.AttackType,
        Description = attack.Description,
        Severity = attack.Severity,
        DetectedAt = attack.DetectedAt,
        IsResolved = attack.IsResolved,
        DeviceId = attack.DeviceId,
        DeviceName = attack.Device?.Name ?? string.Empty
    };

    // SecurityEvent (needs Device loaded)
    public static SecurityEventDto ToDto(this SecurityEvent securityEvent) => new()
    {
        Id = securityEvent.Id,
        EventType = securityEvent.EventType,
        Description = securityEvent.Description,
        Timestamp = securityEvent.Timestamp,
        SourceIp = securityEvent.SourceIp,
        Severity = securityEvent.Severity,
        DeviceId = securityEvent.DeviceId,
        DeviceName = securityEvent.Device?.Name ?? string.Empty
    };

    // AIInsight (needs Device loaded)
    public static AIInsightDto ToDto(this AIInsight insight) => new()
    {
        Id = insight.Id,
        Prediction = insight.Prediction,
        Explanation = insight.Explanation,
        ConfidenceScore = insight.ConfidenceScore,
        AnalyzedAt = insight.AnalyzedAt,
        DeviceId = insight.DeviceId,
        DeviceName = insight.Device?.Name ?? string.Empty
    };

    // Network (needs Devices loaded for DeviceCount)
    public static NetworkDto ToDto(this Network network) => new()
    {
        Id = network.Id,
        Name = network.Name,
        Description = network.Description,
        CreatedAt = network.CreatedAt,
        DeviceCount = network.Devices?.Count ?? 0
    };

    public static Network ToEntity(this CreateNetworkDto dto, int userId) => new()
    {
        Name = dto.Name,
        Description = dto.Description,
        UserId = userId
    };

    // Notification
    public static NotificationDto ToDto(this Notification notification) => new()
    {
        Id = notification.Id,
        Title = notification.Title,
        Message = notification.Message,
        IsRead = notification.IsRead,
        CreatedAt = notification.CreatedAt
    };
}
