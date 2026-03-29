using DashboardData.Components;
using DashboardData.Services;
using DashboardData.Data;
using Microsoft.EntityFrameworkCore;
using DashboardData.Models;

var builder = WebApplication.CreateBuilder(args);

// Ajout des services Razor Components
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Enregistrement du service (TP4)
builder.Services.AddScoped<ISensorService, SensorService>();

// Enregistrement du DbContext avec SQLite
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connectionString));

var app = builder.Build();

// Création/Validation de la base au démarrage
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<AppDbContext>();
        
        // Crée la base si elle n'existe pas
        context.Database.EnsureCreated();
        
        Console.WriteLine("✅ Base de données vérifiée avec succès");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"❌ Erreur de base de données : {ex.Message}");
    }
}

// 🌱 EXERCICE 1 & 2 : Génération des données de test
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<AppDbContext>();
    
    // EXERCICE 1 : Création des données de base (locations, tags, capteurs)
    if (!context.Sensors.Any())
    {
        Console.WriteLine("--- 🌱 Génération des données de test (Exercice 1) ---");
        
        // Création des emplacements
        var labo = new Location { Name = "Laboratoire", Building = "Bâtiment A" };
        var usine = new Location { Name = "Zone Industrielle", Building = "Bâtiment B" };
        var bureau = new Location { Name = "Open Space", Building = "Bâtiment C" };
        
        context.Locations.AddRange(labo, usine, bureau);
        context.SaveChanges(); 
        
        // Création des tags
        var critique = new Tag { Label = "Critique" };
        var maintenance = new Tag { Label = "Maintenance" };
        var environnement = new Tag { Label = "Environnement" };
        var securite = new Tag { Label = "Sécurité" };
        
        context.Tags.AddRange(critique, maintenance, environnement, securite);
        context.SaveChanges(); 
        
        // Création des capteurs
        var capteurs = new List<SensorData>
        {
            new SensorData
            {
                Name = "Temp_Laboratoire",
                Type = "Température",
                Value = 22.5,
                LocationId = labo.Id,
                Tags = new List<Tag> { environnement, critique }
            },
            new SensorData
            {
                Name = "Pression_Usine",
                Type = "Pression",
                Value = 1013.2,
                LocationId = usine.Id,
                Tags = new List<Tag> { maintenance }
            },
            new SensorData
            {
                Name = "CO2_Bureau",
                Type = "Qualité Air",
                Value = 450,
                LocationId = bureau.Id,
                Tags = new List<Tag> { environnement, securite }
            },
            new SensorData
            {
                Name = "Humidité_Labo",
                Type = "Humidité",
                Value = 55.0,
                LocationId = labo.Id,
                Tags = new List<Tag> { environnement }
            }
        };
        
        context.Sensors.AddRange(capteurs);
        context.SaveChanges();
        
        Console.WriteLine($"✅ {capteurs.Count} capteurs ajoutés avec leurs relations");
    }
    
    // EXERCICE 2 : Ajout de l'historique des valeurs (S'EXÉCUTE TOUJOURS)
    Console.WriteLine("--- 📊 Vérification de l'historique (Exercice 2) ---");
    
    if (!context.SensorValueHistory.Any())
    {
        Console.WriteLine("Ajout de l'historique des valeurs...");
        
        var random = new Random();
        var capteurs = context.Sensors.ToList();
        
        foreach (var capteur in capteurs)
        {
            for (int i = 0; i < 5; i++)
            {
                var variation = random.NextDouble() * 10 - 5; 
                var historiqueValue = capteur.Value + variation;
                
                var dateHistorique = DateTime.Now.AddHours(-i * 6);
                
                // ✅ CORRECTION : Utiliser MeasuredValue et Date au lieu de Value et Timestamp
                var historique = new SensorValueHistory
                {
                    MeasuredValue = Math.Round(historiqueValue, 2),
                    Date = dateHistorique,
                    SensorDataId = capteur.Id
                };
                
                context.SensorValueHistory.Add(historique);
            }
        }
        
        context.SaveChanges();
        Console.WriteLine($"✅ Historique ajouté : {capteurs.Count * 5} valeurs créées");
    }
    else
    {
        Console.WriteLine($"ℹ️ L'historique contient déjà {context.SensorValueHistory.Count()} valeurs");
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();
app.UseAntiforgery();
app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();