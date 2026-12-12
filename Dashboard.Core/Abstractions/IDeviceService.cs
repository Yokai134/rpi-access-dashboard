using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Dashboard.Core.Models;

namespace Dashboard.Core.Abstractions;

/// <summary>
/// Интерфейс для получения информации об устройствах.
/// </summary>
public interface IDeviceService
{
    /// <summary>
    /// Получает список всех дверей и их текущее состояние.
    /// </summary>
    /// <param name="ct">Токен отмены операции.</param>
    /// <returns>Коллекция DTO дверей.</returns>
    Task<IEnumerable<DeviceDto>> GetDevicesAsync(CancellationToken ct = default);

    /// <summary>
    /// Получает текущее состояние конкретной двери.
    /// </summary>
    /// <param name="deviceId">ID двери.</param>
    /// <param name="ct">Токен отмены операции.</param>
    /// <returns>DTO состояния двери или null.</returns>
    Task<DeviceStateDto?> GetDeviceStateAsync(Guid deviceId, CancellationToken ct = default);

    /// <summary>
    /// Создать новую дверь.
    /// </summary>
    /// <param name="device">DTO с названием и типом двери.</param>
    /// <param name="ct">Токен отмены операции.</param>
    /// <returns>True, если дверь создана.</returns>
    Task<bool> CreateDeviceAsync(DeviceDto device, CancellationToken ct = default);
}
