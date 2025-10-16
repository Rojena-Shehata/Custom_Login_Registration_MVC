using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
namespace UsersApp.Models
{
    public class User:IdentityUser
    {
        public string FullName { get; set; }
    }
}
