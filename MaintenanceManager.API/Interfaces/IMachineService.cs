using MaintenanceManager.API.Entities;

namespace MaintenanceManager.API.Interfaces
{
    public interface IMachineService
    {
        Task<ICollection<Machine>> GetAllMachinesAsync();
        Task<Machine?> GetMachineByIdAsync(int id);
        Task<Machine> CreateMachineAsync(Machine machine);
        Task<bool> UpdateMachineAsync(int id, Machine machine);
        Task<bool> DeleteMachineAsync(int id);
    }
}