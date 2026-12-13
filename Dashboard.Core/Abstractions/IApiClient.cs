using Dashboard.Core.Models;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Dashboard.Core.Abstractions;

/// <summary>
/// Интерфейс для взаимодействия с микросервисами Sensors и Actuator.
/// </summary>
public interface IApiClient
{
    /// <summary>
    /// Получить историю событий доступа.
    /// </summary>
    Task<IEnumerable<AccessEventDto>> GetEventsAsync(Guid? userId, string token, CancellationToken ct = default);

    /// <summary>
    /// Авторизация пользователя.
    /// </summary>
    Task<UserSession?> LoginAsync(string login, string password, CancellationToken ct = default);

    /// <summary>
    /// Получить список дверей (с токеном для фильтрации на стороне Sensors).
    /// </summary>
    Task<IEnumerable<DeviceDto>> GetDevicesAsync(string token, CancellationToken ct = default);

    /// <summary>
    /// Запросить открытие двери через Sensors.
    /// </summary>
    Task<bool> RequestAccessAsync(Guid userId, Guid deviceId, string token, CancellationToken ct = default);

    /// <summary>
    /// Получить список всех пользователей.
    /// </summary>
    Task<IEnumerable<UserDto>> GetUsersAsync(string token, CancellationToken ct = default);

    /// <summary>
    /// Создать новую дверь в Sensors.
    /// </summary>
    Task<bool> CreateDeviceAsync(DeviceDto device, string token, CancellationToken ct = default);

    /// <summary>
    /// Создать нового пользователя в Sensors.
    /// </summary>
    Task<bool> CreateUserAsync(UserDto user, string token, CancellationToken ct = default);

    /// <summary>
    /// Получить текущее состояние двери из Actuator.
    /// </summary>
    /// <param name="deviceId">ID двери.</param>
    /// <param name="ct">Токен отмены.</param>
    /// <returns>DTO состояния двери или <c>null</c>.</returns>
    Task<DeviceStateDto?> GetDeviceStateAsync(Guid deviceId, CancellationToken ct = default);

    /// <summary>
    /// Получить историю событий доступа с фильтрами.
    /// </summary>
    /// <param name="userId">ID пользователя для фильтрации (null — все).</param>
    /// <param name="token">Токен авторизации (Bearer).</param>
    /// <param name="dateFrom">Фильтр по начальной дате.</param>
    /// <param name="granted">Фильтр по статусу прохода.</param>
    /// <param name="ct">Токен отмены операции.</param>
    /// <returns>Коллекция DTO событий.</returns>
    Task<IEnumerable<AccessEventDto>> GetEventsAsync(Guid? userId, string token, DateTime? dateFrom = null, bool? granted = null, CancellationToken ct = default);
}