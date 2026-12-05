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
/// Сервис для получения списка дверей (пока заглушка, потом пойдет запрос в Actuator).
/// </summary>
public class DashboardDeviceService : IDeviceService
{
    private readonly ILogger<DashboardDeviceService> _logger;

    public DashboardDeviceService(ILogger<DashboardDeviceService> logger)
    {
        _logger = logger;
    }

    public async Task<IEnumerable<DeviceDto>> GetDevicesAsync(CancellationToken ct = default)
    {
        _logger.LogInformation("Запрос списка устройств...");

        return await Task.FromResult(new List<DeviceDto>
        {
            new DeviceDto { Id = Guid.Parse("11111111-1111-1111-1111-111111111111"), Name = "Главный вход", IsOpen = false, IsBroken = false }
        });
    }
}
