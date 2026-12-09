using MaintenanceManager.API.Entities;
using MaintenanceManager.API.Interfaces;

namespace MaintenanceManager.API.Services
{
    public class MaintenanceTaskService : IMaintenanceTaskService
    {
        private readonly ICollection<MaintenanceTask> maintenanceTasks
            = new List<MaintenanceTask>();

        private int index = 1;

        private readonly IMachineService machineService;
        private readonly IEmployeeService employeeService;

        // Constructor
        public MaintenanceTaskService(
            IMachineService machineService,
            IEmployeeService employeeService)
        {
            this.machineService = machineService;
            this.employeeService = employeeService;
        }

        public ICollection<MaintenanceTask> GetAllMaintenanceTasks()
        {
            return maintenanceTasks.ToList();
        }

        public MaintenanceTask? GetMaintenanceTaskById(int id)
        {
            foreach (MaintenanceTask task in maintenanceTasks)
            {
                if (task.Id == id)
                {
                    return task;
                }
            }

            return null;
        }

        public MaintenanceTask CreateMaintenanceTask(MaintenanceTask task)
        {
            var machine = machineService.GetMachineById(task.MachineId);
            var employee = employeeService.GetEmployeeById(task.EmployeeId);

            if (machine == null)
            {
                throw new ArgumentException("Machine not found");
            }

            if (employee == null)
            {
                throw new ArgumentException("Employee not found");
            }

            task.Id = index++;
            task.CreatedAt = DateTime.UtcNow;
            task.Machine = machine;
            task.Employee = employee;

            maintenanceTasks.Add(task);

            return task;
        }

        public bool UpdateMaintenanceTask(int id, MaintenanceTask task)
        {
            var existingTask = GetMaintenanceTaskById(id);

            if (existingTask == null)
            {
                return false;
            }

            var machine = machineService.GetMachineById(task.MachineId);
            var employee = employeeService.GetEmployeeById(task.EmployeeId);

            if (machine == null)
            {
                return false;
            }

            if (employee == null)
            {
                return false;
            }

            existingTask.MachineId = task.MachineId;
            existingTask.EmployeeId = task.EmployeeId;
            existingTask.Description = task.Description;
            existingTask.IsCompleted = task.IsCompleted;

            existingTask.Machine = machine;
            existingTask.Employee = employee;

            return true;
        }

        public bool DeleteMaintenanceTask(int id)
        {
            var existingTask = GetMaintenanceTaskById(id);

            if (existingTask == null)
            {
                return false;
            }

            return maintenanceTasks.Remove(existingTask);
        }
    }
}