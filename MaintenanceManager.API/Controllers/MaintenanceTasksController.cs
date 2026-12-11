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
        public async Task<IActionResult> GetAllMaintenanceTasks()
        {
            var tasks = await maintenanceTaskService.GetAllMaintenanceTasksAsync();

            return Ok(tasks);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetMaintenanceTaskById(int id)
        {
            var task = await maintenanceTaskService.GetMaintenanceTaskByIdAsync(id);

            if (task == null)
            {
                return NotFound();
            }

            return Ok(task);
        }

        [HttpPost]
        public async Task<IActionResult> CreateMaintenanceTask(
            CreateMaintenanceTaskDto dto)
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
                var createdTask =
                    await maintenanceTaskService.CreateMaintenanceTaskAsync(task);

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
        public async Task<IActionResult> UpdateMaintenanceTask(
            int id, CreateMaintenanceTaskDto dto)
        {
            var existingTask =
                await maintenanceTaskService.GetMaintenanceTaskByIdAsync(id);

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

            bool updated =
                await maintenanceTaskService.UpdateMaintenanceTaskAsync(id, task);

            if (!updated)
            {
                return BadRequest("Invalid machine or employee ID.");
            }

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMaintenanceTask(int id)
        {
            bool deleted =
                await maintenanceTaskService.DeleteMaintenanceTaskAsync(id);

            if (!deleted)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}