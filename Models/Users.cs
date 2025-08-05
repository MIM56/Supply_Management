using Microsoft.AspNetCore.Identity;

namespace App_Supply_Management.Models
{
    public class Users : IdentityUser
    {
        public string FullName { get; set; }
    }
}
