using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Dashboard.Core.Abstractions;
using Dashboard.Core.Models;

namespace Dashboard.Core.Services;

/// <summary>
/// Главный сервис дашборда, агрегирующий данные из микросервисов.
/// </summary>
public class DashboardService
{
    private readonly IApiClient _apiClient;
    private readonly IDeviceService _deviceService;
    private readonly IAuthService _authService;

    /// <summary>
    /// Инициализирует сервис.
    /// </summary>
    public DashboardService(IApiClient apiClient, IDeviceService deviceService, IAuthService authService)
    {
        _apiClient = apiClient ?? throw new ArgumentNullException(nameof(apiClient));
        _deviceService = deviceService ?? throw new ArgumentNullException(nameof(deviceService));
        _authService = authService ?? throw new ArgumentNullException(nameof(authService));
    }

    /// <summary>
    /// Получить список дверей (пробрасывает токен).
    /// </summary>
    public async Task<IEnumerable<DeviceDto>> GetDevicesAsync(string token, CancellationToken ct = default)
    {
        return await _deviceService.GetDevicesAsync(token, ct);
    }

    /// <summary>
    /// Получить состояние двери.
    /// </summary>
    public async Task<DeviceStateDto?> GetDeviceStateAsync(Guid deviceId, CancellationToken ct = default)
    {
        return await _deviceService.GetDeviceStateAsync(deviceId, ct);
    }

    /// <summary>
    /// Войти в систему.
    /// </summary>
    public async Task<UserSession?> LoginAsync(string login, string password, CancellationToken ct = default)
    {
        return await _authService.LoginAsync(login, password, ct);
    }

    /// <summary>
    /// Открыть дверь через Sensors.
    /// </summary>
    public async Task<bool> OpenDoorAsync(Guid userId, Guid deviceId, string token, CancellationToken ct = default)
    {
        return await _apiClient.RequestAccessAsync(userId, deviceId, token, ct);
    }

    /// <summary>
    /// Получить список пользователей.
    /// </summary>
    public async Task<IEnumerable<UserDto>> GetUsersAsync(string token, CancellationToken ct = default)
    {
        return await _apiClient.GetUsersAsync(token, ct);
    }

    /// <summary>
    /// Создать новую дверь.
    /// </summary>
    public async Task<bool> CreateDeviceAsync(DeviceDto device, string token, CancellationToken ct = default)
    {
        return await _deviceService.CreateDeviceAsync(device, token, ct);
    }

    /// <summary>
    /// Создать пользователя.
    /// </summary>
    public async Task<bool> CreateUserAsync(UserDto user, string token, CancellationToken ct = default)
    {
        return await _apiClient.CreateUserAsync(user, token, ct);
    }

    /// <summary>
    /// Получить историю событий доступа с фильтрацией.
    /// </summary>
    public async Task<IEnumerable<AccessEventDto>> GetHistoryAsync(Guid? userId, string token, DateTime? dateFrom = null, bool? granted = null, CancellationToken ct = default)
    {
        var events = await _apiClient.GetEventsAsync(userId, token, dateFrom, granted, ct);
        return events.OrderByDescending(e => e.Timestamp);
    }
}