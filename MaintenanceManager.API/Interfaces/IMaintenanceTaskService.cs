using MaintenanceManager.API.Entities;

namespace MaintenanceManager.API.Interfaces
{
    public interface IMaintenanceTaskService
    {
        Task<ICollection<MaintenanceTask>> GetAllMaintenanceTasksAsync();
        Task<MaintenanceTask?> GetMaintenanceTaskByIdAsync(int id);
        Task<MaintenanceTask> CreateMaintenanceTaskAsync(MaintenanceTask task);
        Task<bool> UpdateMaintenanceTaskAsync(int id, MaintenanceTask task);
        Task<bool> DeleteMaintenanceTaskAsync(int id);
    }
}