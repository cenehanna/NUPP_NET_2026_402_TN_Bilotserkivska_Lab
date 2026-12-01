using Microsoft.AspNetCore.Identity;

namespace Zoo.Infrastructure.Models;

/// <summary>
/// Модель користувача для системи аутентифікації Identity.
/// Розширює IdentityUser з додатковими полями для зберігання метаданих.
/// </summary>
public class ApplicationUser : IdentityUser
{
    /// <summary>
    /// Дружнє ім'я користувача (опціонально).
    /// </summary>
    public string? DisplayName { get; set; }

    /// <summary>
    /// Дата створення облікового запису.
    /// За замовчуванням встановлюється на поточну дату/час в UTC.
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
