using HomeGuard.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace HomeGuard.Repository.Data.Configurations;

public class AIInsightConfiguration : IEntityTypeConfiguration<AIInsight>
{
    public void Configure(EntityTypeBuilder<AIInsight> builder)
    {
        builder.HasKey(i => i.Id);

        builder.Property(i => i.Prediction).IsRequired().HasMaxLength(200);
        builder.Property(i => i.Explanation).IsRequired().HasMaxLength(2000);

        builder.HasIndex(i => i.AnalyzedAt);

        builder.HasOne(i => i.Device)
               .WithMany()
               .HasForeignKey(i => i.DeviceId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
