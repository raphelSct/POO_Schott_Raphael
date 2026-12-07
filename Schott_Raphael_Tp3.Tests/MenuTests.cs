using System.Reflection;

namespace Schott_Raphael_Tp3.Tests;

/// <summary>
/// Partie 2 : les menus pilotés comme le ferait un utilisateur. Menu principal : 1 joueurs, 2 vaisseau,
/// 3 armurerie, 4 lancer une partie, 0 quitter.
/// </summary>
[TestClass]
public class MenuTests
{
    [TestInitialize]
    public void RestoreTheArmory()
    {
        Armory.Instance.Reset();
    }

    [TestCleanup]
    public void RestoreTheArmoryAfterwards()
    {
        Armory.Instance.Reset();
    }

    // ---------- Saisies invalides (partie 2.7) ----------

    [TestMethod]
    [Timeout(10000)]
    public void InvalidChoices_NeverCrashTheProgram()
    {
        string output = Type("banane", "99", "-1", "", "3,5", "99999999999999999999", "0");

        StringAssert.Contains(output, "Choix invalide");
    }

    [TestMethod]
    [Timeout(10000)]
    [DataRow]
    [DataRow("1", "2")] // en pleine création d'un joueur
    [DataRow("3", "6", "1")] // en pleine modification d'une arme
    [DataRow("2", "2")] // en pleine installation d'une arme
    public void ClosingTheInput_AlwaysEndsTheProgram(params string[] typedLines)
    {
        Type(typedLines); // le test échoue par dépassement du délai si un menu boucle sans fin
    }

    // ---------- Joueurs et vaisseau ----------

    [TestMethod]
    public void PlayerMenu_CreatesAndSelectsAPlayer()
    {
        string output = Type("1", "2", "luke", "SKYWALKER", "Luke", "4", "4", "0", "0");

        StringAssert.Contains(output, "Joueur courant : Luke (Luke Skywalker)");
    }

    [TestMethod]
    public void PlayerMenu_RefusesATakenAlias()
    {
        string output = Type("1", "2", "a", "b", "Neo", "0", "0");

        StringAssert.Contains(output, "Le pseudo Neo est déjà pris.");
    }

    [TestMethod]
    public void DeletingTheCurrentPlayer_ThenStartingAGame_AsksToChooseOne()
    {
        string output = Type("1", "3", "1", "0", "4", "2", "0");

        StringAssert.Contains(output, "Joueur courant : aucun");
        StringAssert.Contains(output, "Aucun joueur courant");
        Assert.IsFalse(output.Contains("=== Tour 1 ==="));
    }

    [TestMethod]
    public void ShipMenu_AFourthWeapon_ShowsTheError()
    {
        string output = Type("2", "2", "1", "0", "0");

        StringAssert.Contains(output, "ne peut pas porter plus de 3 armes");
    }

    [TestMethod]
    public void ShipMenu_AShipWithoutWeapons_CannotStartAGame()
    {
        string output = Type("2", "3", "1", "3", "1", "3", "1", "0", "4", "0");

        StringAssert.Contains(output, "n'a aucune arme");
        Assert.IsFalse(output.Contains("=== Tour 1 ==="));
    }

    [TestMethod]
    public void StartingAGame_PlaysItToTheEnd_ThenComesBackToTheMenu()
    {
        string output = Type("4", "4", "0");

        // Deux parties de suite : le vaisseau est remis à neuf entre les deux
        Assert.AreEqual(2, output.Split("=== Tour 1 ===").Length - 1);
    }

    // ---------- Armurerie ----------

    [TestMethod]
    public void ArmoryMenu_ShowsBothRankings()
    {
        string output = Type("3", "2", "0", "0");

        StringAssert.Contains(output, "=== Plus gros dommages moyens ===");
        StringAssert.Contains(output, "=== Dommages minimums les plus hauts ===");
    }

    [TestMethod]
    public void ArmoryMenu_AMissingFile_ShowsAMessage()
    {
        string output = Type("3", "3", "fichier_qui_n_existe_pas.txt", "0", "0");

        StringAssert.Contains(output, "Fichier introuvable : fichier_qui_n_existe_pas.txt");
    }

    [TestMethod]
    public void ArmoryMenu_ImportsAFile_EvenIfThePathIsBetweenQuotes()
    {
        using var file = new TemporaryFile("canon torpille plasma");

        string output = Type("3", "3", $"\"{file.Path}\"", "0", "0");

        StringAssert.Contains(output, "2 arme(s) importée(s)"); // « torpille » existe déjà
    }

    [TestMethod]
    public void ArmoryMenu_AddWeapon_AsksAgainAfterEveryInvalidValue()
    {
        Type("3", "5", "Banane",
            "banane", "1", // type
            "banane", "-5", "NaN", "2", // dégâts minimums
            "1", "6,5", // dégâts maximums (jamais sous le minimum)
            "999999", "2", // rechargement
            "0", "0");

        Weapon weapon = Armory.Instance.Weapons.Single(armoryWeapon => armoryWeapon.Name == "Banane");
        Assert.AreEqual(2, weapon.MinDamage);
        Assert.AreEqual(6.5, weapon.MaxDamage);
        Assert.AreEqual(2, weapon.ReloadTime);
    }

    [TestMethod]
    public void ArmoryMenu_ModifyingAnExplosiveWeapon_AndKeepingItsValues_ChangesNothing()
    {
        string before = Armory.Instance.Weapons[1].ToString()!; // Hammer, explosive

        Type("3", "6", "2", "", "", "", "", "", "0", "0");

        Assert.AreEqual(before, Armory.Instance.Weapons[1].ToString());
    }

    [TestMethod]
    public void ArmoryMenu_RemovingARequiredWeapon_ShowsTheError()
    {
        string output = Type("3", "7", "1", "0", "0");

        StringAssert.Contains(output, "elle ne peut pas être supprimée");
    }

    // ---------- Arguments du programme (partie 2.6) ----------

    [TestMethod]
    public void Main_ImportsTheFilesPassedAsArguments()
    {
        using var file = new TemporaryFile("plasma");
        MethodInfo main = typeof(SpaceInvaders).GetMethod("Main", BindingFlags.NonPublic | BindingFlags.Static)!;
        string[] arguments = { file.Path, "fichier_qui_n_existe_pas.txt" };

        string output = ConsoleSession.Run(() => main.Invoke(null, new object[] { arguments }), "0");

        StringAssert.Contains(output, "1 arme(s) importée(s)");
        StringAssert.Contains(output, "Fichier introuvable");
        Assert.IsTrue(Armory.Instance.Contains("plasma"));
    }

    // Lance le programme et tape les lignes données
    private static string Type(params string[] typedLines)
    {
        return ConsoleSession.Run(() => new SpaceInvaders(new Random(42)).Run(), typedLines);
    }
}
