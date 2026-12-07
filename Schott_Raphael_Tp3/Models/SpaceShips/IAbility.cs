namespace Models.SpaceShips;

/// <summary>Aptitude spéciale d'un vaisseau, utilisée au début de chaque tour de jeu.</summary>
public interface IAbility
{
    /// <summary>Utilise l'aptitude. La liste reçue est l'ordre de jeu du tour (elle contient le vaisseau du joueur).</summary>
    void UseAbility(List<Spaceship> spaceships);
}
