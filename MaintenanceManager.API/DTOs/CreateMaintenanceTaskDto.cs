namespace MaintenanceManager.API.DTOs
{
    public class CreateMaintenanceTaskDto
    {
        public int MachineId { get; set; }
        public int EmployeeId { get; set; }
        public string Description { get; set; } = string.Empty;
        public bool IsCompleted { get; set; }
    }
}