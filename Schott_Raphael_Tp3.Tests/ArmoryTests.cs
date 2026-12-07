namespace Schott_Raphael_Tp3.Tests;

/// <summary>Parties 1.b, 1.c.4 et 3 : singleton, meilleures armes, ajout, remplacement et suppression.</summary>
[TestClass]
public class ArmoryTests
{
    // L'armurerie est un singleton partagé entre les tests : on la vide avant chacun
    [TestInitialize]
    public void EmptyTheArmory()
    {
        Armory.Instance.Clear();
    }

    // Et on la remet en état pour les autres classes de tests, qui ont besoin des armes de départ
    [TestCleanup]
    public void RestoreTheArmory()
    {
        Armory.Instance.Reset();
    }

    [TestMethod]
    public void Instance_IsUnique_AndTheClassHasNoPublicConstructor()
    {
        Assert.AreSame(Armory.Instance, Armory.Instance);
        Assert.AreEqual(0, typeof(Armory).GetConstructors().Length);
    }

    // ---------- Les 5 meilleures armes ----------

    [TestMethod]
    public void GetTopAverageDamageWeapons_ReturnsFiveWeapons_FromTheHighestAverage()
    {
        AddSevenWeapons();

        IReadOnlyList<Weapon> top = Armory.Instance.GetTopAverageDamageWeapons();

        // Moyennes : a = 15, b = 12, d = 7, e = 5, c = 3 (f = 2 et g = 1 sont exclues)
        CollectionAssert.AreEqual(new[] { "a", "b", "d", "e", "c" }, Names(top));
    }

    [TestMethod]
    public void GetTopMinDamageWeapons_ReturnsFiveWeapons_FromTheHighestMinimum()
    {
        AddSevenWeapons();

        IReadOnlyList<Weapon> top = Armory.Instance.GetTopMinDamageWeapons();

        // Minimums : a = 10, d = 6, e = 4, c = 3, f = 2 (b, minimum 0, est exclue malgré sa moyenne)
        CollectionAssert.AreEqual(new[] { "a", "d", "e", "c", "f" }, Names(top));
    }

    [TestMethod]
    public void GetTopWeapons_WithFewerThanFiveWeapons_ReturnsThemAll()
    {
        Add("a", 1, 2);
        Add("b", 3, 4);

        Assert.AreEqual(2, Armory.Instance.GetTopAverageDamageWeapons().Count);
        Assert.AreEqual(2, Armory.Instance.GetTopMinDamageWeapons().Count);
    }

    [TestMethod]
    public void GetTopWeapons_WithAnEmptyArmory_ReturnsNothing()
    {
        Assert.AreEqual(0, Armory.Instance.GetTopAverageDamageWeapons().Count);
    }

    // ---------- Ajout, remplacement, suppression ----------

    [TestMethod]
    public void AddWeapon_RefusesANameAlreadyPresent()
    {
        Add("Canon", 1, 2);

        Assert.IsFalse(Armory.Instance.AddWeapon(new Weapon("canon", 5, 6, EWeaponType.Direct, 1)));
        Assert.AreEqual(1, Armory.Instance.Weapons.Count);
    }

    [TestMethod]
    public void Reset_RestoresTheStartingWeapons()
    {
        Armory.Instance.Reset();

        Assert.AreEqual(9, Armory.Instance.Weapons.Count);
    }

    [TestMethod]
    public void RemoveWeapon_RemovesAnOrdinaryWeapon()
    {
        Add("canon", 1, 2);

        Armory.Instance.RemoveWeapon(Armory.Instance.Weapons[0]);

        Assert.AreEqual(0, Armory.Instance.Weapons.Count);
    }

    [TestMethod]
    public void RemoveWeapon_RefusesAWeaponThatEquipsShips()
    {
        Armory.Instance.Reset();

        Assert.ThrowsExactly<ArmoryException>(() => Armory.Instance.RemoveWeapon(Find("Laser")));
        Assert.IsTrue(Armory.Instance.Contains("Laser"));
    }

