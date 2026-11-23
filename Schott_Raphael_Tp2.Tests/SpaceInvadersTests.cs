using System.Text.RegularExpressions;

namespace Schott_Raphael_Tp2.Tests;

/// <summary>
/// Tests de parties complètes. Grâce au Random à graine fixe, une partie est reproductible :
/// on peut la rejouer et comparer tout ce qu'elle a affiché dans la console.
/// </summary>
public class SpaceInvadersTests
{
    [Fact]
    public void Run_WithTheSameSeed_PlaysTheSameGame()
    {
        Assert.Equal(PlayGame(42), PlayGame(42));
    }

    [Fact]
    public void Run_WithDifferentSeeds_PlaysDifferentGames()
    {
        Assert.NotEqual(PlayGame(1), PlayGame(2));
    }

    [Fact]
    public void Run_WithoutSeed_PlaysAGameToTheEnd()
    {
        string output = Capture(() => new SpaceInvaders().Run());

        AssertEndsWithExactlyOneResult(output);
    }

    [Fact]
    public void Run_ShowsTheSetupBeforeTheFirstRound()
    {
        string output = PlayGame(42);

        int firstRound = output.IndexOf("=== Tour 1 ===", StringComparison.Ordinal);
        Assert.InRange(output.IndexOf("=== Joueurs ===", StringComparison.Ordinal), 0, firstRound);
        Assert.InRange(output.IndexOf("=== Armurerie", StringComparison.Ordinal), 0, firstRound);
        Assert.InRange(output.IndexOf("=== Ennemis ===", StringComparison.Ordinal), 0, firstRound);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(42)]
    [InlineData(1234)]
    public void Run_AlwaysEndsWithAVictoryOrADefeat(int seed)
    {
        AssertEndsWithExactlyOneResult(PlayGame(seed));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(42)]
    [InlineData(1234)]
    public void Run_PlayOrderAlwaysContainsExactlyOnePlayerShip(int seed)
    {
        string output = PlayGame(seed);

        // Lignes « Ordre de jeu : … » et « Ordre de jeu modifié : … » (après le Tardis)
        MatchCollection orderLines = Regex.Matches(output, @"^Ordre de jeu.*$", RegexOptions.Multiline);
        Assert.NotEmpty(orderLines);
        foreach (Match orderLine in orderLines)
        {
            Assert.Single(Regex.Matches(orderLine.Value, @"\(joueur\)"));
        }
    }

    [Fact]
    public void Run_ManyGames_NeverFailAndNeverShowNegativeValues()
    {
        for (int seed = 0; seed < 300; seed++)
        {
            string output = PlayGame(seed);

            AssertEndsWithExactlyOneResult(output);
            Assert.DoesNotMatch(@"(structure|bouclier) -", output);
        }
    }

    [Fact]
    public void Run_NeverUsesTheArmoryWeaponsDirectly()
    {
        PlayGame(42);

        // Les vaisseaux jouent avec des copies : les armes de l'armurerie n'ont jamais tiré
        Assert.All(Armory.Instance.Weapons, weapon => Assert.Equal(weapon.ReloadTime, weapon.TimeBeforeReload));
    }

    private static string PlayGame(int seed)
    {
        return Capture(() => new SpaceInvaders(new Random(seed)).Run());
    }

    // Exécute l'action en capturant tout ce qu'elle écrit dans la console
    private static string Capture(Action action)
    {
        TextWriter originalOutput = Console.Out;
        var capturedOutput = new StringWriter();
        Console.SetOut(capturedOutput);
        try
        {
            action();
        }
        finally
        {
            Console.SetOut(originalOutput);
        }
        return capturedOutput.ToString();
    }

    private static void AssertEndsWithExactlyOneResult(string output)
    {
        int results = Regex.Matches(output, @"^(Victoire|Défaite) :", RegexOptions.Multiline).Count;
        Assert.Equal(1, results);
    }
}
