using System.Globalization;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using MqttPanel.Business.Checks;
using MqttPanel.Data;
using MqttPanel.DataAccess;
using MqttPanel.Business.Services;
using MqttPanel.Business.Workers;

CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;
var config = builder.Configuration;

services.AddControllers();
services.AddEndpointsApiExplorer();
services.AddSwaggerGen(o =>
{
    var bearer = new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
    };
    o.AddSecurityDefinition("Bearer", bearer);
    o.AddSecurityRequirement(new OpenApiSecurityRequirement { [bearer] = [] });
});

services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o => o.TokenValidationParameters = new TokenValidationParameters
    {
        ValidIssuer = config["Jwt:Issuer"],
        ValidateAudience = false,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!))
    });
services.AddAuthorization();
services.AddDbContext<AppDbContext>(o => o.UseNpgsql(config.GetConnectionString("Default")));

services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
services.AddScoped(typeof(IReadRepository<>), typeof(Repository<>));
services.AddScoped(typeof(IWriteRepository<>), typeof(Repository<>));
services.AddScoped<IAlarmChecker, AlarmChecker>();
services.AddScoped<ITelemetryService, TelemetryService>();
services.AddScoped<IAuthService, AuthService>();

services.AddTransient<IThresholdCheck, GreaterThanCheck>();
services.AddTransient<IThresholdCheck, LessThanCheck>();

services.AddSingleton<ITokenService, TokenService>();
services.AddSingleton<MqttConnection>();
services.AddSingleton<IMqttPublisher>(sp => sp.GetRequiredService<MqttConnection>());
services.AddSingleton<IMqttSubscriber>(sp => sp.GetRequiredService<MqttConnection>());
services.AddHostedService<MqttListener>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureCreated();
    scope.ServiceProvider.GetRequiredService<IAuthService>()
        .Register(config["Admin:Username"]!, config["Admin:Password"]!, "Admin");
}

app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.Run();
