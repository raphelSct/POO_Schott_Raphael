using SpaceInvadersArmory;

namespace Models.SpaceShips;

/// <summary>Vaisseau du joueur : il ne tire qu'avec une seule de ses armes prêtes par tour.</summary>
public class ViperMKII : Spaceship
{
    public ViperMKII(Random? random = null) : base("ViperMKII", 10, 15, random)
    {
        AddArmoryWeapon("Mitrailleuse");
        AddArmoryWeapon("EMG");
        AddArmoryWeapon("Missile");
    }

    public override bool BelongsToPlayer => true;

    public override void ShootTarget(Spaceship target)
    {
        List<Weapon> readyWeapons = Weapons.Where(weapon => weapon.IsReady).ToList();
        if (readyWeapons.Count == 0)
        {
            return;
        }

        // Choix au hasard parmi les armes prêtes : en prenant toujours la première, la Mitrailleuse
        // (rechargement d'un seul tour, donc presque toujours prête) serait la seule arme utilisée
        Weapon chosenWeapon = readyWeapons[RandomGenerator.Next(readyWeapons.Count)];
        ShootWith(new[] { chosenWeapon }, target);
    }
}
