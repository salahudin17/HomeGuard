using HomeGuard.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace HomeGuard.Repository.Data.Configurations;

public class AlertConfiguration : IEntityTypeConfiguration<Alert>
{
    public void Configure(EntityTypeBuilder<Alert> builder)
    {
        builder.HasKey(a => a.Id);

        builder.Property(a => a.Title).IsRequired().HasMaxLength(200);
        builder.Property(a => a.Message).IsRequired().HasMaxLength(1000);
        builder.Property(a => a.Severity).IsRequired().HasMaxLength(20);

        builder.HasIndex(a => a.CreatedAt);

        builder.HasOne(a => a.Attack)
               .WithMany()
               .HasForeignKey(a => a.AttackId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
