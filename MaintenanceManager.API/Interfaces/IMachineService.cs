using MaintenanceManager.API.Entities;

namespace MaintenanceManager.API.Interfaces
{
    public interface IMachineService
    {
        ICollection<Machine> GetAllMachines();

        Machine? GetMachineById(int id);

        Machine CreateMachine(Machine machine);

        bool UpdateMachine(int id, Machine machine);

        bool DeleteMachine(int id);
    }
}