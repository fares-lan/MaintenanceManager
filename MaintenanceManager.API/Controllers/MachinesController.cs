using MaintenanceManager.API.DTOs;
using MaintenanceManager.API.Entities;
using MaintenanceManager.API.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace MaintenanceManager.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MachinesController : ControllerBase
    {
        private readonly IMachineService machineService;

        public MachinesController(IMachineService machineService)
        {
            this.machineService = machineService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllMachines()
        {
            var machines = await machineService.GetAllMachinesAsync();

            return Ok(machines);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetMachineById(int id)
        {
            var machine = await machineService.GetMachineByIdAsync(id);

            if (machine == null)
            {
                return NotFound();
            }

            return Ok(machine);
        }

        [HttpPost]
        public async Task<IActionResult> CreateMachine(SaveMachineDto dto)
        {
            var machine = new Machine
            {
                Name = dto.Name,
                Location = dto.Location,
                IsOperational = dto.IsOperational,
                InstallationDate = dto.InstallationDate
            };

            var createdMachine = await machineService.CreateMachineAsync(machine);

            return CreatedAtAction(
                nameof(GetMachineById),
                new { id = createdMachine.Id },
                createdMachine
            );
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateMachine(int id, SaveMachineDto dto)
        {
            var machine = new Machine
            {
                Name = dto.Name,
                Location = dto.Location,
                IsOperational = dto.IsOperational,
                InstallationDate = dto.InstallationDate
            };

            bool updated = await machineService.UpdateMachineAsync(id, machine);

            if (!updated)
            {
                return NotFound();
            }

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMachine(int id)
        {
            bool deleted = await machineService.DeleteMachineAsync(id);

            if (!deleted)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}
