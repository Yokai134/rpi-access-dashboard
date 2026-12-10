using Dashboard.Core.Abstractions;
using Dashboard.Core.Services;
using Dashboard.Infrastructure.Api;
using Dashboard.Infrastructure.Services;
using Dashboard.Web.DTO;
using LoginRequest = Dashboard.Web.DTO.LoginRequest;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IApiSettings>(new ApiSettings
{
    SensorsBaseUrl = builder.Configuration["ApiUrls:Sensors"] ?? "http://localhost:5001",
    ActuatorBaseUrl = builder.Configuration["ApiUrls:Actuator"] ?? "http://localhost:5002"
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
/// Авторизация.
/// </summary>
/// <param name="req">DTO с логином и паролем.</param>
/// <param name="service">Главный сервис.</param>
/// <returns>Данные сессии.</returns>
app.MapPost("/api/login", async (LoginRequest req, DashboardService service) =>
{
    Console.WriteLine($"!!! ПОЛУЧЕН ЗАПРОС НА ЛОГИН: {req.Login} !!!"); // <--- ДОБАВЬ ЭТО

    var session = await service.LoginAsync(req.Login, req.Password);

    Console.WriteLine($"!!! РЕЗУЛЬТАТ: {(session != null ? "OK" : "FAIL")} !!!"); // <--- И ЭТО

    return session != null ? Results.Ok(session) : Results.Unauthorized();
});

/// <summary>
/// Получить историю (с кэшем).
/// </summary>
/// <param name="service">Главный сервис.</param>
/// <returns>Список событий.</returns>
app.MapGet("/api/history", async (Guid? userId, DashboardService service) =>
    Results.Ok(await service.GetHistoryAsync(userId)));

/// <summary>
/// Открыть дверь.
/// </summary>
/// <param name="req">DTO с ID пользователя и двери.</param>
/// <param name="ctx">HTTP-контекст.</param>
/// <param name="service">Главный сервис.</param>
/// <returns>Результат операции.</returns>
app.MapPost("/api/open", async (OpenDoorRequest req, HttpContext ctx, DashboardService service) =>
{
    var token = ctx.Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
    if (string.IsNullOrEmpty(token)) return Results.Unauthorized();

    var result = await service.OpenDoorAsync(req.UserId, req.DeviceId, token);
    return result ? Results.Ok() : Results.BadRequest();
});

app.MapPost("/api/access/request", async (RequestAccessDto req, HttpContext ctx, DashboardService service) =>
{
    // Проверяем токен
    var token = ctx.Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
    if (string.IsNullOrEmpty(token)) return Results.Unauthorized();

    // Передаем ID и токен в сервис
    var result = await service.RequestAccessAsync(req.UserId, token);
    return result ? Results.Ok() : Results.BadRequest();
});

app.Run();