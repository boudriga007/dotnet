using DashboardData.Models;
using DashboardData.Data;
using Microsoft.EntityFrameworkCore;

namespace DashboardData.Services;

public class SensorService : ISensorService
{
    private readonly AppDbContext _context;

    public SensorService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<SensorData>> GetSensorsAsync()
    {
        return await _context.Sensors
            .Include(s => s.Location)
            .ToListAsync();
    }

    public async Task<List<SensorData>> GetCriticalSensorsAsync(double threshold)
    {
        return await _context.Sensors
            .Include(s => s.Location)
            .Where(s => s.Value > threshold)
            .OrderByDescending(s => s.Value)
            .ToListAsync();
    }

    public async Task<int> GetTotalCountAsync()
    {
        return await _context.Sensors.CountAsync();
    }

    public async Task<double> GetAverageValueAsync()
    {
        if (!await _context.Sensors.AnyAsync()) return 0;
        return await _context.Sensors.AverageAsync(s => s.Value);
    }

    public async Task<double> GetMaxValueAsync()
    {
        if (!await _context.Sensors.AnyAsync()) return 0;
        return await _context.Sensors.MaxAsync(s => s.Value);
    }

    // ✅ TP7 - Activité 1 : Récupérer tous les lieux
    public async Task<List<Location>> GetLocationsAsync()
    {
        return await _context.Locations.ToListAsync();
    }

    // ✅ TP7 - Activité 1 : Récupérer un capteur par son Id
    public async Task<SensorData?> GetSensorByIdAsync(int id)
    {
        return await _context.Sensors
            .Include(s => s.Location)
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    // ✅ TP7 - Activité 1 : Ajouter un capteur (avec historique)
    public async Task AddSensorAsync(SensorData sensor)
    {
        sensor.LastUpdate = DateTime.Now;
        
        // Vérifier que Values n'est pas null avant d'ajouter
        if (sensor.Values == null)
        {
            sensor.Values = new List<SensorValueHistory>();
        }
        
        sensor.Values.Add(new SensorValueHistory 
        {
            MeasuredValue = sensor.Value,
            Date = DateTime.Now
        });
        
        _context.Sensors.Add(sensor);
        await _context.SaveChangesAsync();
    }

    // ✅ TP7 - Activité 1 : Modifier un capteur (avec historique)
    public async Task UpdateSensorAsync(SensorData sensor)
    {
        sensor.LastUpdate = DateTime.Now;
        
        // Vérifier que Values n'est pas null avant d'ajouter
        if (sensor.Values == null)
        {
            sensor.Values = new List<SensorValueHistory>();
        }
        
        sensor.Values.Add(new SensorValueHistory 
        {
            MeasuredValue = sensor.Value,
            Date = DateTime.Now
        });
        
        _context.Sensors.Update(sensor);
        await _context.SaveChangesAsync();
    }

    // ✅ TP7 - Activité 1 : Supprimer un capteur
    public async Task DeleteSensorAsync(int id)
    {
        var sensor = await _context.Sensors.FindAsync(id);
        if (sensor != null)
        {
            _context.Sensors.Remove(sensor);
            await _context.SaveChangesAsync();
        }
    }

    // Méthodes synchrones (conservées pour compatibilité)
    public List<SensorData> GetSensors()
    {
        return _context.Sensors
            .Include(s => s.Location)
            .ToList();
    }

    public void AddSensor(SensorData sensor)
    {
        _context.Sensors.Add(sensor);
        _context.SaveChanges();
    }
}