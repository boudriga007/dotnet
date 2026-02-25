using System.ComponentModel.DataAnnotations;

namespace DashboardData.Models;

public class Tag
{
    public int Id { get; set; }
    
    [Required]
    public string Label { get; set; } = string.Empty;
    
    // Navigation property N-to-N: Un tag peut être sur plusieurs capteurs
    public ICollection<SensorData> Sensors { get; set; } = new List<SensorData>();
}