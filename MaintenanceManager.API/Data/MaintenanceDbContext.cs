using MaintenanceManager.API.Entities;
using Microsoft.EntityFrameworkCore;

namespace MaintenanceManager.API.Data;

public class MaintenanceDbContext : DbContext
{
    public MaintenanceDbContext(DbContextOptions<MaintenanceDbContext> options)
        : base(options)
    {
    }

    public DbSet<Employee> Employees => Set<Employee>();
}
