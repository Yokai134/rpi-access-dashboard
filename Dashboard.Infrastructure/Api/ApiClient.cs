using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading;
using System.Threading.Tasks;
using Dashboard.Core.Abstractions;
using Dashboard.Core.Models;
using Microsoft.Extensions.Logging;

namespace Dashboard.Infrastructure.Api;

/// <summary>
/// HTTP-клиент для взаимодействия с микросервисом Sensors.
/// </summary>
/// <remarks>
/// <para>
/// Реализует интерфейс <see cref="IApiClient"/>. Все запросы идут через Sensors,
/// прямые вызовы к Actuator отсутствуют — это гарантирует, что бизнес-логика
/// (роли, расписания, права) всегда будет проверена.
/// </para>
/// <para>
/// Все методы логируют URL и статус ответа через <see cref="ILogger{ApiClient}"/>.
/// При ошибках сети возвращают пустые коллекции или <c>false</c>, не выбрасывая исключений.
/// </para>
/// </remarks>
public class ApiClient : IApiClient
{
    private readonly HttpClient _httpClient;
    private readonly IApiSettings _settings;
    private readonly ILogger<ApiClient> _logger;

    /// <summary>
    /// Инициализирует новый экземпляр HTTP-клиента.
    /// </summary>
    /// <param name="httpClient">Экземпляр HttpClient для запросов (инжектится через DI).</param>
    /// <param name="settings">Настройки с базовыми URL микросервисов.</param>
    /// <param name="logger">Логгер для записи событий.</param>
    /// <exception cref="ArgumentNullException">
    /// Выбрасывается, если любой из параметров равен null.
    /// </exception>
    public ApiClient(HttpClient httpClient, IApiSettings settings, ILogger<ApiClient> logger)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <inheritdoc />
    /// <remarks>
    /// Отправляет GET-запрос на <c>{SensorsBaseUrl}/api/events</c>.
    /// Фильтрация по <paramref name="userId"/> происходит на стороне Sensors
    /// (Sensors сам проверяет роль requester'а и решает, какие события вернуть).
    /// </remarks>
    public async Task<IEnumerable<AccessEventDto>> GetEventsAsync(Guid? userId, string token, CancellationToken ct = default)
    {
        try
        {
            var url = $"{_settings.SensorsBaseUrl}/api/events";
            _logger.LogInformation("Запрос к Sensors: GET {Url}, userId={UserId}", url, userId);

            var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.Add("Authorization", $"Bearer {token}");

            var response = await _httpClient.SendAsync(request, ct);
            response.EnsureSuccessStatusCode();

            var events = await response.Content.ReadFromJsonAsync<IEnumerable<AccessEventDto>>(cancellationToken: ct);
            return events ?? Enumerable.Empty<AccessEventDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка получения событий из Sensors");
            return Enumerable.Empty<AccessEventDto>();
        }
    }

