namespace Schott_Raphael_Tp2.Tests.Helpers;

/// <summary>
/// Vaisseau minimal pour tester Spaceship (classe abstraite) sans les règles d'un vrai vaisseau.
/// Il compte aussi les appels à TakeDamages, pour vérifier qu'un tir ne les multiplie pas.
/// </summary>
public class TestShip : Spaceship
{
    public TestShip(string name = "TestShip", double structure = 10, double shield = 0, Random? random = null)
        : base(name, structure, shield, random)
    {
    }

    public int TakeDamagesCalls { get; private set; }

    /// <summary>Équipe le vaisseau de copies des armes de l'armurerie portant ces noms.</summary>
    public TestShip WithWeapons(params string[] weaponNames)
    {
        foreach (string weaponName in weaponNames)
        {
            AddArmoryWeapon(weaponName);
        }
        return this;
    }

    /// <summary>Recharge assez de tours pour que toutes les armes soient prêtes (la plus lente met 6 tours).</summary>
    public void MakeWeaponsReady()
    {
        for (int turn = 0; turn < 10; turn++)
        {
            ReloadWeapons();
        }
    }

    public override void TakeDamages(double damages)
    {
        TakeDamagesCalls++;
        base.TakeDamages(damages);
    }
}