    [TestMethod]
    public void ReplaceWeapon_PutsTheNewInstanceAtTheSamePlace()
    {
        Add("a", 1, 2);
        Add("b", 3, 4);
        var replacement = new Weapon("a", 7, 8, EWeaponType.Direct, 1);

        Armory.Instance.ReplaceWeapon(Find("a"), replacement);

        Assert.AreSame(replacement, Armory.Instance.Weapons[0]);
        Assert.AreEqual(2, Armory.Instance.Weapons.Count);
    }

    [TestMethod]
    public void ReplaceWeapon_RefusesToRenameAWeaponThatEquipsShips()
    {
        Armory.Instance.Reset();
        var renamed = new Weapon("Super laser", 2, 3, EWeaponType.Direct, 2);

        Assert.ThrowsExactly<ArmoryException>(() => Armory.Instance.ReplaceWeapon(Find("Laser"), renamed));
    }

    [TestMethod]
    public void ReplaceWeapon_RefusesTheNameOfAnotherWeapon()
    {
        Add("a", 1, 2);
        Add("b", 3, 4);
        var renamed = new Weapon("B", 1, 2, EWeaponType.Direct, 1);

        Assert.ThrowsExactly<ArmoryException>(() => Armory.Instance.ReplaceWeapon(Find("a"), renamed));
    }

    // Question 3.2
    [TestMethod]
    public void RemovingOrReplacingAWeapon_DoesNotChangeTheShipsAlreadyEquipped()
    {
        Armory.Instance.Reset();
        var ship = new ViperMKII();
        ship.RemoveWeapon(ship.Weapons[0]);
        ship.AddWeapon(Armory.Instance.CreateWeapon("Canon Laser"));

        Armory.Instance.ReplaceWeapon(Find("Missile"), new Weapon("Missile", 50, 60, EWeaponType.Guided, 4));
        Armory.Instance.RemoveWeapon(Find("Canon Laser"));

        Assert.AreEqual(4, ship.Weapons.Single(weapon => weapon.Name == "Missile").MinDamage);
        Assert.IsTrue(ship.Weapons.Any(weapon => weapon.Name == "Canon Laser"));
        // Un vaisseau équipé après la modification reçoit, lui, la nouvelle version
        Assert.AreEqual(50, new ViperMKII().Weapons.Single(weapon => weapon.Name == "Missile").MinDamage);
    }

    [TestMethod]
    public void BaseReloadTime_RecreatesTheSameExplosiveWeapon_WithoutDoublingAgain()
    {
        var weapon = new Weapon("Hammer", 1, 8, EWeaponType.Explosive, 2);

        var recreated = new Weapon(weapon.Name, weapon.MinDamage, weapon.MaxDamage, weapon.Type, weapon.BaseReloadTime);

        Assert.AreEqual(4, weapon.ReloadTime);
        Assert.AreEqual(4, recreated.ReloadTime);
    }

    // Sept armes ajoutées dans le désordre, avec des moyennes et des minimums qui ne donnent pas le même classement
    private static void AddSevenWeapons()
    {
        Add("c", 3, 3);
        Add("a", 10, 20);
        Add("g", 1, 1);
        Add("e", 4, 6);
        Add("b", 0, 24);
        Add("d", 6, 8);
        Add("f", 2, 2);
    }

    private static void Add(string name, double minDamage, double maxDamage)
    {
        Armory.Instance.AddWeapon(new Weapon(name, minDamage, maxDamage, EWeaponType.Direct, 1));
    }

    private static Weapon Find(string name)
    {
        return Armory.Instance.Weapons.Single(weapon => weapon.Name == name);
    }

    private static string[] Names(IEnumerable<Weapon> weapons)
    {
        return weapons.Select(weapon => weapon.Name).ToArray();
    }
}
