namespace Schott_Raphael_Tp2.Tests;

public class PlayerTests
{
    [Theory]
    [InlineData("tHOMAS", "anderson", "Thomas Anderson")]
    [InlineData("EMMET", "brown", "Emmet Brown")]
    [InlineData("ellen", "RiPlEy", "Ellen Ripley")]
    public void Name_FormatsFirstAndLastNames(string firstName, string lastName, string expectedName)
    {
        var player = new Player(firstName, lastName, "Alias");

        Assert.Equal(expectedName, player.Name);
    }

    [Fact]
    public void ToString_ShowsTheAliasThenTheNameBetweenParentheses()
    {
        var player = new Player("thomas", "ANDERSON", "Neo");

        Assert.Equal("Neo (Thomas Anderson)", player.ToString());
    }

    [Fact]
    public void Equals_ComparesTheAliasOnly()
    {
        var neo = new Player("Thomas", "Anderson", "Neo");
        var anotherNeo = new Player("Keanu", "Reeves", "Neo");
        var trinity = new Player("Thomas", "Anderson", "Trinity");

        Assert.True(neo.Equals(anotherNeo));
        Assert.False(neo.Equals(trinity));
    }

    [Fact]
    public void Equals_IsFalseForNullAndForOtherTypes()
    {
        var neo = new Player("Thomas", "Anderson", "Neo");

        Assert.False(neo.Equals(null));
        Assert.False(neo.Equals("Neo"));
    }

    [Fact]
    public void GetHashCode_IsTheSameForEqualPlayers()
    {
        var neo = new Player("Thomas", "Anderson", "Neo");
        var anotherNeo = new Player("Keanu", "Reeves", "Neo");

        Assert.Equal(neo.GetHashCode(), anotherNeo.GetHashCode());
    }

    [Fact]
    public void BattleShip_IsAViperMKIIThatBelongsToThePlayer()
    {
        var player = new Player("Thomas", "Anderson", "Neo");

        Assert.IsType<ViperMKII>(player.BattleShip);
        Assert.True(player.BattleShip.BelongsToPlayer);
    }

    [Fact]
    public void EmptyNames_DoNotThrow()
    {
        var exception = Record.Exception(() => new Player("", "", "Anonyme"));

        Assert.Null(exception);
    }
}
