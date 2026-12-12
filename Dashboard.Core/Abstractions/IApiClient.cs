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
    /// Получить историю событий (с фильтром по пользователю).
    /// </summary>
    /// <param name="userId">ID пользователя (если передан, возвращаются только его события).</param>
    /// <param name="ct">Токен отмены операции.</param>
    /// <returns>Коллекция DTO событий.</returns>
    Task<IEnumerable<AccessEventDto>> GetEventsAsync(Guid? userId, CancellationToken ct = default);

    /// <summary>
    /// Отправить команду на открытие двери.
    /// </summary>
    /// <param name="userId">Идентификатор пользователя, инициирующего открытие.</param>
    /// <param name="deviceId">Идентификатор двери.</param>
    /// <param name="ct">Токен отмены операции.</param>
    /// <returns>True, если дверь успешно открыта.</returns>
    Task<bool> OpenDoorAsync(Guid userId, Guid deviceId, string token, CancellationToken ct = default);

    /// <summary>
    /// Отправить логин и пароль в сервис Sensors для авторизации.
    /// </summary>
    /// <param name="login">Логин пользователя (номер карты).</param>
    /// <param name="password">Пароль.</param>
    /// <param name="ct">Токен отмены операции.</param>
    /// <returns>Данные сессии или null, если доступ запрещен.</returns>
    Task<UserSession?> LoginAsync(string login, string password, CancellationToken ct = default);

    /// <summary>
    /// Получить список всех дверей из сервиса Actuator.
    /// </summary>
    /// <param name="ct">Токен отмены операции.</param>
    /// <returns>Коллекция DTO дверей.</returns>
    Task<IEnumerable<DeviceDto>> GetDevicesAsync(CancellationToken ct = default);


    /// <summary>
    /// Запросить доступ (отправить ID в Сенсор).
    /// </summary>
    /// <param name="userId">ID пользователя.</param>
    /// <param name="token">Токен авторизации.</param>
    /// <param name="ct">Токен отмены.</param>
    /// <returns>True, если доступ разрешен.</returns>
    Task<bool> RequestAccessAsync(Guid userId, string token, CancellationToken ct = default);

    /// <summary>
    /// Получить список всех пользователей.
    /// </summary>
    /// <param name="token">Токен авторизации.</param>
    /// <param name="ct">Токен отмены.</param>
    /// <returns>Коллекция DTO пользователей.</returns>
    Task<IEnumerable<UserDto>> GetUsersAsync(string token, CancellationToken ct = default);

    /// <summary>
    /// Создать новую дверь.
    /// </summary>
    /// <param name="device">DTO с названием и типом двери.</param>
    /// <param name="ct">Токен отмены.</param>
    /// <returns>True, если дверь создана.</returns>
    Task<bool> CreateDeviceAsync(DeviceDto device, CancellationToken ct = default);

    /// <summary>
    /// Получить текущее состояние двери.
    /// </summary>
    /// <param name="deviceId">ID двери.</param>
    /// <param name="ct">Токен отмены.</param>
    /// <returns>DTO состояния двери или null.</returns>
    Task<DeviceStateDto?> GetDeviceStateAsync(Guid deviceId, CancellationToken ct = default);

    /// <summary>
    /// Создать нового пользователя.
    /// </summary>
    Task<bool> CreateUserAsync(UserDto user, string token, CancellationToken ct = default);
}
