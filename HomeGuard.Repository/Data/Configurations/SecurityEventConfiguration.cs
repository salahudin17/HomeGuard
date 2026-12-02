using HomeGuard.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace HomeGuard.Repository.Data.Configurations;

public class SecurityEventConfiguration : IEntityTypeConfiguration<SecurityEvent>
{
    public void Configure(EntityTypeBuilder<SecurityEvent> builder)
    {
        builder.HasKey(e => e.Id);

        builder.Property(e => e.EventType).IsRequired().HasMaxLength(100);
        builder.Property(e => e.Description).IsRequired().HasMaxLength(1000);
        builder.Property(e => e.SourceIp).IsRequired().HasMaxLength(45);
        builder.Property(e => e.Severity).IsRequired().HasMaxLength(20);

        builder.HasIndex(e => e.Timestamp);

        builder.HasOne(e => e.Device)
               .WithMany()
               .HasForeignKey(e => e.DeviceId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
