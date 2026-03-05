using DashboardData.Models;
using DashboardData.Data;           // Pour accéder à AppDbContext
using Microsoft.EntityFrameworkCore; // Pour les méthodes Async d'EF Core

namespace DashboardData.Services;

public class SensorService : ISensorService
{
    private readonly AppDbContext _context;

    // ACTIVITÉ 1 - Injection du DbContext dans le constructeur
    public SensorService(AppDbContext context)
    {
        _context = context;
    }

    // ACTIVITÉ 2 - Méthode ASYNC avec Include() pour la jointure
    public async Task<List<SensorData>> GetSensorsAsync()
    {
        // Récupère tous les capteurs avec leur localisation associée
        // EF Core traduit Include par un JOIN SQL vers la table Location
        return await _context.Sensors
            .Include(s => s.Location)  // Jointure avec la table Location
            .ToListAsync();             // Exécution de la requête SQL
    }

    // ACTIVITÉ 2 - Méthode d'ajout asynchrone
    public async Task AddSensorAsync(SensorData sensor)
    {
        // 1. Ajout en mémoire tracker EF
        _context.Sensors.Add(sensor);
        
        // 2. Sauvegarde en base (génère le INSERT INTO SQL)
        await _context.SaveChangesAsync();
    }

    // ACTIVITÉ 3 - Filtrage LINQ directement en base de données
    public async Task<List<SensorData>> GetCriticalSensorsAsync(double threshold)
    {
        return await _context.Sensors
            .Include(s => s.Location)
            .Where(s => s.Value > threshold)        // Traduit en : WHERE Value > @threshold
            .OrderByDescending(s => s.Value)        // Traduit en : ORDER BY Value DESC
            .ToListAsync();                          // Déclenche l'exécution SQL
    }

    public async Task<int> GetTotalCountAsync()
    {
        return await _context.Sensors.CountAsync();
    }

    public async Task<double> GetAverageValueAsync()
    {
        if (!await _context.Sensors.AnyAsync())
            return 0; 
        return await _context.Sensors.AverageAsync(s => s.Value);
    }

    public async Task<double> GetMaxValueAsync()
    {
        if (!await _context.Sensors.AnyAsync())
            return 0; 
        return await _context.Sensors.MaxAsync(s => s.Value);
    }

    // Méthodes synchrones (conservées pour compatibilité - optionnelles)
    public List<SensorData> GetSensors() 
    {
        // Version synchrone déconseillée - à éviter avec une vraie DB
        return _context.Sensors
            .Include(s => s.Location)
            .ToList();
    }

    public void AddSensor(SensorData sensor)
    {
        _context.Sensors.Add(sensor);
        _context.SaveChanges(); // Version synchrone
    }
}