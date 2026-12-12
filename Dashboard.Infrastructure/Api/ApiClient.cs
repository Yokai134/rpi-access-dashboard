using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Net.Http.Json;
using Dashboard.Core.Abstractions;
using Dashboard.Core.Models;
using Microsoft.Extensions.Logging;

namespace Dashboard.Infrastructure.Api;

/// <summary>
/// HTTP-клиент для взаимодействия с микросервисами Sensors и Actuator.
/// </summary>
public class ApiClient : IApiClient
{
    private readonly HttpClient _httpClient;
    private readonly IApiSettings _settings;
    private readonly ILogger<ApiClient> _logger;

    /// <summary>
    /// Инициализирует новый экземпляр HTTP-клиента.
    /// </summary>
    /// <param name="httpClient">Экземпляр HttpClient для запросов.</param>
    /// <param name="settings">Настройки с адресами микросервисов.</param>
    /// <param name="logger">Логгер для записи событий.</param>
    public ApiClient(HttpClient httpClient, IApiSettings settings, ILogger<ApiClient> logger)
    {
        _httpClient = httpClient;
        _settings = settings;
        _logger = logger;
    }

    /// <summary>
    /// Получить историю событий (с фильтрацией по пользователю).
    /// </summary>
    /// <param name="userId">ID пользователя для фильтрации (null — все события).</param>
    /// <param name="ct">Токен отмены операции.</param>
    /// <returns>Коллекция DTO событий.</returns>
    public async Task<IEnumerable<AccessEventDto>> GetEventsAsync(Guid? userId, CancellationToken ct = default)
    {
        try
        {
            var url = $"{_settings.SensorsBaseUrl}/api/events";
            if (userId.HasValue) url += $"?userId={userId}";

            _logger.LogInformation("Запрос к Sensors: GET {Url}", url);
            var response = await _httpClient.GetFromJsonAsync<IEnumerable<AccessEventDto>>(url, ct);
            return response ?? Enumerable.Empty<AccessEventDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка получения событий");
            return Enumerable.Empty<AccessEventDto>();
        }
    }

    /// <summary>
    /// Отправить команду на открытие двери в сервис Actuator.
    /// </summary>
    /// <param name="userId">Идентификатор пользователя.</param>
    /// <param name="deviceId">Идентификатор двери.</param>
    /// <param name="token">Токен авторизации.</param>
    /// <param name="ct">Токен отмены операции.</param>
    /// <returns>True, если дверь успешно открыта.</returns>
    public async Task<bool> OpenDoorAsync(Guid userId, Guid deviceId, string token, CancellationToken ct = default)
    {
        try
        {
            var url = $"{_settings.ActuatorBaseUrl}/api/open";
            _logger.LogInformation("Запрос к Actuator: POST {Url}", url);

            var request = new HttpRequestMessage(HttpMethod.Post, url);
            request.Headers.Add("Authorization", $"Bearer {token}");
            request.Content = JsonContent.Create(new { UserId = userId, DeviceId = deviceId });

            var response = await _httpClient.SendAsync(request, ct);

            _logger.LogInformation("Ответ от Actuator: {StatusCode}", response.StatusCode);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка отправки команды в Actuator");
            return false;
        }
    }

