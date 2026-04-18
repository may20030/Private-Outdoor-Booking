using Microsoft.AspNetCore.Identity;

namespace QuickBookApp.Models
{
    public class AppUser : IdentityUser
    {
        public string FullName { get; set; }
    }
}
