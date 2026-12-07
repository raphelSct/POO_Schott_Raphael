namespace Schott_Raphael_Tp3.Tests;

/// <summary>Partie 3.3 : la méthode d'extension générique Top, testée ici sur des chaînes.</summary>
[TestClass]
public class EnumerableExtensionsTests
{
    private static readonly string[] Words = { "bb", "a", "dddd", "cc", "eee" };

    [TestMethod]
    public void Top_ReturnsTheHighestValuesFirst_KeepingTheOriginalOrderOnTies()
    {
        string[] top = Words.Top(word => word.Length, 4).ToArray();

        CollectionAssert.AreEqual(new[] { "dddd", "eee", "bb", "cc" }, top);
    }

    [TestMethod]
    [DataRow(0, 0)]
    [DataRow(2, 2)]
    [DataRow(50, 5)] // jamais plus que ce que contient la source
    public void Top_ReturnsAtMostNElements(int n, int expectedCount)
    {
        Assert.AreEqual(expectedCount, Words.Top(word => word.Length, n).Count());
    }
}
