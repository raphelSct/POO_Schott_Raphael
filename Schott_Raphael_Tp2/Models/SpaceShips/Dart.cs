using SpaceInvadersArmory;

namespace Models.SpaceShips;

/// <summary>Chasseur ennemi : fragile, mais ses armes Direct sont toujours prêtes à tirer.</summary>
public class Dart : Spaceship
{
    public Dart(Random? random = null) : base("Dart", 10, 3, random)
    {
        AddArmoryWeapon("Laser");
    }

    public override void ShootTarget(Spaceship target)
    {
        // Un Dart ne tient pas compte du temps de chargement de ses armes Direct
        ForceReload(EWeaponType.Direct);
        base.ShootTarget(target);
    }
}
