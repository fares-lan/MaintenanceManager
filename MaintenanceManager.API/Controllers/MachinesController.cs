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
        public IActionResult GetAllMachines()
        {
            var machines = machineService.GetAllMachines();
            return Ok(machines);
        }

        [HttpGet("{id}")]
        public IActionResult GetMachineById(int id)
        {
            var machine = machineService.GetMachineById(id);

            if (machine == null)
            {
                return NotFound();
            }

            return Ok(machine);
        }

        [HttpPost]
        public IActionResult CreateMachine(Machine machine)
        {
            var createdMachine = machineService.CreateMachine(machine);

            return CreatedAtAction(
                nameof(GetMachineById),
                new { id = createdMachine.Id },
                createdMachine
            );
        }

        [HttpPut("{id}")]
        public IActionResult UpdateMachine(int id, Machine machine)
        {
            bool updated = machineService.UpdateMachine(id, machine);

            if (updated == false)
            {
                return NotFound();
            }

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteMachine(int id)
        {
            bool deleted = machineService.DeleteMachine(id);

            if (deleted == false)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}