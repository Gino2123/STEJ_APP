using Microsoft.AspNetCore.Identity;

namespace Chorale.Core.Identity;

public class ApplicationUser : IdentityUser
{
    public string DisplayName { get; set; } = string.Empty;
}