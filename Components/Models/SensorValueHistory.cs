using System.ComponentModel.DataAnnotations;

namespace DashboardData.Models;

public class SensorValueHistory
{
    public int Id { get; set; }
    
    public double MeasuredValue { get; set; }
    
    public DateTime Date { get; set; }
    
    public int SensorDataId { get; set; }
    
    public SensorData Sensor { get; set; } = null!;
}