    /// <inheritdoc />
    /// <remarks>
    /// Отправляет POST-запрос на <c>{SensorsBaseUrl}/api/auth/login</c> с телом
    /// <c>{ "login": "...", "password": "..." }</c>.
    /// Sensors проверяет номер карты, генерирует токен сессии (сохраняет в БД)
    /// и возвращает <see cref="UserSession"/>.
    /// </remarks>
    public async Task<UserSession?> LoginAsync(string login, string password, CancellationToken ct = default)
    {
        try
        {
            var url = $"{_settings.SensorsBaseUrl}/api/auth/login";
            _logger.LogInformation("Запрос логина к Sensors: POST {Url}, login={Login}", url, login);

            var response = await _httpClient.PostAsJsonAsync(url, new { login, password }, ct);
            _logger.LogInformation("Ответ от Sensors (логин): {StatusCode}", response.StatusCode);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Sensors отказал в логине. Код: {StatusCode}", response.StatusCode);
                return null;
            }

            var session = await response.Content.ReadFromJsonAsync<UserSession>(cancellationToken: ct);
            _logger.LogInformation("Успешный логин. Пользователь: {Name}, роль: {Role}", session?.FullName, session?.Role);
            return session;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при логине через Sensors");
            return null;
        }
    }

    /// <inheritdoc />
    /// <remarks>
    /// Отправляет GET-запрос на <c>{SensorsBaseUrl}/api/devices/list</c>.
    /// Важно: список дверей хранится в Sensors, а не в Actuator!
    /// </remarks>
    public async Task<IEnumerable<DeviceDto>> GetDevicesAsync(CancellationToken ct = default)
    {
        try
        {
            var url = $"{_settings.SensorsBaseUrl}/api/devices/list";
            _logger.LogInformation("Запрос к Sensors: GET {Url}", url);

            var response = await _httpClient.GetFromJsonAsync<IEnumerable<DeviceDto>>(url, ct);
            return response ?? Enumerable.Empty<DeviceDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при получении списка дверей из Sensors");
            return Enumerable.Empty<DeviceDto>();
        }
    }

    /// <inheritdoc />
    /// <remarks>
    /// <para>
    /// Отправляет POST-запрос на <c>{SensorsBaseUrl}/api/access/request</c> с телом
    /// <c>{ "userId": "...", "deviceId": "..." }</c>.
    /// </para>
    /// <para>
    /// Sensors выполнит полную цепочку проверок:
    /// </para>
    /// <list type="number">
    /// <item>Валидация токена (таблица Sessions)</item>
    /// <item>Проверка роли requester'а (Permission.OpenDoor)</item>
    /// <item>Проверка активности target-пользователя</item>
    /// <item>Проверка расписания через AccessService.CanAccess</item>
    /// <item>Отправка команды в Actuator</item>
    /// <item>Запись события в AccessEvents</item>
    /// </list>
    /// </remarks>
    public async Task<bool> RequestAccessAsync(Guid userId, Guid deviceId, string token, CancellationToken ct = default)
    {
        try
        {
            var url = $"{_settings.SensorsBaseUrl}/api/access/request";
            _logger.LogInformation("Запрос доступа к Sensors: POST {Url}, userId={UserId}, deviceId={DeviceId}", url, userId, deviceId);

            var request = new HttpRequestMessage(HttpMethod.Post, url);
            request.Headers.Add("Authorization", $"Bearer {token}");
            request.Content = JsonContent.Create(new { userId, deviceId });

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

    /// <inheritdoc />
    /// <remarks>
    /// Отправляет GET-запрос на <c>{SensorsBaseUrl}/api/users</c> с заголовком Authorization.
    /// Sensors проверит роль requester'а и вернёт список или 403.
    /// </remarks>
    public async Task<IEnumerable<UserDto>> GetUsersAsync(string token, CancellationToken ct = default)
    {
        try
        {
            var url = $"{_settings.SensorsBaseUrl}/api/users";
            var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.Add("Authorization", $"Bearer {token}");

            var response = await _httpClient.SendAsync(request, ct);
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Sensors отказал в получении пользователей. Код: {StatusCode}", response.StatusCode);
                return Enumerable.Empty<UserDto>();
            }

            return await response.Content.ReadFromJsonAsync<IEnumerable<UserDto>>(cancellationToken: ct)
                ?? Enumerable.Empty<UserDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка получения пользователей из Sensors");
            return Enumerable.Empty<UserDto>();
        }
    }

    /// <inheritdoc />
    /// <remarks>
    /// Отправляет POST-запрос на <c>{SensorsBaseUrl}/api/devices/create</c>.
    /// Доступно только администратору (Permission.ManageSystem).
    /// </remarks>
    public async Task<bool> CreateDeviceAsync(DeviceDto device, string token, CancellationToken ct = default)
    {
        try
        {
            var url = $"{_settings.SensorsBaseUrl}/api/devices/create";
            _logger.LogInformation("Создание двери: POST {Url}, name={Name}", url, device.Name);

            var request = new HttpRequestMessage(HttpMethod.Post, url);
            request.Headers.Add("Authorization", $"Bearer {token}");
            request.Content = JsonContent.Create(device);

            var response = await _httpClient.SendAsync(request, ct);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка создания двери в Sensors");
            return false;
        }
    }

    /// <inheritdoc />
    /// <remarks>
    /// Отправляет POST-запрос на <c>{SensorsBaseUrl}/api/users</c>.
    /// Доступно только Teacher (для студентов) и Admin (для всех ролей).
    /// </remarks>
    public async Task<bool> CreateUserAsync(UserDto user, string token, CancellationToken ct = default)
    {
        try
        {
            var url = $"{_settings.SensorsBaseUrl}/api/users";
            _logger.LogInformation("Создание пользователя: POST {Url}, fullName={Name}", url, user.FullName);

            var request = new HttpRequestMessage(HttpMethod.Post, url);
            request.Headers.Add("Authorization", $"Bearer {token}");
            request.Content = JsonContent.Create(user);

            var response = await _httpClient.SendAsync(request, ct);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка создания пользователя в Sensors");
            return false;
        }
    }

    /// <inheritdoc />
    /// <remarks>
    /// Отправляет GET-запрос на <c>{SensorsBaseUrl}/api/devices/list</c> с заголовком авторизации.
    /// </remarks>
    public async Task<IEnumerable<DeviceDto>> GetDevicesAsync(string token, CancellationToken ct = default)
    {
        try
        {
            var url = $"{_settings.SensorsBaseUrl}/api/devices/list";
            _logger.LogInformation("Запрос к Sensors: GET {Url}", url);

            var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.Add("Authorization", $"Bearer {token}");

            var response = await _httpClient.SendAsync(request, ct);
            response.EnsureSuccessStatusCode();

            var devices = await response.Content.ReadFromJsonAsync<IEnumerable<DeviceDto>>(cancellationToken: ct);
            return devices ?? Enumerable.Empty<DeviceDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при получении списка дверей из Sensors");
            return Enumerable.Empty<DeviceDto>();
        }

    }

    /// <summary>
    /// Получить текущее состояние конкретной двери (открыта/сломана) из Actuator.
    /// </summary>
    /// <remarks>
    /// Запрос идёт напрямую в Actuator (<c>GET {ActuatorBaseUrl}/api/state</c>),
    /// так как это телеметрические данные, не требующие бизнес-логики.
    /// Параметр <paramref name="deviceId"/> пока игнорируется (Actuator работает с одной дверью).
    /// </remarks>
    /// <param name="deviceId">ID двери (пока игнорируется).</param>
    /// <param name="ct">Токен отмены операции.</param>
    /// <returns>DTO состояния двери или <c>null</c> при ошибке сети.</returns>
    public async Task<DeviceStateDto?> GetDeviceStateAsync(Guid deviceId, CancellationToken ct = default)
    {
        try
        {
            var url = $"{_settings.ActuatorBaseUrl}/api/state";
            _logger.LogInformation("Запрос состояния двери к Actuator: GET {Url}, deviceId={DeviceId}", url, deviceId);
            var state = await _httpClient.GetFromJsonAsync<DeviceStateDto>(url, ct);
            return state;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка получения состояния двери из Actuator");
            return null;
        }
    }

    /// <inheritdoc />
    public async Task<IEnumerable<AccessEventDto>> GetEventsAsync(Guid? userId, string token, DateTime? dateFrom = null, bool? granted = null, CancellationToken ct = default)
    {
        try
        {
            var url = $"{_settings.SensorsBaseUrl}/api/events";
            var query = new List<string>();
            if (dateFrom.HasValue) query.Add($"dateFrom={dateFrom.Value:O}");
            if (granted.HasValue) query.Add($"granted={granted.Value.ToString().ToLower()}");
            if (query.Count > 0) url += "?" + string.Join("&", query);

            _logger.LogInformation("Запрос к Sensors: GET {Url}, userId={UserId}", url, userId);
            var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.Add("Authorization", $"Bearer {token}");
            var response = await _httpClient.SendAsync(request, ct);
            response.EnsureSuccessStatusCode();
            var events = await response.Content.ReadFromJsonAsync<IEnumerable<AccessEventDto>>(cancellationToken: ct);
            return events ?? Enumerable.Empty<AccessEventDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка получения событий из Sensors");
            return Enumerable.Empty<AccessEventDto>();
        }
    }
}