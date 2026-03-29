using System.ComponentModel.DataAnnotations;

namespace DashboardData.Models;

public class SensorData
{
    public int Id { get; set; }
    
    [Required(ErrorMessage = "Le nom du capteur est requis.")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Le nom doit faire entre 3 et 50 caractères.")]
    public string Name { get; set; } = string.Empty;
    
    public string Type { get; set; } = "Température";
    
    [Range(-50.0, 150.0, ErrorMessage = "La valeur doit être comprise entre -50 et 150.")]
    public double Value { get; set; }
    
    public DateTime LastUpdate { get; set; } = DateTime.Now;
    
    [Range(1, int.MaxValue, ErrorMessage = "Veuillez sélectionner un lieu valide.")]
    public int LocationId { get; set; }
    
    public Location Location { get; set; } = null!;
    
    public ICollection<Tag> Tags { get; set; } = new List<Tag>();
    
    public ICollection<SensorValueHistory> Values { get; set; } = new List<SensorValueHistory>();
}