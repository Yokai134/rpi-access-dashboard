using Dashboard.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dashboard.Core.Abstractions;

/// <summary>
/// Интерфейс для взаимодействия с микросервисами Sensors и Actuator.
/// </summary>
public interface IApiClient
{
    /// <summary>
    /// Получить список всех событий проходов.
    /// </summary>
    /// <param name="ct">Токен отмены операции.</param>
    /// <returns>Коллекция DTO событий.</returns>
    Task<IEnumerable<AccessEventDto>> GetEventsAsync(CancellationToken ct = default);

    /// <summary>
    /// Отправить команду на открытие двери.
    /// </summary>
    /// <param name="userId">Идентификатор пользователя, инициирующего открытие.</param>
    /// <param name="deviceId">Идентификатор двери.</param>
    /// <param name="ct">Токен отмены операции.</param>
    /// <returns>True, если дверь успешно открыта.</returns>
    Task<bool> OpenDoorAsync(Guid userId, Guid deviceId, CancellationToken ct = default);
}
