using Microsoft.AspNetCore.Identity;

namespace Hospital.Infrastructure.Identity;

public class ApplicationUser : IdentityUser
{
    public string? FullName { get; set; }
    public string? Department { get; set; } // useful for Doctor
}
