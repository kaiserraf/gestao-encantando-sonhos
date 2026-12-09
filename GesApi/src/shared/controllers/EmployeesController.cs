using GesApi.src.DTOs.Employee;
using GesApi.src.Services.ServicesInterface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GesApi.src.Controllers {
    [ApiController]
    [Route("[controller]")]
    public class EmployeesController : ControllerBase {
        private readonly IEmployeeService _employeeService;

        public EmployeesController(IEmployeeService employeeService) {
            _employeeService = employeeService;
        }

        [HttpGet("")]
        public async Task<IActionResult> ReadAllEmployees() {
            try {
                List<EmployeeRes> res = await _employeeService.ReadAllEmployees();
                return Ok(res);
            }
            catch (Exception e) when (e is DbUpdateException or OperationCanceledException) {
                return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
            }
        }
    }
}
