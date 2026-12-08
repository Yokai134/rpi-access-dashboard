namespace Dashboard.Web.DTO;

/// <summary>
/// DTO-запрос на открытие двери.
/// </summary>
public class RequestAccessDto
{
    /// <summary>ID пользователя, запрашивающего доступ.</summary>
    public Guid UserId { get; set; }
}