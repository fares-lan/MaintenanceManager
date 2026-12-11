using System.ComponentModel.DataAnnotations;

namespace MaintenanceManager.API.DTOs
{
    public class CreateMaintenanceTaskDto
    {
        [Range(1, int.MaxValue)]
        public int MachineId { get; set; }
        [Range(1, int.MaxValue)]
        public int EmployeeId { get; set; }
        [Required]
        public string Description { get; set; } = string.Empty;
        public bool IsCompleted { get; set; }
    }
}
