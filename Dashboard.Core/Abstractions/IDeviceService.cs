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
    /// <summary>Получает список всех дверей и их текущее состояние.</summary>
    Task<IEnumerable<DeviceDto>> GetDevicesAsync(CancellationToken ct = default);
}
