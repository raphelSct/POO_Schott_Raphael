namespace Models.SpaceShips;

/// <summary>Téléporteur ennemi : sans arme, il déplace un vaisseau au hasard dans l'ordre de jeu.</summary>
public class Tardis : Spaceship, IAbility
{
    public Tardis(Random? random = null) : base("Tardis", 1, 0, random)
    {
    }

    public void UseAbility(List<Spaceship> spaceships)
    {
        // Avec moins de deux vaisseaux, il n'y a aucun autre endroit où en déplacer un
        if (IsDestroyed || spaceships.Count < 2)
        {
            return;
        }

        // Le vaisseau déplacé est tiré au hasard : ce peut être celui du joueur (de quoi surprendre un F-18)
        int oldPosition = RandomGenerator.Next(spaceships.Count);
        Spaceship movedShip = spaceships[oldPosition];

        // La nouvelle position est tirée parmi les autres positions de la liste : on tire dans [0 ; Count - 2],
        // puis on saute l'ancienne position pour ne jamais retomber au même endroit
        int newPosition = RandomGenerator.Next(spaceships.Count - 1);
        if (newPosition >= oldPosition)
        {
            newPosition++;
        }

        spaceships.RemoveAt(oldPosition);
        spaceships.Insert(newPosition, movedShip);
        Console.WriteLine($"  {Name} : déplace {movedShip.Name} de la position {oldPosition} à la position {newPosition}.");
    }
}
