using DashboardData.Models;

namespace DashboardData.Services;

public interface ISensorService
{
    List<SensorData> GetSensors();
    
    Task<List<SensorData>> GetSensorsAsync();
    
    void AddSensor(SensorData sensor);
}