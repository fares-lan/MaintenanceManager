using MaintenanceManager.API.DTOs;
using MaintenanceManager.API.Entities;
using MaintenanceManager.API.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace MaintenanceManager.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MaintenanceTasksController : ControllerBase
    {
        private readonly IMaintenanceTaskService maintenanceTaskService;

        public MaintenanceTasksController(
            IMaintenanceTaskService maintenanceTaskService)
        {
            this.maintenanceTaskService = maintenanceTaskService;
        }

        [HttpGet]
        public IActionResult GetAllMaintenanceTasks()
        {
            var tasks = maintenanceTaskService.GetAllMaintenanceTasks();
            return Ok(tasks);
        }

        [HttpGet("{id}")]
        public IActionResult GetMaintenanceTaskById(int id)
        {
            var task = maintenanceTaskService.GetMaintenanceTaskById(id);

            if (task == null)
            {
                return NotFound();
            }

            return Ok(task);
        }

        [HttpPost]
        public IActionResult CreateMaintenanceTask(CreateMaintenanceTaskDto dto)
        {
            var task = new MaintenanceTask
            {
                MachineId = dto.MachineId,
                EmployeeId = dto.EmployeeId,
                Description = dto.Description,
                IsCompleted = dto.IsCompleted
            };

            try
            {
                var createdTask = maintenanceTaskService.CreateMaintenanceTask(task);

                return CreatedAtAction(
                    nameof(GetMaintenanceTaskById),
                    new { id = createdTask.Id },
                    createdTask
                );
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public IActionResult UpdateMaintenanceTask(
            int id, CreateMaintenanceTaskDto dto)
        {
            var existingTask = maintenanceTaskService.GetMaintenanceTaskById(id);

            if (existingTask == null)
            {
                return NotFound();
            }

            var task = new MaintenanceTask
            {
                MachineId = dto.MachineId,
                EmployeeId = dto.EmployeeId,
                Description = dto.Description,
                IsCompleted = dto.IsCompleted
            };

            bool updated = maintenanceTaskService.UpdateMaintenanceTask(id, task);

            if (updated == false)
            {
                return BadRequest("Invalid machine or employee ID.");
            }

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteMaintenanceTask(int id)
        {
            bool deleted = maintenanceTaskService.DeleteMaintenanceTask(id);

            if (deleted == false)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}