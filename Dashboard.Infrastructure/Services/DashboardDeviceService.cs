using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Dashboard.Core.Abstractions;
using Dashboard.Core.Models;

namespace Dashboard.Infrastructure.Services;

/// <summary>
/// Реализация сервиса для работы с устройствами.
/// Делегирует запросы в HTTP-клиент (ApiClient).
/// </summary>
public class DashboardDeviceService : IDeviceService
{
    private readonly IApiClient _apiClient;

    /// <summary>
    /// Инициализирует новый экземпляр сервиса устройств.
    /// </summary>
    /// <param name="apiClient">Клиент для связи с микросервисами.</param>
    public DashboardDeviceService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    /// <summary>
    /// Получить список всех дверей.
    /// </summary>
    /// <param name="ct">Токен отмены операции.</param>
    /// <returns>Коллекция DTO дверей.</returns>
    public async Task<IEnumerable<DeviceDto>> GetDevicesAsync(CancellationToken ct = default)
    {
        return await _apiClient.GetDevicesAsync(ct);
    }

    /// <summary>
    /// Создать новую дверь.
    /// </summary>
    /// <param name="device">DTO с названием и типом двери.</param>
    /// <param name="ct">Токен отмены операции.</param>
    /// <returns>True, если дверь создана.</returns>
    public async Task<bool> CreateDeviceAsync(DeviceDto device, CancellationToken ct = default)
    {
        return await _apiClient.CreateDeviceAsync(device, ct);
    }

    /// <summary>
    /// Получить состояние конкретной двери.
    /// </summary>
    /// <param name="deviceId">ID двери.</param>
    /// <param name="ct">Токен отмены операции.</param>
    /// <returns>DTO состояния двери или null.</returns>
    public async Task<DeviceStateDto?> GetDeviceStateAsync(Guid deviceId, CancellationToken ct = default)
    {
        // Вызываем ApiClient, который умеет получать состояние двери
        return await _apiClient.GetDeviceStateAsync(deviceId, ct);
    }
}