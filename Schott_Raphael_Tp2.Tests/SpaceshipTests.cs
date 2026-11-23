namespace Schott_Raphael_Tp2.Tests;

public class SpaceshipTests
{
    // ---------- Dégâts, bouclier, destruction ----------

    [Theory]
    [InlineData(3, 10, 5, 0, 8)] // le bouclier casse, le reste retombe sur la structure
    [InlineData(3, 10, 2, 1, 10)] // le bouclier absorbe tout
    [InlineData(3, 10, 3, 0, 10)] // bouclier détruit pile, structure intacte
    [InlineData(0, 10, 4, 0, 6)] // pas de bouclier : tout sur la structure
    [InlineData(3, 10, 50, 0, 0)] // ni le bouclier ni la structure ne descendent sous 0
    [InlineData(3, 10, 0, 3, 10)] // aucun dégât
    [InlineData(3, 10, -4, 3, 10)] // des dégâts négatifs ne soignent pas
    public void TakeDamages_ShieldAbsorbsFirst_ThenStructure(
        double shield, double structure, double damages, double expectedShield, double expectedStructure)
    {
        var ship = new TestShip(structure: structure, shield: shield);

        ship.TakeDamages(damages);

        Assert.Equal(expectedShield, ship.CurrentShield);
        Assert.Equal(expectedStructure, ship.CurrentStructure);
    }

    [Fact]
    public void IsDestroyed_WhenTheStructureReachesZero()
    {
        var ship = new TestShip(structure: 5);
        Assert.False(ship.IsDestroyed);

        ship.TakeDamages(5);

        Assert.True(ship.IsDestroyed);
    }

    [Theory]
    [InlineData(4, 2, 3)] // le bouclier est à 1 : +2
    [InlineData(4, 10, 5)] // jamais au-dessus du bouclier maximum
    [InlineData(0, 2, 5)] // bouclier déjà plein : rien ne change
    public void RepairShield_AddsPointsWithoutExceedingTheMaximum(double damages, double repair, double expectedShield)
    {
        var ship = new TestShip(shield: 5);
        ship.TakeDamages(damages);

        ship.RepairShield(repair);

        Assert.Equal(expectedShield, ship.CurrentShield);
    }

    // ---------- Armes ----------

    [Fact]
    public void AddWeapon_AcceptsUpToThreeWeapons_ThenThrows()
    {
        TestShip ship = new TestShip().WithWeapons("Laser", "Hammer", "Torpille");

        Assert.Equal(ship.MaxWeapons, ship.Weapons.Count);
        Assert.Throws<InvalidOperationException>(() => ship.AddWeapon(Armory.Instance.CreateWeapon("Missile")));
    }

    [Fact]
    public void AddWeapon_ThrowsAnArmoryException_ForAWeaponOutsideTheArmory()
    {
        var ship = new TestShip();

        Assert.Throws<ArmoryException>(() => ship.AddWeapon(new Weapon("Sabre laser", 1, 2, EWeaponType.Direct, 1)));
    }

    [Fact]
    public void RemoveWeapon_RemovesOnlyTheExactInstance()
    {
        // Question 6.6 : List.Remove compare avec Equals, donc par référence tant que Weapon ne le redéfinit pas
        TestShip ship = new TestShip().WithWeapons("Laser");
        Weapon sameNameOtherInstance = Armory.Instance.CreateWeapon("Laser");

        ship.RemoveWeapon(sameNameOtherInstance);
        Assert.Single(ship.Weapons);

        ship.RemoveWeapon(ship.Weapons[0]);
        Assert.Empty(ship.Weapons);
    }

    [Fact]
    public void ClearWeapons_RemovesEveryWeapon()
    {
        TestShip ship = new TestShip().WithWeapons("Laser", "Hammer");

        ship.ClearWeapons();

        Assert.Empty(ship.Weapons);
    }

    [Fact]
    public void AverageDamages_IsTheSumOfTheAverageDamagesOfTheWeapons()
    {
        // Laser : (2 + 3) / 2 = 2,5 ; Torpille : (3 + 3) / 2 = 3
        TestShip ship = new TestShip().WithWeapons("Laser", "Torpille");

        Assert.Equal(5.5, ship.AverageDamages);
    }

    [Fact]
    public void ReloadWeapons_DecrementsTheReloadCounterOfEveryWeapon()
    {
        TestShip ship = new TestShip().WithWeapons("Laser", "Missile"); // rechargements de 2 et 4 tours

        ship.ReloadWeapons();

        Assert.Equal(new[] { 1, 3 }, ship.Weapons.Select(weapon => weapon.TimeBeforeReload));
    }

    // ---------- Tirs ----------

    [Fact]
    public void ShootTarget_DealsTheTotalDamagesOfTheReadyWeapons_InASingleCall()
    {
        // Torpille (3) + Missile (4) : armes guidées, donc dégâts sans hasard
        TestShip shooter = new TestShip().WithWeapons("Torpille", "Missile");
        shooter.MakeWeaponsReady();
        var target = new TestShip(structure: 100);

        shooter.ShootTarget(target);

        Assert.Equal(93, target.CurrentStructure);
        Assert.Equal(1, target.TakeDamagesCalls); // un seul appel : une esquive éventuelle ne se joue qu'une fois par tir
    }

    [Fact]
    public void ShootTarget_IgnoresTheWeaponsThatAreStillReloading()
    {
        TestShip shooter = new TestShip().WithWeapons("Torpille", "Missile");
        shooter.MakeWeaponsReady();
        shooter.ShootTarget(new TestShip(structure: 100)); // les deux armes rechargent maintenant
        shooter.ReloadWeapons();
        shooter.ReloadWeapons(); // la Torpille (2 tours) est prête, le Missile (4 tours) pas encore
        var target = new TestShip(structure: 100);

        shooter.ShootTarget(target);

        Assert.Equal(97, target.CurrentStructure);
    }

    [Fact]
    public void ShootTarget_WithoutWeapons_DealsNothing()
    {
        var target = new TestShip(structure: 100);

        new TestShip().ShootTarget(target);

        Assert.Equal(100, target.CurrentStructure);
    }

    [Fact]
    public void BelongsToPlayer_IsFalseByDefault()
    {
        Assert.False(new TestShip().BelongsToPlayer);
    }
}
