using MaintenanceManager.API.Data;
using MaintenanceManager.API.Entities;
using MaintenanceManager.API.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MaintenanceManager.API.Services
{
    public class MaintenanceTaskService : IMaintenanceTaskService
    {
        private readonly MaintenanceDbContext context;
        private readonly IMachineService machineService;
        private readonly IEmployeeService employeeService;

        public MaintenanceTaskService(
            MaintenanceDbContext context,
            IMachineService machineService,
            IEmployeeService employeeService)
        {
            this.context = context;
            this.machineService = machineService;
            this.employeeService = employeeService;
        }

        public async Task<ICollection<MaintenanceTask>> GetAllMaintenanceTasksAsync()
        {
            return await context.Set<MaintenanceTask>()
                .Include(task => task.Machine)
                .Include(task => task.Employee)
                .ToListAsync();
        }

        public async Task<MaintenanceTask?> GetMaintenanceTaskByIdAsync(int id)
        {
            return await context.Set<MaintenanceTask>()
                .Include(task => task.Machine)
                .Include(task => task.Employee)
                .FirstOrDefaultAsync(task => task.Id == id);
        }

        public async Task<MaintenanceTask> CreateMaintenanceTaskAsync(MaintenanceTask task)
        {
            var machine = await machineService.GetMachineByIdAsync(task.MachineId);

            if (machine == null)
            {
                throw new ArgumentException("Machine not found");
            }

            var employee = await employeeService.GetEmployeeByIdAsync(task.EmployeeId);

            if (employee == null)
            {
                throw new ArgumentException("Employee not found");
            }

            task.CreatedAt = DateTime.UtcNow;
            task.Machine = machine;
            task.Employee = employee;

            context.Set<MaintenanceTask>().Add(task);
            await context.SaveChangesAsync();

            return task;
        }

        public async Task<bool> UpdateMaintenanceTaskAsync(int id, MaintenanceTask task)
        {
            var existingTask = await context.Set<MaintenanceTask>().FindAsync(id);

            if (existingTask == null)
            {
                return false;
            }

            var machine = await machineService.GetMachineByIdAsync(task.MachineId);

            if (machine == null)
            {
                return false;
            }

            var employee = await employeeService.GetEmployeeByIdAsync(task.EmployeeId);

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

            await context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteMaintenanceTaskAsync(int id)
        {
            var existingTask = await context.Set<MaintenanceTask>().FindAsync(id);

            if (existingTask == null)
            {
                return false;
            }

            context.Set<MaintenanceTask>().Remove(existingTask);
            await context.SaveChangesAsync();

            return true;
        }
    }
}