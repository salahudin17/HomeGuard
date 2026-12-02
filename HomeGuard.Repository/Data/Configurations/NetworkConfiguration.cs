using HomeGuard.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace HomeGuard.Repository.Data.Configurations;

public class NetworkConfiguration : IEntityTypeConfiguration<Network>
{
    public void Configure(EntityTypeBuilder<Network> builder)
    {
        builder.HasKey(n => n.Id);

        builder.Property(n => n.Name).IsRequired().HasMaxLength(100);
        builder.Property(n => n.Description).HasMaxLength(500);

        builder.HasMany(n => n.Devices)
               .WithOne(d => d.Network)
               .HasForeignKey(d => d.NetworkId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
