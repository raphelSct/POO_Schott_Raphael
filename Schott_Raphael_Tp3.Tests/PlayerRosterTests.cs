namespace Schott_Raphael_Tp3.Tests;

/// <summary>Partie 2.2 et question 2.8 : les joueurs et le joueur courant.</summary>
[TestClass]
public class PlayerRosterTests
{
    private readonly PlayerRoster _roster = new PlayerRoster();

    // Chaque joueur reçoit un ViperMKII, équipé avec les armes de l'armurerie
    [TestInitialize]
    public void RestoreTheArmory()
    {
        Armory.Instance.Reset();
    }

    [TestMethod]
    public void Add_TheFirstPlayerBecomesTheCurrentOne()
    {
        Player neo = Create("Neo");

        _roster.Add(neo);
        _roster.Add(Create("Doc"));

        Assert.AreSame(neo, _roster.Current);
    }

    [TestMethod]
    public void Add_RefusesAnAliasAlreadyTaken()
    {
        _roster.Add(Create("Neo"));

        Assert.IsFalse(_roster.Add(Create("Neo")));
        Assert.AreEqual(1, _roster.Players.Count);
    }

    [TestMethod]
    public void Remove_TheCurrentPlayer_LeavesNoCurrentPlayer()
    {
        Player neo = Create("Neo");
        _roster.Add(neo);
        _roster.Add(Create("Doc"));

        _roster.Remove(neo);

        Assert.IsNull(_roster.Current);
        Assert.AreEqual(1, _roster.Players.Count);
    }

    [TestMethod]
    public void Remove_AnotherPlayer_KeepsTheCurrentOne()
    {
        Player neo = Create("Neo");
        Player doc = Create("Doc");
        _roster.Add(neo);
        _roster.Add(doc);

        _roster.Remove(doc);

        Assert.AreSame(neo, _roster.Current);
    }

    [TestMethod]
    public void Select_ChangesTheCurrentPlayer()
    {
        Player doc = Create("Doc");
        _roster.Add(Create("Neo"));
        _roster.Add(doc);

        _roster.Select(doc);

        Assert.AreSame(doc, _roster.Current);
    }

    private static Player Create(string alias)
    {
        return new Player("prénom", "nom", alias);
    }
}
