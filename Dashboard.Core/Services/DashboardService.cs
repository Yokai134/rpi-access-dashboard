using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Dashboard.Core.Abstractions;
using Dashboard.Core.Models;

namespace Dashboard.Core.Services;

/// <summary>
/// Главный сервис дашборда, агрегирующий данные из всех источников.
/// </summary>
public class DashboardService
{
    private readonly IApiClient _apiClient;
    private readonly IDeviceService _deviceService;
    private readonly IAuthService _authService;

    public DashboardService(IApiClient apiClient, IDeviceService deviceService, IAuthService authService)
    {
        _apiClient = apiClient;
        _deviceService = deviceService;
        _authService = authService;
    }

    /// <summary>Получить историю событий.</summary>
    public async Task<IEnumerable<AccessEventDto>> GetHistoryAsync(CancellationToken ct = default)
    {
        var events = await _apiClient.GetEventsAsync(ct);
        return events.OrderByDescending(e => e.Timestamp);
    }

    /// <summary>Получить список дверей.</summary>
    public async Task<IEnumerable<DeviceDto>> GetDevicesAsync(CancellationToken ct = default)
    {
        return await _deviceService.GetDevicesAsync(ct);
    }

    /// <summary>Войти в систему.</summary>
    public async Task<UserSession?> LoginAsync(string login, string password, CancellationToken ct = default)
    {
        return await _authService.LoginAsync(login, password, ct);
    }

    /// <summary>
    /// Открыть дверь.
    /// </summary>
    public async Task<bool> OpenDoorAsync(Guid userId, Guid deviceId, string token, CancellationToken ct = default)
    {
        return await _apiClient.OpenDoorAsync(userId, deviceId, token, ct);
    }

    /// <summary>
    /// Запросить доступ (отправить ID в Сенсор).
    /// </summary>
    public async Task<bool> RequestAccessAsync(Guid userId, string token, CancellationToken ct = default)
    {
        return await _apiClient.RequestAccessAsync(userId, token, ct);
    }
}