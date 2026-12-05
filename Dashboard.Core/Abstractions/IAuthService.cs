using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dashboard.Core.Models;

namespace Dashboard.Core.Abstractions;

/// <summary>
/// Интерфейс для аутентификации пользователей на веб-дашборде.
/// </summary>
public interface IAuthService
{
    /// <summary>Проверяет логин и пароль, возвращает данные пользователя.</summary>
    Task<UserSession?> LoginAsync(string login, string password, CancellationToken ct = default);
}