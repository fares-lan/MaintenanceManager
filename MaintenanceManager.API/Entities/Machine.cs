using System.Text.Json.Serialization;

namespace MaintenanceManager.API.Entities
{
    public class Machine
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public bool IsOperational { get; set; }
        public DateTime InstallationDate { get; set; }

        [JsonIgnore]
        public ICollection<MaintenanceTask> MaintenanceTasks { get; set; }
            = new List<MaintenanceTask>();
    }
}