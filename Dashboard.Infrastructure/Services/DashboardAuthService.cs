using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Dashboard.Core.Abstractions;
using Dashboard.Core.Models;

namespace Dashboard.Infrastructure.Services;

/// <summary>
/// Сервис авторизации, который делегирует проверку микросервису Sensors.
/// </summary>
public class DashboardAuthService : IAuthService
{
    private readonly IApiClient _apiClient;

    public DashboardAuthService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    /// <summary>
    /// Проверяет логин и пароль через Sensors.
    /// </summary>
    public async Task<UserSession?> LoginAsync(string login, string password, CancellationToken ct = default)
    {
        return await _apiClient.LoginAsync(login, password, ct);
    }
}