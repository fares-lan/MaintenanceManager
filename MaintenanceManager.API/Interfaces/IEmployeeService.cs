using MaintenanceManager.API.Entities;

namespace MaintenanceManager.API.Interfaces
{
    public interface IEmployeeService
    {
        Task<ICollection<Employee>> GetAllEmployeesAsync();
        Task<Employee?> GetEmployeeByIdAsync(int id);
        Task<Employee> CreateEmployeeAsync(Employee employee);
        Task<bool> UpdateEmployeeAsync(int id, Employee employee);
        Task<bool> DeleteEmployeeAsync(int id);
    }
}