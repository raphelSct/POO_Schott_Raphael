namespace Schott_Raphael_Tp3.Tests;

/// <summary>Partie 2.4 : la boucle de jeu lancée avec le vaisseau du joueur courant.</summary>
[TestClass]
public class BattleTests
{
    [TestInitialize]
    public void RestoreTheArmory()
    {
        Armory.Instance.Reset();
    }

    [TestCleanup]
    public void RestoreTheArmoryAfterwards()
    {
        Armory.Instance.Reset();
    }

    [TestMethod]
    public void Run_WithTheSameSeed_PlaysTheSameGame()
    {
        Assert.AreEqual(Play(42), Play(42));
    }

    [TestMethod]
    public void Run_ReturnsTheResultItDisplays()
    {
        for (int seed = 0; seed < 100; seed++)
        {
            var random = new Random(seed);
            EBattleResult result = EBattleResult.Draw;

            string output = ConsoleSession.Run(() => result = new Battle(new ViperMKII(random), random).Run());

            string expected = result switch
            {
                EBattleResult.Victory => "Victoire :",
                EBattleResult.Defeat => "Défaite :",
                _ => "Match nul :"
            };
            StringAssert.Contains(output, expected);
        }
    }

    [TestMethod]
    public void Run_RepairsTheShipDamagedInAPreviousGame_AndKeepsItsWeapons()
    {
        var ship = new ViperMKII();
        ship.RemoveWeapon(ship.Weapons[2]);
        ship.TakeDamages(1000); // détruit lors d'une partie précédente

        string output = ConsoleSession.Run(() => new Battle(ship, new Random(42)).Run());

        StringAssert.Contains(output, "=== Tour 1 ===");
        CollectionAssert.AreEqual(new[] { "Mitrailleuse", "EMG" }, ship.Weapons.Select(weapon => weapon.Name).ToArray());
    }

    [TestMethod]
    [Timeout(10000)]
    public void Run_WhenNobodyCanHurtAnyone_EndsInADraw()
    {
        // Toutes les armes des vaisseaux passent à 0 dégât : sans limite de tours, la partie ne finirait jamais
        foreach (Weapon weapon in Armory.Instance.Weapons.ToList())
        {
            Armory.Instance.ReplaceWeapon(weapon, new Weapon(weapon.Name, 0, 0, weapon.Type, weapon.BaseReloadTime));
        }
        EBattleResult result = EBattleResult.Victory;

        ConsoleSession.Run(() => result = new Battle(new ViperMKII(), new Random(42)).Run());

        Assert.AreEqual(EBattleResult.Draw, result);
    }

    private static string Play(int seed)
    {
        var random = new Random(seed);
        return ConsoleSession.Run(() => new Battle(new ViperMKII(random), random).Run());
    }
}
