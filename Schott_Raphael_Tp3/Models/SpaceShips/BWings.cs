using SpaceInvadersArmory;

namespace Models.SpaceShips;

/// <summary>Vaisseau lourd ennemi (sans bouclier) : ses armes Explosive sont toujours prêtes à tirer.</summary>
public class BWings : Spaceship
{
    public BWings(Random? random = null) : base("B-Wings", 30, 0, random)
    {
        AddArmoryWeapon("Hammer");
    }

    public override void ShootTarget(Spaceship target)
    {
        // Un B-Wings ne tient pas compte du temps de chargement de ses armes Explosive
        ForceReload(EWeaponType.Explosive);
        base.ShootTarget(target);
    }
}
