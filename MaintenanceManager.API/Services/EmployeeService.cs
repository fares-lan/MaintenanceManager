using MaintenanceManager.API.Entities;
using MaintenanceManager.API.Interfaces;

namespace MaintenanceManager.API.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly ICollection<Employee> employees
            = new List<Employee>();

        private int nextId = 1;

        public ICollection<Employee> GetAllEmployees()
        {
            return employees.ToList();
        }

        public Employee? GetEmployeeById(int id)
        {
            foreach (Employee employee in employees)
            {
                if (employee.Id == id)
                {
                    return employee;
                }
            }

            return null;
        }

        public Employee CreateEmployee(Employee employee)
        {
            employee.Id = nextId++;
            employees.Add(employee);

            return employee;
        }

        public bool UpdateEmployee(int id, Employee employee)
        {
            var existingEmployee = GetEmployeeById(id);

            if (existingEmployee == null)
            {
                return false;
            }

            existingEmployee.FirstName = employee.FirstName;
            existingEmployee.LastName = employee.LastName;
            existingEmployee.Email = employee.Email;
            existingEmployee.Department = employee.Department;

            return true;
        }

        public bool DeleteEmployee(int id)
        {
            var employee = GetEmployeeById(id);

            if (employee == null)
            {
                return false;
            }

            return employees.Remove(employee);
        }

    }
}