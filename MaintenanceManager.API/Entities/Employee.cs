using System.Text.Json.Serialization;

namespace MaintenanceManager.API.Entities
{
    public class Employee
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;

        [JsonIgnore]
        public ICollection<MaintenanceTask> MaintenanceTasks { get; set; }
            = new List<MaintenanceTask>();
    }
}