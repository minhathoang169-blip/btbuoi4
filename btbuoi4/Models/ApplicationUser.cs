using Microsoft.AspNetCore.Identity;

namespace btbuoi4.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; }
        public string Address { get; set; }
    }
}