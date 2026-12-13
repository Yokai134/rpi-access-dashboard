using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Dashboard.Core.Abstractions;
using Dashboard.Core.Models;

namespace Dashboard.Infrastructure.Services;

/// <summary>
/// Реализация сервиса для работы с устройствами.
/// </summary>
public class DashboardDeviceService : IDeviceService
{
    private readonly IApiClient _apiClient;

    /// <summary>
    /// Инициализирует сервис устройств.
    /// </summary>
    public DashboardDeviceService(IApiClient apiClient)
    {
        _apiClient = apiClient ?? throw new ArgumentNullException(nameof(apiClient));
    }

    /// <inheritdoc />
    public async Task<IEnumerable<DeviceDto>> GetDevicesAsync(string token, CancellationToken ct = default)
    {
        return await _apiClient.GetDevicesAsync(token, ct);
    }

    /// <inheritdoc />
    public async Task<DeviceStateDto?> GetDeviceStateAsync(Guid deviceId, CancellationToken ct = default)
    {
        return await _apiClient.GetDeviceStateAsync(deviceId, ct);
    }

    /// <inheritdoc />
    public async Task<bool> CreateDeviceAsync(DeviceDto device, string token, CancellationToken ct = default)
    {
        return await _apiClient.CreateDeviceAsync(device, token, ct);
    }
}