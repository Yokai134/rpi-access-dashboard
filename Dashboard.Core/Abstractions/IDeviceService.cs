using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Dashboard.Core.Models;

namespace Dashboard.Core.Abstractions;

/// <summary>
/// Интерфейс для получения информации об устройствах (дверях).
/// </summary>
public interface IDeviceService
{
    /// <summary>
    /// Получает список всех дверей с передачей токена для авторизации на бэкенде.
    /// </summary>
    /// <param name="token">Токен авторизации.</param>
    /// <param name="ct">Токен отмены операции.</param>
    /// <returns>Коллекция DTO дверей.</returns>
    Task<IEnumerable<DeviceDto>> GetDevicesAsync(string token, CancellationToken ct = default);

    /// <summary>
    /// Получает текущее состояние конкретной двери (открыта/сломана).
    /// </summary>
    /// <param name="deviceId">ID двери.</param>
    /// <param name="ct">Токен отмены операции.</param>
    /// <returns>DTO состояния двери или <c>null</c>.</returns>
    Task<DeviceStateDto?> GetDeviceStateAsync(Guid deviceId, CancellationToken ct = default);

    /// <summary>
    /// Создать новую дверь.
    /// </summary>
    /// <param name="device">DTO с названием и типом двери.</param>
    /// <param name="token">Токен авторизации.</param>
    /// <param name="ct">Токен отмены операции.</param>
    /// <returns><c>true</c>, если дверь создана.</returns>
    Task<bool> CreateDeviceAsync(DeviceDto device, string token, CancellationToken ct = default);
}