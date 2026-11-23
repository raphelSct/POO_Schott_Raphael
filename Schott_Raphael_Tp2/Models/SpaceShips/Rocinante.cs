namespace Models.SpaceShips;

/// <summary>Bombardier ennemi : rapide, il esquive un tir sur deux.</summary>
public class Rocinante : Spaceship
{
    public Rocinante(Random? random = null) : base("Rocinante", 3, 5, random)
    {
        AddArmoryWeapon("Torpille");
    }

    public override void TakeDamages(double damages)
    {
        // L'arme ne connaît pas sa cible : c'est le Rocinante qui esquive, une fois sur deux
        if (RandomGenerator.Next(2) == 0)
        {
            return;
        }
        base.TakeDamages(damages);
    }
}
