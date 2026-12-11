using System.ComponentModel.DataAnnotations;

namespace MaintenanceManager.API.DTOs
{
    public class SaveMachineDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Location { get; set; } = string.Empty;

        public bool IsOperational { get; set; }

        public DateTime InstallationDate { get; set; }
    }
}
