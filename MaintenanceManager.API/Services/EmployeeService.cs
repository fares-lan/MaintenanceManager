using MaintenanceManager.API.Data;
using MaintenanceManager.API.Entities;
using MaintenanceManager.API.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MaintenanceManager.API.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly MaintenanceDbContext context;

        public EmployeeService(MaintenanceDbContext context)
        {
            this.context = context;
        }

        public async Task<ICollection<Employee>> GetAllEmployeesAsync()
        {
            return await context.Employees.ToListAsync();
        }

        public async Task<Employee?> GetEmployeeByIdAsync(int id)
        {
            return await context.Employees.FindAsync(id);
        }

        public async Task<Employee> CreateEmployeeAsync(Employee employee)
        {
            context.Employees.Add(employee);
            await context.SaveChangesAsync();

            return employee;
        }

        public async Task<bool> UpdateEmployeeAsync(int id, Employee employee)
        {
            var existingEmployee = await GetEmployeeByIdAsync(id);

            if (existingEmployee == null)
            {
                return false;
            }

            existingEmployee.FirstName = employee.FirstName;
            existingEmployee.LastName = employee.LastName;
            existingEmployee.Email = employee.Email;
            existingEmployee.Department = employee.Department;

            await context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteEmployeeAsync(int id)
        {
            var employee = await GetEmployeeByIdAsync(id);

            if (employee == null)
            {
                return false;
            }

            context.Employees.Remove(employee);
            await context.SaveChangesAsync();

            return true;
        }
    }
}