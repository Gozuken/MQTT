using System.Globalization;
using Microsoft.EntityFrameworkCore;
using MqttPanel.Business.Checks;
using MqttPanel.Data;
using MqttPanel.DataAccess;
using MqttPanel.Business.Services;
using MqttPanel.Business.Workers;

CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;

services.AddControllers();
services.AddEndpointsApiExplorer();
services.AddSwaggerGen();
services.AddDbContext<AppDbContext>(o => o.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
services.AddScoped(typeof(IReadRepository<>), typeof(Repository<>));
services.AddScoped(typeof(IWriteRepository<>), typeof(Repository<>));
services.AddScoped<IAlarmChecker, AlarmChecker>();
services.AddScoped<ITelemetryService, TelemetryService>();

services.AddTransient<IThresholdCheck, GreaterThanCheck>();
services.AddTransient<IThresholdCheck, LessThanCheck>();

services.AddSingleton<MqttConnection>();
services.AddSingleton<IMqttPublisher>(sp => sp.GetRequiredService<MqttConnection>());
services.AddSingleton<IMqttSubscriber>(sp => sp.GetRequiredService<MqttConnection>());
services.AddHostedService<MqttListener>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
    scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureCreated();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();
app.Run();
