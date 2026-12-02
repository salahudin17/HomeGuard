using System;
using System.Collections.Generic;
using System.Text;

using HomeGuard.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace HomeGuard.Repository.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Network> Networks => Set<Network>();
    public DbSet<Device> Devices => Set<Device>();
    public DbSet<Attack> Attacks => Set<Attack>();
    public DbSet<Alert> Alerts => Set<Alert>();
    public DbSet<SecurityEvent> SecurityEvents => Set<SecurityEvent>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<AIInsight> AIInsights => Set<AIInsight>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}

