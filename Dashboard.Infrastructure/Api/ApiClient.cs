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
/// HTTP-клиент для взаимодействия с микросервисами.
/// </summary>
public class ApiClient : IApiClient
{
    private readonly HttpClient _httpClient;
    private readonly IApiSettings _settings;
    private readonly ILogger<ApiClient> _logger;

    /// <summary>
    /// Инициализирует клиент API.
    /// </summary>
    public ApiClient(HttpClient httpClient, IApiSettings settings, ILogger<ApiClient> logger)
    {
        _httpClient = httpClient;
        _settings = settings;
        _logger = logger;
    }

    /// <summary>
    /// Получить историю событий из сервиса Sensors.
    /// </summary>
    public async Task<IEnumerable<AccessEventDto>> GetEventsAsync(CancellationToken ct = default)
    {
        try
        {
            var url = $"{_settings.SensorsBaseUrl}/api/events";
            return await _httpClient.GetFromJsonAsync<IEnumerable<AccessEventDto>>(url, ct)
                   ?? Enumerable.Empty<AccessEventDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка получения событий из Sensors");
            return Enumerable.Empty<AccessEventDto>();
        }
    }

    /// <summary>
    /// Отправить команду на открытие двери в Actuator.
    /// </summary>
    public async Task<bool> OpenDoorAsync(Guid userId, CancellationToken ct = default)
    {
        try
        {
            var url = $"{_settings.ActuatorBaseUrl}/api/open";
            var response = await _httpClient.PostAsJsonAsync(url, new { UserId = userId }, ct);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка отправки команды в Actuator");
            return false;
        }
    }
}