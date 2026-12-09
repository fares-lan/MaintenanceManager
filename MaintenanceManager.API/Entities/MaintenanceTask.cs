namespace MaintenanceManager.API.Entities
{
    public class MaintenanceTask
    {
        public int Id { get; set; }
        public int MachineId { get; set; }
        public int EmployeeId { get; set; }
        public string Description { get; set; } = string.Empty;
        public Boolean IsCompleted { get; set; }
        public DateTime CreatedAt { get; set; }
        public Machine Machine { get; set; } = null!;
        public Employee Employee { get; set; } = null!;

    }
}
