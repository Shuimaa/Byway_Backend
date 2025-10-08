using Microsoft.AspNetCore.Identity;

namespace Byway.Core.Models;

public class ApplicationUser : IdentityUser
{
    public string? FullName { get; set; }
}
