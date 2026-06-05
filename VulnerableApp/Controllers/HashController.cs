using Microsoft.AspNetCore.Mvc;

namespace VulnerableApp.Controllers
{
    public class HashController : Controller
    {
        public IActionResult Index()
        {
            var admin = BCrypt.Net.BCrypt.HashPassword("admin");
            var user1 = BCrypt.Net.BCrypt.HashPassword("123456");
            var user2 = BCrypt.Net.BCrypt.HashPassword("password");

            return Content(
                $"admin: {admin}\n\n" +
                $"user1: {user1}\n\n" +
                $"user2: {user2}");
        }
    }
}