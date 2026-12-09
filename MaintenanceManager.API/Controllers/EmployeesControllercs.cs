using MaintenanceManager.API.Entities;
using MaintenanceManager.API.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace MaintenanceManager.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeService employeeService;
        public EmployeesController(IEmployeeService employeeService)
        {
            this.employeeService = employeeService;
        }
        [HttpGet]
        public IActionResult GetAllEmployees()
        {
            var employees = employeeService.GetAllEmployees();

            return Ok(employees);
        }
        [HttpGet("{id}")]
        public IActionResult GetEmployeeById(int id)
        {
            var employee = employeeService.GetEmployeeById(id);

            if (employee == null)
            {
                return NotFound();
            }

            return Ok(employee);
        }
        [HttpPost]
        public IActionResult CreateEmployee(Employee employee)
        {
            var createdEmployee = employeeService.CreateEmployee(employee);

            return CreatedAtAction(
                nameof(GetEmployeeById),
                new { id = createdEmployee.Id },
                createdEmployee
            );
        }
        [HttpPut("{id}")]
        public IActionResult UpdateEmployee(int id, Employee employee)
        {
            bool updated = employeeService.UpdateEmployee(id, employee);

            if (updated == false)
            {
                return NotFound();
            }

            return NoContent();
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteEmployee(int id)
        {
            bool deleted = employeeService.DeleteEmployee(id);

            if (deleted == false)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}