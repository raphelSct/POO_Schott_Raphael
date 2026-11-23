namespace Schott_Raphael_Tp2.Tests;

// Armory.Instance est partagée par tout le programme : ces tests ne la modifient jamais (pas d'AddWeapon ni de RemoveWeapon).
public class ArmoryTests
{
    [Theory]
    [InlineData("Laser", EWeaponType.Direct, 2, 3, 2)]
    [InlineData("Hammer", EWeaponType.Explosive, 1, 8, 4)] // rechargement de base 2, doublé
    [InlineData("Torpille", EWeaponType.Guided, 3, 3, 2)]
    [InlineData("Mitrailleuse", EWeaponType.Direct, 6, 8, 1)]
    [InlineData("EMG", EWeaponType.Explosive, 1, 7, 4)] // rechargement de base 2, doublé
    [InlineData("Missile", EWeaponType.Guided, 4, 100, 4)]
    public void Instance_ContainsTheWeaponsOfTheSubject(string name, EWeaponType type, double min, double max, int reloadTime)
    {
        Weapon weapon = Assert.Single(Armory.Instance.Weapons, armoryWeapon => armoryWeapon.Name == name);

        Assert.Equal(type, weapon.Type);
        Assert.Equal(min, weapon.MinDamage);
        Assert.Equal(max, weapon.MaxDamage);
        Assert.Equal(reloadTime, weapon.ReloadTime);
    }

    [Fact]
    public void Contains_ComparesWeaponsByName()
    {
        var sameNameOtherStats = new Weapon("Laser", 50, 60, EWeaponType.Guided, 9);
        var unknownWeapon = new Weapon("Sabre laser", 1, 2, EWeaponType.Direct, 1);

        Assert.True(Armory.Instance.Contains(sameNameOtherStats));
        Assert.False(Armory.Instance.Contains(unknownWeapon));
    }

    [Fact]
    public void CreateWeapon_ReturnsANewCopyOfTheModel()
    {
        Weapon model = Armory.Instance.Weapons.First(weapon => weapon.Name == "Missile");

        Weapon copy = Armory.Instance.CreateWeapon("Missile");

        Assert.NotSame(model, copy);
        Assert.Equal(model.ToString(), copy.ToString());
    }

    [Fact]
    public void CreateWeapon_UnknownName_ThrowsAnArmoryException()
    {
        Assert.Throws<ArmoryException>(() => Armory.Instance.CreateWeapon("Inexistante"));
    }

    [Fact]
    public void CreateWeapon_WithARandom_GivesTheCopyThatRandom()
    {
        // Laser (arme Direct) : Next(10) pour savoir si le tir touche, puis NextDouble() pour les dégâts
        var random = new ScriptedRandom(new[] { 1 }, new[] { 0.0 });
        Weapon laser = Armory.Instance.CreateWeapon("Laser", random);
        while (!laser.IsReady)
        {
            laser.DecrementReload();
        }

        Assert.Equal(laser.MinDamage, laser.Shoot());
        Assert.Equal(0, random.RemainingDraws);
    }
}
