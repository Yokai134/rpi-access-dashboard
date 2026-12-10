using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Dashboard.Core.Abstractions;
using Dashboard.Core.Models;
using Microsoft.Extensions.Logging;

namespace Dashboard.Infrastructure.Services;

/// <summary>
/// Сервис для получения списка дверей и их состояния.
/// Реализует взаимодействие с микросервисом Actuator через ApiClient.
/// </summary>
public class DashboardDeviceService : IDeviceService
{
    private readonly IApiClient _apiClient;
    private readonly ILogger<DashboardDeviceService> _logger;

    /// <summary>
    /// Инициализирует новый экземпляр сервиса устройств.
    /// </summary>
    /// <param name="apiClient">HTTP-клиент для связи с микросервисами.</param>
    /// <param name="logger">Логгер для записи событий.</param>
    public DashboardDeviceService(IApiClient apiClient, ILogger<DashboardDeviceService> logger)
    {
        _apiClient = apiClient;
        _logger = logger;
    }

    /// <summary>
    /// Получает список всех дверей и их текущее состояние.
    /// </summary>
    /// <param name="ct">Токен отмены операции.</param>
    /// <returns>Коллекция DTO дверей.</returns>
    public async Task<IEnumerable<DeviceDto>> GetDevicesAsync(CancellationToken ct = default)
    {
        _logger.LogInformation("Запрос списка устройств...");

        // Идем в ApiClient, который стучится в Actuator
        return await _apiClient.GetDevicesAsync(ct);
    }

    /// <summary>
    /// Получает текущее состояние конкретной двери по её ID.
    /// </summary>
    /// <param name="deviceId">Уникальный идентификатор двери.</param>
    /// <param name="ct">Токен отмены операции.</param>
    /// <returns>DTO состояния двери или null, если дверь не найдена.</returns>
    public async Task<DeviceStateDto?> GetDeviceStateAsync(Guid deviceId, CancellationToken ct = default)
    {
        _logger.LogInformation("Запрос состояния двери {DeviceId}...", deviceId);

        // Получаем список всех дверей
        var devices = await _apiClient.GetDevicesAsync(ct);

        // Ищем нужную
        var device = devices.FirstOrDefault(d => d.Id == deviceId);

        if (device == null) return null;

        // Возвращаем состояние
        return new DeviceStateDto
        {
            IsOpen = device.IsOpen,
            IsBroken = device.IsBroken
        };
    }
}
