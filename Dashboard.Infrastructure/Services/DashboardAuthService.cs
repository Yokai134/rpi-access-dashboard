using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Dashboard.Core.Abstractions;
using Dashboard.Core.Models;

namespace Dashboard.Infrastructure.Services;

/// <summary>
/// Простая реализация сервиса авторизации (для MVP).
/// </summary>
public class DashboardAuthService : IAuthService
{
    /// <summary>
    /// Проверяет логин и пароль.
    /// В реальной системе здесь был бы запрос к Sensors (или к базе).
    /// </summary>
    public async Task<UserSession?> LoginAsync(string login, string password, CancellationToken ct = default)
    {
        await Task.Delay(100, ct); // Имитация запроса

        if (login == "admin" && password == "123")
        {
            return new UserSession
            {
                UserId = Guid.NewGuid(),
                FullName = "Администратор",
                Role = "Admin",
                Token = Guid.NewGuid().ToString()
            };
        }

        return null; // Неверный логин или пароль
    }
}