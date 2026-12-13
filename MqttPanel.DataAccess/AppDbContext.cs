using Microsoft.EntityFrameworkCore;
using MqttPanel.Core.Models;

namespace MqttPanel.DataAccess;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Device> Devices => Set<Device>();
    public DbSet<Telemetry> Telemetries => Set<Telemetry>();
    public DbSet<AlarmRule> AlarmRules => Set<AlarmRule>();
    public DbSet<Alarm> Alarms => Set<Alarm>();
    public DbSet<User> Users => Set<User>();
}
