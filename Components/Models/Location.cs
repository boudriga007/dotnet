using System.ComponentModel.DataAnnotations;

namespace DashboardData.Models;

public class Location
{
    public int Id { get; set; }
    
    [Required]
    public string Name { get; set; } = string.Empty;
    
    public string? Building { get; set; }
    
    public ICollection<SensorData> Sensors { get; set; } = new List<SensorData>();
}