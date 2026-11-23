namespace Schott_Raphael_Tp2.Tests;

public class WeaponTests
{
    // Arme de test : dégâts de 2 à 6, rechargement de 2 tours
    private static Weapon CreateWeapon(EWeaponType type, Random? random = null, int reloadTime = 2)
    {
        return new Weapon("Test", 2, 6, type, reloadTime, random);
    }

    private static void MakeReady(Weapon weapon)
    {
        while (!weapon.IsReady)
        {
            weapon.DecrementReload();
        }
    }

    [Fact]
    public void AverageDamage_IsTheMeanOfMinAndMax()
    {
        Assert.Equal(4, CreateWeapon(EWeaponType.Direct).AverageDamage);
    }

    [Fact]
    public void NewWeapon_StartsReloading()
    {
        Weapon weapon = CreateWeapon(EWeaponType.Direct);

        Assert.False(weapon.IsReady);
        Assert.Equal(weapon.ReloadTime, weapon.TimeBeforeReload);
    }

    [Theory]
    [InlineData(EWeaponType.Direct, 2, 2)]
    [InlineData(EWeaponType.Guided, 3, 3)]
    [InlineData(EWeaponType.Explosive, 2, 4)] // les armes explosives mettent deux fois plus de temps
    public void ReloadTime_IsDoubledOnlyForExplosiveWeapons(EWeaponType type, int baseReloadTime, int expectedReloadTime)
    {
        Weapon weapon = CreateWeapon(type, reloadTime: baseReloadTime);

        Assert.Equal(expectedReloadTime, weapon.ReloadTime);
    }

    [Fact]
    public void DecrementReload_NeverGoesBelowZero()
    {
        Weapon weapon = CreateWeapon(EWeaponType.Direct, reloadTime: 1);

        weapon.DecrementReload();
        weapon.DecrementReload();

        Assert.Equal(0, weapon.TimeBeforeReload);
        Assert.True(weapon.IsReady);
    }

    [Fact]
    public void Shoot_WhileReloading_DealsNothingAndKeepsTheCounter()
    {
        // Aucun tirage prévu : une arme qui recharge ne doit pas tirer au sort
        Weapon weapon = CreateWeapon(EWeaponType.Direct, new ScriptedRandom());

        double damages = weapon.Shoot();

        Assert.Equal(0, damages);
        Assert.Equal(weapon.ReloadTime, weapon.TimeBeforeReload);
    }

    [Fact]
    public void Shoot_WhenReady_RestartsTheReloadCounter()
    {
        Weapon weapon = CreateWeapon(EWeaponType.Guided);
        MakeReady(weapon);

        weapon.Shoot();

        Assert.Equal(weapon.ReloadTime, weapon.TimeBeforeReload);
        Assert.False(weapon.IsReady);
    }

    [Theory]
    [InlineData(0.0, 2)] // plus petit tirage : dégâts minimums
    [InlineData(0.5, 4)]
    [InlineData(1.0, 6)] // plus grand tirage : dégâts maximums
    public void Shoot_DirectWeapon_DealsDamagesBetweenMinAndMax(double drawnDouble, double expectedDamages)
    {
        // Next(10) = 1 : le tir n'est pas raté
        Weapon weapon = CreateWeapon(EWeaponType.Direct, new ScriptedRandom(new[] { 1 }, new[] { drawnDouble }));
        MakeReady(weapon);

        Assert.Equal(expectedDamages, weapon.Shoot());
    }

    [Fact]
    public void Shoot_DirectWeapon_MissesWhenTheDrawIsZero()
    {
        Weapon weapon = CreateWeapon(EWeaponType.Direct, new ScriptedRandom(new[] { 0 }));
        MakeReady(weapon);

        Assert.Equal(0, weapon.Shoot());
    }

    [Fact]
    public void Shoot_ExplosiveWeapon_DoublesTheDamages()
    {
        // Next(4) = 1 : le tir n'est pas raté ; 2 + 0,5 × (6 - 2) = 4, doublé = 8
        Weapon weapon = CreateWeapon(EWeaponType.Explosive, new ScriptedRandom(new[] { 1 }, new[] { 0.5 }));
        MakeReady(weapon);

        Assert.Equal(8, weapon.Shoot());
    }

