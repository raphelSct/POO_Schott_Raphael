namespace Schott_Raphael_Tp2.Tests;

public class F18Tests
{
    // Chaque lettre d'une disposition est un vaisseau de l'ordre de jeu : F = F-18, P = vaisseau du joueur, D = Dart
    [Theory]
    [InlineData("FPD", true)] // F-18 en position 0, joueur en 1 : au contact
    [InlineData("DPF", true)] // F-18 en position 2, joueur en 1 : au contact
    [InlineData("FP", true)]
    [InlineData("PF", true)]
    [InlineData("DFP", true)]
    [InlineData("DDPF", true)]
    [InlineData("FDP", false)] // un vaisseau entre les deux : pas de contact
    [InlineData("PDF", false)]
    [InlineData("FDDP", false)]
    public void UseAbility_ExplodesOnlyWhenNextToThePlayer(string layout, bool shouldExplode)
    {
        (List<Spaceship> order, F18 f18, Spaceship player) = BuildPlayOrder(layout);

        f18.UseAbility(order);

        Assert.Equal(shouldExplode, f18.IsDestroyed);
        Assert.Equal(shouldExplode ? 5 : 15, player.CurrentShield); // 10 points de dégâts absorbés par le bouclier de 15
    }

    [Fact]
    public void UseAbility_ExplosionHitsTheShieldFirst_ThenTheStructure()
    {
        (List<Spaceship> order, F18 f18, Spaceship player) = BuildPlayOrder("FP");
        player.TakeDamages(15); // plus de bouclier : l'explosion touche directement la structure (10)

        f18.UseAbility(order);

        Assert.Equal(0, player.CurrentStructure);
        Assert.True(player.IsDestroyed);
    }

    [Fact]
    public void UseAbility_WithoutThePlayerInTheList_DoesNothing()
    {
        var f18 = new F18();

        f18.UseAbility(new List<Spaceship> { f18, new Dart() });

        Assert.False(f18.IsDestroyed);
    }

    [Fact]
    public void UseAbility_WhenAlreadyDestroyed_DoesNothing()
    {
        (List<Spaceship> order, F18 f18, Spaceship player) = BuildPlayOrder("FP");
        f18.TakeDamages(100);

        f18.UseAbility(order);

        Assert.Equal(15, player.CurrentShield);
    }

    [Fact]
    public void ShootTarget_DealsNothing_BecauseTheF18HasNoWeapon()
    {
        var target = new TestShip(structure: 100);

        new F18().ShootTarget(target);

        Assert.Equal(100, target.CurrentStructure);
    }

    private static (List<Spaceship> Order, F18 F18, Spaceship Player) BuildPlayOrder(string layout)
    {
        var order = new List<Spaceship>();
        foreach (char letter in layout)
        {
            order.Add(letter switch
            {
                'F' => new F18(),
                'P' => new ViperMKII(),
                'D' => new Dart(),
                _ => throw new ArgumentException($"Lettre inconnue : {letter}")
            });
        }

        return (order, order.OfType<F18>().Single(), order.Single(ship => ship.BelongsToPlayer));
    }
}
