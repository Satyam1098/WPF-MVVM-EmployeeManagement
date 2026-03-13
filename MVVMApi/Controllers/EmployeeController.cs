using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVVMApi.Data;
using MVVMApi.Models;

namespace MVVMApi.Controllers
{
    [ApiController]
    [Route("api/Employee")]
    public class EmployeeController(AppDbContext _context) : Controller
    {
        //private readonly AppDbContext _context;

        [HttpGet("GetEmployee")]
        public IActionResult GetUsers()
        {
            var employees = _context.Employees.ToList();
            return Ok(employees);
        }

        [HttpPost("AddEmployee")]
        public IActionResult AddEmployee(Employee employee)
        {
            _context.Employees.Add(employee);
            _context.SaveChanges();
            return Ok("Employee Register");
        }

        [HttpPut("UpdateEmployee")]
        public IActionResult UpdateUser([FromBody] Employee employee)
        {
            _context.Employees.Update(employee);
            _context.SaveChanges();
            return Ok("User Updated");
        }
    }
}
