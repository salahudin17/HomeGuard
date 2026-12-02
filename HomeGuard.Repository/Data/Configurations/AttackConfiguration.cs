using HomeGuard.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace HomeGuard.Repository.Data.Configurations;

public class AttackConfiguration : IEntityTypeConfiguration<Attack>
{
    public void Configure(EntityTypeBuilder<Attack> builder)
    {
        builder.HasKey(a => a.Id);

        builder.Property(a => a.AttackType).IsRequired().HasMaxLength(50);
        builder.Property(a => a.Description).IsRequired().HasMaxLength(1000);
        builder.Property(a => a.Severity).IsRequired().HasMaxLength(20);

        builder.HasIndex(a => a.DetectedAt);

        builder.HasOne(a => a.Device)
               .WithMany()
               .HasForeignKey(a => a.DeviceId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}

