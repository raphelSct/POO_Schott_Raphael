namespace Schott_Raphael_Tp2.Tests;

/// <summary>Comportements propres à chaque vaisseau : Dart, B-Wings, Rocinante et ViperMKII.</summary>
public class EnemyBehaviorTests
{
    // ---------- Dart : ses armes Direct sont toujours prêtes ----------

    [Fact]
    public void Dart_ShootsWithItsDirectWeaponEveryTurn_WithoutReloading()
    {
        // Laser : dégâts de 2 à 3. Chaque tir tire Next(10) = 1 (touché) puis NextDouble() = 0,5 (2,5 dégâts)
        var random = new ScriptedRandom(new[] { 1, 1 }, new[] { 0.5, 0.5 });
        var dart = new Dart(random);
        var target = new TestShip(structure: 100);

        dart.ShootTarget(target); // le Laser aurait dû recharger 2 tours
        dart.ShootTarget(target); // et là encore

        Assert.Equal(95, target.CurrentStructure);
    }

    // ---------- B-Wings : ses armes Explosive sont toujours prêtes ----------

    [Fact]
    public void BWings_ShootsWithItsExplosiveWeaponEveryTurn_WithoutReloading()
    {
        // Hammer : dégâts de 1 à 8, doublés. Tirage Next(4) = 1 (touché), NextDouble() = 0,5 : (1 + 0,5 × 7) × 2 = 9
        var random = new ScriptedRandom(new[] { 1, 1 }, new[] { 0.5, 0.5 });
        var bWings = new BWings(random);
        var target = new TestShip(structure: 100);

        bWings.ShootTarget(target);
        bWings.ShootTarget(target);

        Assert.Equal(82, target.CurrentStructure);
    }

    // ---------- Rocinante : esquive un tir sur deux ----------

    [Fact]
    public void Rocinante_DodgesTheShot_WhenTheDrawIsZero()
    {
        Spaceship rocinante = new Rocinante(new ScriptedRandom(new[] { 0 })); // typé Spaceship : TakeDamages est bien virtuelle

        rocinante.TakeDamages(4);

        Assert.Equal(5, rocinante.CurrentShield);
        Assert.Equal(3, rocinante.CurrentStructure);
    }

    [Fact]
    public void Rocinante_TakesTheDamages_WhenTheDrawIsOne()
    {
        Spaceship rocinante = new Rocinante(new ScriptedRandom(new[] { 1 }));

        rocinante.TakeDamages(4);

        Assert.Equal(1, rocinante.CurrentShield);
    }

    [Fact]
    public void Rocinante_DodgesAboutHalfOfTheShots()
    {
        const int shots = 10000;
        var random = new Random(42);
        int hits = 0;
        for (int i = 0; i < shots; i++)
        {
            var rocinante = new Rocinante(random);
            rocinante.TakeDamages(1);
            if (rocinante.CurrentShield < rocinante.MaxShield)
            {
                hits++;
            }
        }

        Assert.InRange(hits / (double)shots, 0.48, 0.52);
    }

    // ---------- ViperMKII : une seule arme prête par tour ----------

    [Fact]
    public void ViperMKII_WithNoReadyWeapon_DoesNotShoot()
    {
        // Aucun tirage prévu : sans arme prête, le vaisseau ne tire pas et ne tire rien au sort
        var viper = new ViperMKII(new ScriptedRandom());
        var target = new TestShip(structure: 100);

        viper.ShootTarget(target);

        Assert.Equal(100, target.CurrentStructure);
    }

    [Theory]
    [InlineData(0, "Mitrailleuse")]
    [InlineData(1, "EMG")]
    [InlineData(2, "Missile")]
    public void ViperMKII_ShootsWithExactlyOneOfItsReadyWeapons(int drawnIndex, string expectedWeaponName)
    {
        // Le premier tirage choisit l'arme parmi les 3 prêtes ; les suivants servent à l'arme choisie
        var random = new ScriptedRandom(new[] { drawnIndex, 1 }, new[] { 0.5 });
        var viper = new ViperMKII(random);
        MakeAllWeaponsReady(viper);

        viper.ShootTarget(new TestShip(structure: 100));

        Weapon[] weaponsThatShot = viper.Weapons.Where(weapon => !weapon.IsReady).ToArray();
        Weapon firedWeapon = Assert.Single(weaponsThatShot);
        Assert.Equal(expectedWeaponName, firedWeapon.Name);
    }

    [Fact]
    public void ViperMKII_ChoosesOnlyAmongTheReadyWeapons()
    {
        // Après un seul tour de rechargement, seule la Mitrailleuse (1 tour) est prête : Next(1) = 0
        var random = new ScriptedRandom(new[] { 0, 1 }, new[] { 0.5 });
        var viper = new ViperMKII(random);
        viper.ReloadWeapons();
        var target = new TestShip(structure: 100);

        viper.ShootTarget(target);

        Assert.Equal(93, target.CurrentStructure); // Mitrailleuse : 6 + 0,5 × (8 - 6) = 7 dégâts
    }

    private static void MakeAllWeaponsReady(Spaceship ship)
    {
        for (int turn = 0; turn < 10; turn++)
        {
            ship.ReloadWeapons();
        }
    }
}