    /// <summary>
    /// Отправить логин и пароль в сервис Sensors для авторизации.
    /// </summary>
    /// <param name="login">Логин (номер карты).</param>
    /// <param name="password">Пароль.</param>
    /// <param name="ct">Токен отмены операции.</param>
    /// <returns>Данные сессии или null, если доступ запрещен.</returns>
    public async Task<UserSession?> LoginAsync(string login, string password, CancellationToken ct = default)
    {
        try
        {
            var url = $"{_settings.SensorsBaseUrl}/api/auth/login";
            _logger.LogInformation("Запрос логина к Sensors: POST {Url}", url);

            var response = await _httpClient.PostAsJsonAsync(url, new { login, password }, ct);
            _logger.LogInformation("Ответ от Sensors (логин): {StatusCode}", response.StatusCode);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Sensors отказал в логине. Код: {StatusCode}", response.StatusCode);
                return null;
            }

            var session = await response.Content.ReadFromJsonAsync<UserSession>(cancellationToken: ct);
            _logger.LogInformation("Успешный логин. Пользователь: {Name}", session?.FullName);
            return session;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при логине через Sensors");
            return null;
        }
    }

    /// <summary>
    /// Получить список всех дверей из сервиса Actuator.
    /// </summary>
    /// <param name="ct">Токен отмены операции.</param>
    /// <returns>Коллекция DTO дверей.</returns>
    public async Task<IEnumerable<DeviceDto>> GetDevicesAsync(CancellationToken ct = default)
    {
        try
        {
            var url = $"{_settings.ActuatorBaseUrl}/api/devices";
            _logger.LogInformation("Запрос к Actuator: GET {Url}", url);

            var response = await _httpClient.GetFromJsonAsync<IEnumerable<DeviceDto>>(url, ct);
            return response ?? Enumerable.Empty<DeviceDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при получении списка дверей");
            return Enumerable.Empty<DeviceDto>();
        }
    }

    /// <summary>
    /// Запросить доступ (отправить ID пользователя в Sensors).
    /// </summary>
    /// <param name="userId">ID пользователя.</param>
    /// <param name="token">Токен авторизации.</param>
    /// <param name="ct">Токен отмены операции.</param>
    /// <returns>True, если доступ разрешен.</returns>
    public async Task<bool> RequestAccessAsync(Guid userId, string token, CancellationToken ct = default)
    {
        try
        {
            var url = $"{_settings.SensorsBaseUrl}/api/access/request";
            _logger.LogInformation("Запрос доступа к Sensors: POST {Url}", url);

            var request = new HttpRequestMessage(HttpMethod.Post, url);
            request.Headers.Add("Authorization", $"Bearer {token}");
            request.Content = JsonContent.Create(new { userId });

            var response = await _httpClient.SendAsync(request, ct);
            _logger.LogInformation("Ответ от Sensors (доступ): {StatusCode}", response.StatusCode);

            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка запроса доступа в Sensors");
            return false;
        }
    }

    /// <summary>
    /// Получить текущее состояние двери (открыта/закрыта/сломана).
    /// </summary>
    /// <param name="ct">Токен отмены операции.</param>
    /// <returns>DTO состояния двери или null при ошибке.</returns>
    public async Task<DeviceStateDto?> GetDeviceStateAsync(CancellationToken ct = default)
    {
        try
        {
            var url = $"{_settings.ActuatorBaseUrl}/api/state";
            _logger.LogInformation("Запрос к Actuator: GET {Url}", url);

            return await _httpClient.GetFromJsonAsync<DeviceStateDto>(url, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка получения статуса двери");
            return null;
        }
    }

    /// <summary>
    /// Получить список всех пользователей из сервиса Sensors.
    /// </summary>
    /// <param name="token">Токен авторизации.</param>
    /// <param name="ct">Токен отмены операции.</param>
    /// <returns>Коллекция DTO пользователей.</returns>
    public async Task<IEnumerable<UserDto>> GetUsersAsync(string token, CancellationToken ct = default)
    {
        try
        {
            var url = $"{_settings.SensorsBaseUrl}/api/users";
            var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.Add("Authorization", $"Bearer {token}");

            var response = await _httpClient.SendAsync(request, ct);
            if (!response.IsSuccessStatusCode) return Enumerable.Empty<UserDto>();

            return await response.Content.ReadFromJsonAsync<IEnumerable<UserDto>>(cancellationToken: ct)
                   ?? Enumerable.Empty<UserDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка получения пользователей");
            return Enumerable.Empty<UserDto>();
        }
    }

    /// <summary>
    /// Создать новую дверь в сервисе Sensors.
    /// </summary>
    /// <param name="device">DTO с названием и типом двери.</param>
    /// <param name="ct">Токен отмены операции.</param>
    /// <returns>True, если дверь создана.</returns>
    public async Task<bool> CreateDeviceAsync(DeviceDto device, CancellationToken ct = default)
    {
        try
        {
            var url = $"{_settings.SensorsBaseUrl}/api/devices/create";
            var response = await _httpClient.PostAsJsonAsync(url, device, ct);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка создания двери");
            return false;
        }
    }

    /// <summary>
    /// Получить текущее состояние двери.
    /// </summary>
    /// <param name="deviceId">ID двери.</param>
    /// <param name="ct">Токен отмены.</param>
    /// <returns>DTO состояния двери или null.</returns>
    public async Task<DeviceStateDto?> GetDeviceStateAsync(Guid deviceId, CancellationToken ct = default)
    {
        try
        {
            var url = $"{_settings.ActuatorBaseUrl}/api/state";
            return await _httpClient.GetFromJsonAsync<DeviceStateDto>(url, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка получения статуса двери");
            return null;
        }
    }

    /// <summary>
    /// Создать нового пользователя.
    /// </summary>
    public async Task<bool> CreateUserAsync(UserDto user, string token, CancellationToken ct = default)
    {
        try
        {
            var url = $"{_settings.SensorsBaseUrl}/api/users";
            var request = new HttpRequestMessage(HttpMethod.Post, url);
            request.Headers.Add("Authorization", $"Bearer {token}");
            request.Content = JsonContent.Create(user);
            var response = await _httpClient.SendAsync(request, ct);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка создания пользователя");
            return false;
        }
    }
}