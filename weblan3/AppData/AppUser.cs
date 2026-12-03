using Microsoft.AspNetCore.Identity;

namespace weblan3.AppData
{
    public class AppUser: IdentityUser
    {
        public string? FirstName { get; set; }

        public string? LastName { get; set; } = string.Empty;

        public string? Address { get; set; } 


    }
}
