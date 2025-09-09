using Microsoft.AspNetCore.Identity;

namespace TemplateAPI.Domain.Users;

public class Role : IdentityRole<Guid>
{
    public string Description { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    public Role()
    {
        CreatedAt = DateTime.UtcNow;
    }
}
