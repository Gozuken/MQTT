using System.Globalization;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using MqttPanel.Business.Checks;
using MqttPanel.Business.Mqtt;
using MqttPanel.Business.Services;
using MqttPanel.DataAccess;

CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture; // 24.5 (virgül değil nokta)

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;
var config = builder.Configuration;

services.AddControllers();
services.AddCors(o => o.AddDefaultPolicy(p => p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

// Swagger'da "Authorize" butonu ile token girilebilsin
services.AddSwaggerGen(o =>
{
    var bearer = new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
    };
    o.AddSecurityDefinition("Bearer", bearer);
    o.AddSecurityRequirement(new OpenApiSecurityRequirement { [bearer] = [] });
});

// JWT: istekteki token'ın bizim anahtarımızla imzalandığını kontrol eder
services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o => o.TokenValidationParameters = new TokenValidationParameters
    {
        ValidIssuer = config["Jwt:Issuer"],
        ValidateAudience = false,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!))
    });

services.AddDbContext<AppDbContext>(o => o.UseNpgsql(config.GetConnectionString("Default")));

// Scoped: her istek (veya MQTT mesajı) için yeni nesne, DbContext ile aynı ömür
services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
services.AddScoped<IDeviceService, DeviceService>();
services.AddScoped<ITelemetryService, TelemetryService>();
services.AddScoped<IAlarmService, AlarmService>();
services.AddScoped<IAuthService, AuthService>();

// Transient: durumu olmayan küçük nesneler, her istendiğinde yeni
services.AddTransient<IThresholdCheck, GreaterThanCheck>();
services.AddTransient<IThresholdCheck, LessThanCheck>();

// Singleton: uygulama boyunca tek MQTT bağlantısı
services.AddSingleton<MqttConnection>();
services.AddSingleton<IMqttPublisher>(sp => sp.GetRequiredService<MqttConnection>());
services.AddSingleton<IMqttSubscriber>(sp => sp.GetRequiredService<MqttConnection>());
services.AddHostedService<MqttListener>();

var app = builder.Build();

// Veritabanı ve tablolar yoksa oluştur
using (var scope = app.Services.CreateScope())
    scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureCreated();

app.UseSwagger();
app.UseSwaggerUI();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers().RequireAuthorization(); // Tüm API'ler JWT ile korunur
app.Run();
