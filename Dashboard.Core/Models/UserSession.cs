using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dashboard.Core.Models;

/// <summary>
/// Данные сессии пользователя на сайте.
/// </summary>
public class UserSession
{
    /// <summary>ID пользователя.</summary>
    public Guid UserId { get; set; }

    /// <summary>ФИО пользователя.</summary>
    public string FullName { get; set; } = string.Empty;

    /// <summary>Роль (0 - Student, 1 - Teacher, 2 - Admin, 3 - Blocked).</summary>
    public int Role { get; set; }

    /// <summary>Токен доступа.</summary>
    public string Token { get; set; } = string.Empty;
}