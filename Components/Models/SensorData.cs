using System.ComponentModel.DataAnnotations;

namespace DashboardData.Models;

public class SensorData
{
    public int Id { get; set; }
    
    [Required]
    public string Name { get; set; } = string.Empty;
    
    public string Type { get; set; } = "Température";
    
    public double Value { get; set; }
    
    public DateTime LastUpdate { get; set; } = DateTime.Now;
    
    public int LocationId { get; set; }
    public Location Location { get; set; } = null!;
    
    public ICollection<Tag> Tags { get; set; } = new List<Tag>();
    
    public ICollection<SensorValueHistory> Values { get; set; } = new List<SensorValueHistory>();
}