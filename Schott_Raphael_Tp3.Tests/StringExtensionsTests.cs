using System.Globalization;

namespace Schott_Raphael_Tp3.Tests;

/// <summary>Partie 1.c.1 : la normalisation des mots.</summary>
[TestClass]
public class StringExtensionsTests
{
    [TestMethod]
    public void Normalize_SentenceWithCapitalsAndPunctuation_GivesLowercaseWords()
    {
        string normalized = "Bonjour, le Monde ! (Vraiment ?)".Normalize(CultureInfo.InvariantCulture);

        CollectionAssert.AreEqual(new[] { "bonjour", "le", "monde", "vraiment" }, normalized.Split(' '));
    }

    [TestMethod]
    [DataRow("L'Arme", "l arme")] // l'article élidé ne se colle pas au mot
    [DataRow("L’ÉPÉE « n°42 »", "l épée n 42")] // apostrophe typographique, accents et chiffres conservés
    [DataRow("un\r\n\tdeux ! trois", "un deux trois")] // retours à la ligne et espaces insécables
    [DataRow("?!... — €", "")]
    public void Normalize_RemovesPunctuationAndExtraSpaces(string text, string expected)
    {
        Assert.AreEqual(expected, text.Normalize(CultureInfo.InvariantCulture));
    }
}
