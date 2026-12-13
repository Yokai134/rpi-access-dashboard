using Dashboard.Core.Abstractions;
using Dashboard.Core.Models;
using Dashboard.Core.Services;
using Dashboard.Infrastructure.Api;
using Dashboard.Infrastructure.Services;
using Dashboard.Web.DTO;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IApiSettings>(new ApiSettings
{
    SensorsBaseUrl = builder.Configuration["ApiUrls:Sensors"] ?? "https://localhost:7001",
    ActuatorBaseUrl = builder.Configuration["ApiUrls:Actuator"] ?? "https://localhost:7002"
});
builder.Services.AddHttpClient<IApiClient, ApiClient>();
builder.Services.AddSingleton<IAuthService, DashboardAuthService>();
builder.Services.AddSingleton<IDeviceService, DashboardDeviceService>();
builder.Services.AddMemoryCache();
builder.Services.AddSingleton<DashboardService>();
builder.Services.AddCors(options => options.AddPolicy("AllowAll", p => p.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));

var app = builder.Build();
app.UseCors("AllowAll");
app.UseDefaultFiles();
app.UseStaticFiles();

/// <summary>
/// Авторизация пользователя.
/// </summary>
app.MapPost("/api/login", async (LoginRequest req, DashboardService service) =>
{
    var session = await service.LoginAsync(req.Login, req.Password);
    return session != null ? Results.Ok(session) : Results.Unauthorized();
}).WithTags("Auth");

/// <summary>
/// Завершение сессии (логаут).
/// </summary>
app.MapPost("/api/logout", async (HttpContext ctx, IApiClient apiClient) =>
{
    var token = ctx.Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
    if (!string.IsNullOrEmpty(token))
    {
        using var client = new HttpClient();
        client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        await client.PostAsync($"{builder.Services.BuildServiceProvider().GetRequiredService<IApiSettings>().SensorsBaseUrl}/api/auth/logout", null);
    }
    return Results.Ok();
}).WithTags("Auth");

/// <summary>
/// Получить историю событий.
/// </summary>
app.MapGet("/api/history", async (HttpContext ctx, DashboardService service, DateTime? dateFrom, bool? granted) =>
{
    var token = ctx.Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
    if (string.IsNullOrEmpty(token)) return Results.Unauthorized();
    var events = await service.GetHistoryAsync(null, token, dateFrom, granted);
    return Results.Ok(events);
}).WithTags("History");

/// <summary>
/// Открыть дверь через Sensors.
/// </summary>
app.MapPost("/api/open", async (OpenDoorRequest req, HttpContext ctx, DashboardService service) =>
{
    var token = ctx.Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
    if (string.IsNullOrEmpty(token)) return Results.Unauthorized();
    var result = await service.OpenDoorAsync(req.UserId, req.DeviceId, token);
    return result ? Results.Ok() : Results.BadRequest(new { error = "Доступ запрещён" });
}).WithTags("Access");

/// <summary>
/// Получить список дверей (с токеном для фильтрации по ролям).
/// </summary>
app.MapGet("/api/devices/list", async (HttpContext ctx, DashboardService service) =>
{
    var token = ctx.Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
    if (string.IsNullOrEmpty(token)) return Results.Unauthorized();
    return Results.Ok(await service.GetDevicesAsync(token));
}).WithTags("Devices");

/// <summary>
/// Получить список пользователей.
/// </summary>
app.MapGet("/api/users", async (HttpContext ctx, DashboardService service) =>
{
    var token = ctx.Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
    if (string.IsNullOrEmpty(token)) return Results.Unauthorized();
    return Results.Ok(await service.GetUsersAsync(token));
}).WithTags("Users");

/// <summary>
/// Создать новую дверь.
/// </summary>
app.MapPost("/api/devices/create", async (DeviceDto device, HttpContext ctx, DashboardService service) =>
{
    var token = ctx.Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
    if (string.IsNullOrEmpty(token)) return Results.Unauthorized();
    var result = await service.CreateDeviceAsync(device, token);
    return result ? Results.Ok() : Results.BadRequest(new { error = "Не удалось создать дверь" });
}).WithTags("Devices");

/// <summary>
/// Создать пользователя.
/// </summary>
app.MapPost("/api/users", async (UserDto user, HttpContext ctx, DashboardService service) =>
{
    var token = ctx.Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
    if (string.IsNullOrEmpty(token)) return Results.Unauthorized();
    var result = await service.CreateUserAsync(user, token);
    return result ? Results.Ok() : Results.BadRequest(new { error = "Не удалось создать пользователя" });
}).WithTags("Users");

app.Run();