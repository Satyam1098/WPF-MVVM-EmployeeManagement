using Microsoft.AspNetCore.Mvc;
using MVVMApi.Data;
using MVVMApi.Models;
using System.Linq;

namespace MVVMApi.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UsersController : ControllerBase
    {
        private readonly AppDbContext _context;
        public UsersController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetUsers()
        {
            var users = _context.Users.ToList();
            return Ok(users);
        }

        
    }
}