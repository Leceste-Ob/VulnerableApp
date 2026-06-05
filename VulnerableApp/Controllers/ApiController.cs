using Microsoft.AspNetCore.Mvc;
using VulnerableApp.Data;

namespace VulnerableApp.Controllers
{
    [ApiController]
    [Route("api")]
    public class ApiController : ControllerBase
    {
        private readonly AppDbContext _db;

        public ApiController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet("user/{id}")]
        public IActionResult GetUser(int id)
        {
            if (id != 1)
                return StatusCode(403, "Acceso denegado");

            var user = _db.Users.Find(id);

            return Ok(new
            {
                user.Id,
                user.Username,
                user.Email,
                user.Balance
            });
        }

        [HttpGet("users")]
        public IActionResult GetAllUsers()
        {
            var users = _db.Users.ToList();

            return Ok(users);
        }
    }
}