using MaintenanceManager.API.Data;
using MaintenanceManager.API.Interfaces;
using MaintenanceManager.API.Services;
using Microsoft.EntityFrameworkCore;

namespace MaintenanceManager.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddDbContext<MaintenanceDbContext>(options =>
                options.UseSqlite("Data Source=maintenance.db"));

            builder.Services.AddScoped<IMachineService, MachineService>();
            builder.Services.AddScoped<IEmployeeService, EmployeeService>();
            builder.Services.AddScoped<IMaintenanceTaskService, MaintenanceTaskService>();

            builder.Services.AddControllers();
            builder.Services.AddOpenApi();

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();
            app.UseAuthorization();
            app.MapControllers();

            app.Run();
        }
    }
}