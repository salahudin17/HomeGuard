using HomeGuard.Core.Interfaces;
using HomeGuard.Service.Services;
using HomeGuard.Repository.Extensions;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddSwaggerGen();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

#region Database
builder.Services.AddRepositoryServices(
    builder.Configuration.GetConnectionString("DefaultConnection")!);
#endregion

#region Mapping Profiles
builder.Services.AddScoped<IDeviceService, DeviceService>();
builder.Services.AddScoped<IAlertService, AlertService>();
builder.Services.AddScoped<IAttackService, AttackService>();
builder.Services.AddScoped<ISecurityEventService, SecurityEventService>();
builder.Services.AddScoped<IAIInsightService, AIInsightService>();
builder.Services.AddScoped<INetworkService, NetworkService>();
builder.Services.AddScoped<INotificationService, NotificationService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
#endregion
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
