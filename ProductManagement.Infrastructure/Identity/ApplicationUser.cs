using Microsoft.AspNetCore.Identity;

namespace ProductManagement.Infrastructure.Identity;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
}
