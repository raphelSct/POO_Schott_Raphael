namespace Schott_Raphael_Tp2.Tests;

/// <summary>Vérifie les caractéristiques de départ de chaque vaisseau (parties 1.a à 1.d, 2.a et 4.1 du sujet).</summary>
public class ShipCharacteristicsTests
{
    [Fact]
    public void Dart_HasTheExpectedCharacteristics()
    {
        AssertShip(new Dart(), "Dart", structure: 10, shield: 3, belongsToPlayer: false, "Laser");
    }

    [Fact]
    public void BWings_HasTheExpectedCharacteristics()
    {
        AssertShip(new BWings(), "B-Wings", structure: 30, shield: 0, belongsToPlayer: false, "Hammer");
    }

    [Fact]
    public void Rocinante_HasTheExpectedCharacteristics()
    {
        AssertShip(new Rocinante(), "Rocinante", structure: 3, shield: 5, belongsToPlayer: false, "Torpille");
    }

    [Fact]
    public void ViperMKII_HasTheExpectedCharacteristics()
    {
        AssertShip(new ViperMKII(), "ViperMKII", structure: 10, shield: 15, belongsToPlayer: true, "Mitrailleuse", "EMG", "Missile");
    }

    [Fact]
    public void F18_HasTheExpectedCharacteristics()
    {
        AssertShip(new F18(), "F-18", structure: 15, shield: 0, belongsToPlayer: false);
    }

    [Fact]
    public void Tardis_HasTheExpectedCharacteristics()
    {
        AssertShip(new Tardis(), "Tardis", structure: 1, shield: 0, belongsToPlayer: false);
    }

    [Fact]
    public void OnlyF18AndTardisHaveASpecialAbility()
    {
        Assert.IsAssignableFrom<IAbility>(new F18());
        Assert.IsAssignableFrom<IAbility>(new Tardis());
        Assert.False(new Dart() is IAbility);
        Assert.False(new BWings() is IAbility);
        Assert.False(new Rocinante() is IAbility);
        Assert.False(new ViperMKII() is IAbility);
    }

    [Fact]
    public void TwoShipsOfTheSameType_DoNotShareTheirWeapons()
    {
        var firstDart = new Dart();
        var secondDart = new Dart();

        firstDart.ReloadWeapons();

        Assert.Equal(1, firstDart.Weapons[0].TimeBeforeReload);
        Assert.Equal(2, secondDart.Weapons[0].TimeBeforeReload);
    }

    private static void AssertShip(
        Spaceship ship, string name, double structure, double shield, bool belongsToPlayer, params string[] weaponNames)
    {
        Assert.Equal(name, ship.Name);
        Assert.Equal(structure, ship.MaxStructure);
        Assert.Equal(structure, ship.CurrentStructure);
        Assert.Equal(shield, ship.MaxShield);
        Assert.Equal(shield, ship.CurrentShield);
        Assert.Equal(belongsToPlayer, ship.BelongsToPlayer);
        Assert.Equal(weaponNames, ship.Weapons.Select(weapon => weapon.Name));
    }
}