    [Fact]
    public void Shoot_ExplosiveWeapon_MissesWhenTheDrawIsZero()
    {
        Weapon weapon = CreateWeapon(EWeaponType.Explosive, new ScriptedRandom(new[] { 0 }));
        MakeReady(weapon);

        Assert.Equal(0, weapon.Shoot());
    }

    [Fact]
    public void Shoot_GuidedWeapon_AlwaysDealsTheMinimumWithoutDrawing()
    {
        // Aucun tirage prévu : une arme guidée ne fait appel au hasard ni pour toucher ni pour les dégâts
        Weapon weapon = CreateWeapon(EWeaponType.Guided, new ScriptedRandom());
        MakeReady(weapon);

        Assert.Equal(2, weapon.Shoot());
    }

    [Fact]
    public void Shoot_AMissedShotStillRestartsTheReloadCounter()
    {
        Weapon weapon = CreateWeapon(EWeaponType.Direct, new ScriptedRandom(new[] { 0 }));
        MakeReady(weapon);

        weapon.Shoot();

        Assert.Equal(weapon.ReloadTime, weapon.TimeBeforeReload);
    }

    // ---------- Constructeur de copie ----------

    [Fact]
    public void CopyConstructor_CopiesTheCharacteristics_WithoutDoublingTheReloadTimeAgain()
    {
        var model = new Weapon("Hammer", 1, 8, EWeaponType.Explosive, 2); // rechargement de base 2, doublé : 4

        var copy = new Weapon(model);

        Assert.Equal("Hammer", copy.Name);
        Assert.Equal(EWeaponType.Explosive, copy.Type);
        Assert.Equal(1, copy.MinDamage);
        Assert.Equal(8, copy.MaxDamage);
        Assert.Equal(4, copy.ReloadTime);
    }

    [Fact]
    public void CopyConstructor_CreatesANewWeaponThatStartsReloading_EvenIfTheModelIsReady()
    {
        var model = new Weapon("Laser", 2, 3, EWeaponType.Direct, 2);
        MakeReady(model);

        var copy = new Weapon(model);

        Assert.False(copy.IsReady);
    }

    [Fact]
    public void CopyConstructor_CreatesAWeaponIndependentFromItsModel()
    {
        var model = new Weapon("Laser", 2, 3, EWeaponType.Direct, 2);
        MakeReady(model);
        var copy = new Weapon(model);
        MakeReady(copy);

        copy.Shoot();

        // Tirer avec la copie fait recharger la copie, pas le modèle (ils ne partagent pas le compteur)
        Assert.False(copy.IsReady);
        Assert.True(model.IsReady);
    }

    [Fact]
    public void CopyConstructor_WithARandom_UsesThatRandom()
    {
        var model = new Weapon("Laser", 2, 3, EWeaponType.Direct, 2);
        var random = new ScriptedRandom(new[] { 1 }, new[] { 0.5 });
        var copy = new Weapon(model, random);
        MakeReady(copy);

        Assert.Equal(2.5, copy.Shoot());
        Assert.Equal(0, random.RemainingDraws);
    }

    // ---------- Graine fixe (partie 4.3) ----------

    [Fact]
    public void Shoot_WithTheSameSeed_GivesTheSameShots()
    {
        double[] First() => ShootManyTimes(EWeaponType.Direct, new Random(42), 50);

        Assert.Equal(First(), First());
    }

    [Theory]
    [InlineData(EWeaponType.Direct, 0.10)] // 1 chance sur 10 de rater
    [InlineData(EWeaponType.Explosive, 0.25)] // 1 chance sur 4 de rater
    public void Shoot_MissRate_MatchesTheWeaponType(EWeaponType type, double expectedMissRate)
    {
        const int shots = 10000;

        double[] damages = ShootManyTimes(type, new Random(42), shots);

        double missRate = damages.Count(damage => damage == 0) / (double)shots;
        Assert.InRange(missRate, expectedMissRate - 0.02, expectedMissRate + 0.02);
    }

    // Tire plusieurs fois de suite en attendant à chaque fois que l'arme soit rechargée
    private static double[] ShootManyTimes(EWeaponType type, Random random, int count)
    {
        Weapon weapon = CreateWeapon(type, random);
        var damages = new double[count];
        for (int i = 0; i < count; i++)
        {
            MakeReady(weapon);
            damages[i] = weapon.Shoot();
        }
        return damages;
    }
}
