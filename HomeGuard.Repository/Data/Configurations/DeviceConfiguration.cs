using HomeGuard.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;


namespace HomeGuard.Repository.Data.Configurations;

public class DeviceConfiguration : IEntityTypeConfiguration<Device>
{
    public void Configure(EntityTypeBuilder<Device> builder)
    {
        builder.HasKey(d => d.Id);

        builder.Property(d => d.Name).IsRequired().HasMaxLength(100);
        builder.Property(d => d.DeviceType).IsRequired().HasMaxLength(50);
        builder.Property(d => d.IpAddress).IsRequired().HasMaxLength(45);
        builder.Property(d => d.MacAddress).HasMaxLength(17);

        builder.HasIndex(d => d.IpAddress);
    }
}

