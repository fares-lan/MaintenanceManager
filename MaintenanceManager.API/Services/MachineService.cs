using MaintenanceManager.API.Entities;
using MaintenanceManager.API.Interfaces;

namespace MaintenanceManager.API.Services
{
    public class MachineService : IMachineService
    {
        private readonly ICollection<Machine> machines
          = new List<Machine>();
        private int index = 1;

        public ICollection<Machine> GetAllMachines()
        {
            return machines.ToList();

        }
        public Machine? GetMachineById(int id)
        {
            foreach (Machine machine in machines)
            {
                if (machine.Id == id)
                {
                    return machine;
                }
            }

            return null;
        }
        public Machine CreateMachine(Machine machine)
        {
            machine.Id = index++;
            machines.Add(machine);
            return machine;

        }
        public bool UpdateMachine(int id, Machine machine)
        {
            var existingMachine = GetMachineById(id);

            if (existingMachine == null)
            {
                return false;
            }

            existingMachine.Name = machine.Name;
            existingMachine.Location = machine.Location;
            existingMachine.IsOperational = machine.IsOperational;
            existingMachine.InstallationDate = machine.InstallationDate;


            return true;
        }
        public bool DeleteMachine(int id)
        {
            var existingMachine = GetMachineById(id);

            if (existingMachine == null)
            {
                return false;
            }
            return machines.Remove(existingMachine);

        }
    }
}
