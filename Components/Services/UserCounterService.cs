namespace DashboardData.Services;

public class UserCounterService
{
    // Propriété pour stocker le compteur
    public int Count { get; private set; } = 0;

    // Méthode pour incrémenter le compteur
    public void Increment()
    {
        Count++;
    }

    // Pour identifier l'instance (utile pour le debug)
    public Guid InstanceId { get; } = Guid.NewGuid();
}
