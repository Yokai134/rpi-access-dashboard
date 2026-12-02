using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dashboard.Core.Models;

/// <summary>
/// Объект передачи данных (DTO) для отображения события доступа в веб-интерфейсе.
/// </summary>
public class AccessEventDto
{
    /// <summary>Уникальный идентификатор события.</summary>
    public Guid Id { get; set; }

    /// <summary>Дата и время события.</summary>
    public DateTime Timestamp { get; set; }

    /// <summary>Полное имя пользователя (ФИО) для отображения.</summary>
    public string UserFullName { get; set; } = string.Empty;

    /// <summary>Идентификатор устройства (двери).</summary>
    public string DeviceId { get; set; } = string.Empty;

    /// <summary>Флаг успешности прохода.</summary>
    public bool IsGranted { get; set; }

    /// <summary>Причина отказа в виде строки (для отображения).</summary>
    public string Reason { get; set; } = string.Empty;
}}
}
