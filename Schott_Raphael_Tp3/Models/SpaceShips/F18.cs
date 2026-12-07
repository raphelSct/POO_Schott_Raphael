namespace Models.SpaceShips;

/// <summary>Kamikaze ennemi : sans arme, il explose au contact du vaisseau du joueur.</summary>
public class F18 : Spaceship, IAbility
{
    private const double ExplosionDamages = 10;

    public F18() : base("F-18", 15, 0)
    {
    }

    public void UseAbility(List<Spaceship> spaceships)
    {
        if (IsDestroyed)
        {
            return;
        }

        int ownPosition = spaceships.IndexOf(this);
        int playerPosition = spaceships.FindIndex(ship => ship.BelongsToPlayer);

        // « Au contact » : le F-18 est juste à côté du vaisseau du joueur dans l'ordre de jeu
        // (donc à la position 0 ou 2 si le joueur est à la position 1)
        bool isInContact = ownPosition >= 0 && playerPosition >= 0 && Math.Abs(ownPosition - playerPosition) == 1;
        if (!isInContact)
        {
            return;
        }

        Spaceship player = spaceships[playerPosition];
        Console.WriteLine($"  {Name} : « Salut les mecs c'est moi ! » Il explose contre {player.Name} ({ExplosionDamages} points de dégâts).");
        player.TakeDamages(ExplosionDamages);
        Destroy();
    }
}
