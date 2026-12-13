using Microsoft.EntityFrameworkCore;
using MqttPanel.Core.Models;

namespace MqttPanel.DataAccess;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Device> Devices => Set<Device>();
    public DbSet<Telemetry> Telemetries => Set<Telemetry>();
    public DbSet<AlarmRule> AlarmRules => Set<AlarmRule>();
    public DbSet<Alarm> Alarms => Set<Alarm>();

    // Aynı seri numarasıyla iki cihaz kaydedilemez
    protected override void OnModelCreating(ModelBuilder builder) =>
        builder.Entity<Device>().HasIndex(d => d.SerialNo).IsUnique();
}
