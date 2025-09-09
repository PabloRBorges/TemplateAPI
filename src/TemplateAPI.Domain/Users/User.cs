using Microsoft.AspNetCore.Identity;
using TemplateAPI.Domain.Common;

namespace TemplateAPI.Domain.Users;

public class User : IdentityUser<Guid>, IAggregateRoot
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public bool IsActive { get; set; } = true;

    public User()
    {
        CreatedAt = DateTime.UtcNow;
    }

    public string GetFullName() => $"{FirstName} {LastName}";
}
