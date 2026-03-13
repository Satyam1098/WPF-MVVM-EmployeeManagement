using Microsoft.AspNetCore.Mvc;
using MVVMApi.Data;
using MVVMApi.Helpers;
using MVVMApi.Models;
using System.Linq;

namespace MVVMApi.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(User user)
        {
            if (user == null)
                return BadRequest();

            
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            LoginUser login = new LoginUser
            {
                Username = user.Email,
                PasswordHash = user.PasswordHash
            };

            _context.LoginUsers.Add(login);
            await _context.SaveChangesAsync();

            return Ok(user);
        }

            [HttpPost("login")]
        public IActionResult Login([FromBody] LoginUser model)
        {

            var user = _context.LoginUsers.FirstOrDefault(x =>
                x.Username == model.Username && x.PasswordHash == model.PasswordHash);

            if (user == null)
                return Unauthorized("Invalid credentials");

            return Ok("Login Successful");
        }
    }
}