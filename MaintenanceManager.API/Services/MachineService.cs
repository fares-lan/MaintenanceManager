using MaintenanceManager.API.Data;
using MaintenanceManager.API.Entities;
using MaintenanceManager.API.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MaintenanceManager.API.Services
{
    public class MachineService : IMachineService
    {
        private readonly MaintenanceDbContext context;

        public MachineService(MaintenanceDbContext context)
        {
            this.context = context;
        }

        public async Task<ICollection<Machine>> GetAllMachinesAsync()
        {
            return await context.Set<Machine>().ToListAsync();
        }

        public async Task<Machine?> GetMachineByIdAsync(int id)
        {
            return await context.Set<Machine>().FindAsync(id);
        }

        public async Task<Machine> CreateMachineAsync(Machine machine)
        {
            context.Set<Machine>().Add(machine);
            await context.SaveChangesAsync();

            return machine;
        }

        public async Task<bool> UpdateMachineAsync(int id, Machine machine)
        {
            var existingMachine = await GetMachineByIdAsync(id);

            if (existingMachine == null)
            {
                return false;
            }

            existingMachine.Name = machine.Name;
            existingMachine.Location = machine.Location;
            existingMachine.IsOperational = machine.IsOperational;
            existingMachine.InstallationDate = machine.InstallationDate;

            await context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteMachineAsync(int id)
        {
            var machine = await GetMachineByIdAsync(id);

            if (machine == null)
            {
                return false;
            }

            context.Set<Machine>().Remove(machine);
            await context.SaveChangesAsync();

            return true;
        }
    }
}