namespace Dashboard.Web.DTO; 

/// <summary>
/// Запрос на открытие двери.
/// </summary>
public class OpenDoorRequest
{
    /// <summary>ID пользователя.</summary>
    public Guid UserId { get; set; }

    /// <summary>ID двери.</summary>
    public Guid DeviceId { get; set; }
}