using System.Globalization;
using MqttPanel.Web.Services;

CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddHttpClient<IApiClient, ApiClient>(c =>
    c.BaseAddress = new Uri(builder.Configuration["ApiUrl"]!));

var app = builder.Build();

app.UseStaticFiles();
app.MapControllerRoute("default", "{controller=Devices}/{action=Index}/{id?}");
app.Run();
