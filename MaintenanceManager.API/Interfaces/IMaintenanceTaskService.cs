using MaintenanceManager.API.Entities;

namespace MaintenanceManager.API.Interfaces
{
    public interface IMaintenanceTaskService
    {
        ICollection<MaintenanceTask> GetAllMaintenanceTasks();

        MaintenanceTask? GetMaintenanceTaskById(int id);

        MaintenanceTask CreateMaintenanceTask(MaintenanceTask task);

        bool UpdateMaintenanceTask(int id, MaintenanceTask task);

        bool DeleteMaintenanceTask(int id);
    }
}