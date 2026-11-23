namespace Schott_Raphael_Tp2.Tests;

public class TardisTests
{
    // Les vaisseaux A, B, C, D sont des TestShip dont le nom est une seule lettre : l'ordre de jeu se lit comme un mot
    [Theory]
    [InlineData(0, 0, "BACD")] // A tiré, nouvelle position tirée 0 : on saute l'ancienne position, A passe en 1
    [InlineData(0, 2, "BCDA")]
    [InlineData(2, 0, "CABD")] // C tiré et placé en tête
    [InlineData(2, 2, "ABDC")] // la position tirée (2) est l'ancienne : C passe en 3
    [InlineData(3, 1, "ADBC")]
    public void UseAbility_MovesTheDrawnShipToTheDrawnPosition(int drawnShip, int drawnPosition, string expectedOrder)
    {
        List<Spaceship> order = CreateShips("ABCD");
        var tardis = new Tardis(new ScriptedRandom(new[] { drawnShip, drawnPosition }));

        tardis.UseAbility(order);

        Assert.Equal(expectedOrder, ReadOrder(order));
    }

    [Fact]
    public void UseAbility_AlwaysMovesTheShipToADifferentPosition_AndKeepsTheOthersInOrder()
    {
        // Toutes les combinaisons de tirages possibles, pour des listes de 2 à 5 vaisseaux
        for (int count = 2; count <= 5; count++)
        {
            for (int oldPosition = 0; oldPosition < count; oldPosition++)
            {
                for (int drawnPosition = 0; drawnPosition < count - 1; drawnPosition++)
                {
                    List<Spaceship> order = CreateShips("ABCDE"[..count]);
                    Spaceship movedShip = order[oldPosition];
                    List<Spaceship> others = order.Where(ship => ship != movedShip).ToList();

                    new Tardis(new ScriptedRandom(new[] { oldPosition, drawnPosition })).UseAbility(order);

                    Assert.Equal(count, order.Count);
                    Assert.NotEqual(oldPosition, order.IndexOf(movedShip));
                    Assert.Equal(others, order.Where(ship => ship != movedShip));
                }
            }
        }
    }

    [Fact]
    public void UseAbility_CanMoveThePlayerShip()
    {
        Spaceship player = new ViperMKII();
        var order = new List<Spaceship> { new TestShip("A"), player, new TestShip("C") };
        // Le joueur (position 1) est tiré ; la nouvelle position tirée (1) saute l'ancienne et devient 2
        var tardis = new Tardis(new ScriptedRandom(new[] { 1, 1 }));

        tardis.UseAbility(order);

        Assert.Equal(2, order.IndexOf(player));
    }

    [Fact]
    public void UseAbility_WithFewerThanTwoShips_DoesNothing()
    {
        // Aucun tirage prévu : la liste est trop courte pour qu'on y déplace quoi que ce soit
        var tardis = new Tardis(new ScriptedRandom());
        var order = new List<Spaceship> { tardis };

        tardis.UseAbility(order);

        Assert.Equal(new[] { tardis }, order);
    }

    [Fact]
    public void UseAbility_WhenDestroyed_DoesNothing()
    {
        var tardis = new Tardis(new ScriptedRandom());
        tardis.TakeDamages(10);
        List<Spaceship> order = CreateShips("ABC");

        tardis.UseAbility(order);

        Assert.Equal("ABC", ReadOrder(order));
    }

    [Fact]
    public void UseAbility_CanSurpriseAnF18_ByMovingAShipNextToThePlayer()
    {
        // Ordre de jeu T F D P : le F-18 (position 1) n'est pas à côté du joueur (position 3)
        var tardis = new Tardis(new ScriptedRandom(new[] { 2, 0 })); // le Dart passe en tête
        var f18 = new F18();
        Spaceship player = new ViperMKII();
        var order = new List<Spaceship> { tardis, f18, new Dart(), player };

        tardis.UseAbility(order); // ordre : D T F P, le F-18 est maintenant au contact du joueur
        f18.UseAbility(order);

        Assert.True(f18.IsDestroyed);
        Assert.Equal(5, player.CurrentShield);
    }

    private static List<Spaceship> CreateShips(string names)
    {
        return names.Select(name => (Spaceship)new TestShip(name.ToString())).ToList();
    }

    private static string ReadOrder(List<Spaceship> order)
    {
        return string.Concat(order.Select(ship => ship.Name));
    }
}
