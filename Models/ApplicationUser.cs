using Microsoft.AspNetCore.Identity;

namespace The_End.Models
{
    public class ApplicationUser :IdentityUser
    {
        public string Address { get; set; }
    }
}
