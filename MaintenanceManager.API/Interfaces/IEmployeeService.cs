using MaintenanceManager.API.Entities;

namespace MaintenanceManager.API.Interfaces
{
    public interface IEmployeeService
    {
        ICollection<Employee> GetAllEmployees();
        Employee? GetEmployeeById(int id);
        Employee CreateEmployee(Employee employee);
        bool UpdateEmployee(int id, Employee employee);
        bool DeleteEmployee(int id);
    }
}
