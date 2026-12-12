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

    /// <summary>
    /// Инициализирует новый экземпляр сервиса.
    /// </summary>
    /// <param name="apiClient">Клиент для связи с микросервисами.</param>
    /// <param name="deviceService">Сервис для работы с устройствами.</param>
    /// <param name="authService">Сервис авторизации.</param>
    public DashboardService(IApiClient apiClient, IDeviceService deviceService, IAuthService authService)
    {
        _apiClient = apiClient;
        _deviceService = deviceService;
        _authService = authService;
    }

    /// <summary>
    /// Получить историю событий (с фильтром по пользователю).
    /// </summary>
    /// <param name="userId">ID пользователя (null — все события).</param>
    /// <param name="ct">Токен отмены.</param>
    /// <returns>Коллекция DTO событий, отсортированная по времени.</returns>
    public async Task<IEnumerable<AccessEventDto>> GetHistoryAsync(Guid? userId, CancellationToken ct = default)
    {
        var events = await _apiClient.GetEventsAsync(userId, ct);
        return events.OrderByDescending(e => e.Timestamp);
    }

    /// <summary>
    /// Получить список всех дверей.
    /// </summary>
    /// <param name="ct">Токен отмены.</param>
    /// <returns>Коллекция DTO дверей.</returns>
    public async Task<IEnumerable<DeviceDto>> GetDevicesAsync(CancellationToken ct = default)
    {
        // Идем через DeviceService, а не напрямую в ApiClient
        return await _deviceService.GetDevicesAsync(ct);
    }

    /// <summary>
    /// Получить состояние конкретной двери.
    /// </summary>
    /// <param name="deviceId">Идентификатор двери.</param>
    /// <param name="ct">Токен отмены.</param>
    /// <returns>DTO состояния двери или null.</returns>
    public async Task<DeviceStateDto?> GetDeviceStateAsync(Guid deviceId, CancellationToken ct = default)
    {
        // Идем через DeviceService
        return await _deviceService.GetDeviceStateAsync(deviceId, ct);
    }

    /// <summary>
    /// Войти в систему.
    /// </summary>
    /// <param name="login">Логин (номер карты).</param>
    /// <param name="password">Пароль.</param>
    /// <param name="ct">Токен отмены.</param>
    /// <returns>Данные сессии или null.</returns>
    public async Task<UserSession?> LoginAsync(string login, string password, CancellationToken ct = default)
    {
        return await _authService.LoginAsync(login, password, ct);
    }

    /// <summary>
    /// Открыть дверь (напрямую через Actuator).
    /// </summary>
    /// <param name="userId">ID пользователя.</param>
    /// <param name="deviceId">ID двери.</param>
    /// <param name="token">Токен авторизации.</param>
    /// <param name="ct">Токен отмены.</param>
    /// <returns>True, если дверь открыта.</returns>
    public async Task<bool> OpenDoorAsync(Guid userId, Guid deviceId, string token, CancellationToken ct = default)
    {
        return await _apiClient.OpenDoorAsync(userId, deviceId, token, ct);
    }

    /// <summary>
    /// Запросить доступ (отправить ID в Сенсор).
    /// </summary>
    /// <param name="userId">ID пользователя.</param>
    /// <param name="token">Токен авторизации.</param>
    /// <param name="ct">Токен отмены.</param>
    /// <returns>True, если доступ разрешен.</returns>
    public async Task<bool> RequestAccessAsync(Guid userId, string token, CancellationToken ct = default)
    {
        return await _apiClient.RequestAccessAsync(userId, token, ct);
    }

    /// <summary>
    /// Получить список всех пользователей (проксирует запрос в Сенсор).
    /// </summary>
    /// <param name="token">Токен авторизации.</param>
    /// <param name="ct">Токен отмены.</param>
    /// <returns>Коллекция DTO пользователей.</returns>
    public async Task<IEnumerable<UserDto>> GetUsersAsync(string token, CancellationToken ct = default)
    {
        return await _apiClient.GetUsersAsync(token, ct);
    }

    /// <summary>
    /// Создать новую дверь.
    /// </summary>
    /// <param name="device">DTO с названием и типом двери.</param>
    /// <param name="ct">Токен отмены.</param>
    /// <returns>True, если дверь создана.</returns>
    public async Task<bool> CreateDeviceAsync(DeviceDto device, CancellationToken ct = default)
    {
        return await _deviceService.CreateDeviceAsync(device, ct);
    }

    /// <summary>
    /// Создать нового пользователя.
    /// </summary>
    public async Task<bool> CreateUserAsync(UserDto user, string token, CancellationToken ct = default)
    {
        return await _apiClient.CreateUserAsync(user, token, ct);
    }
}