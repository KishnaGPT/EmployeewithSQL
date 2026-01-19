using EmployeewithSQL.Data;
using Microsoft.AspNetCore.Mvc;
namespace EmployeewithSQL.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class EmployeesController: ControllerBase
    {
    
            private readonly ApplicationDbContext _context;

            public EmployeesController(ApplicationDbContext context)
            {
                _context = context;
            }

            [HttpGet]
            public IActionResult GetEmployees()
            {
                var employees = _context.Employees.ToList();
                return Ok(employees);
            }
        }
    }

