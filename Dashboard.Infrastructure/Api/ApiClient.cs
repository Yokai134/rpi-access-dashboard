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
/// HTTP-клиент для общения с Sensors и Actuator.
/// </summary>
public class ApiClient : IApiClient
{
    private readonly HttpClient _httpClient;
    private readonly IApiSettings _settings;
    private readonly ILogger<ApiClient> _logger;

    public ApiClient(HttpClient httpClient, IApiSettings settings, ILogger<ApiClient> logger)
    {
        _httpClient = httpClient;
        _settings = settings;
        _logger = logger;
    }

    /// <summary>Получить историю событий.</summary>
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
            _logger.LogError(ex, "Ошибка получения событий");
            return Enumerable.Empty<AccessEventDto>();
        }
    }

    /// <summary>Отправить команду на открытие двери.</summary>
    public async Task<bool> OpenDoorAsync(Guid userId, Guid deviceId, CancellationToken ct = default)
    {
        try
        {
            var url = $"{_settings.ActuatorBaseUrl}/api/open";
            // Передаем и userId, и deviceId
            var response = await _httpClient.PostAsJsonAsync(url, new { UserId = userId, DeviceId = deviceId }, ct);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка отправки команды в Actuator");
            return false;
        }
    }
}