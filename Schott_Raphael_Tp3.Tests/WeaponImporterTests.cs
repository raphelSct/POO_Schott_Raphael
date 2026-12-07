namespace Schott_Raphael_Tp3.Tests;

/// <summary>Parties 1.a, 1.c.2 et 1.c.3 : validation des mots, lecture du fichier et fabrication des armes.</summary>
[TestClass]
public class WeaponImporterTests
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

    // ---------- Validation ----------

    [TestMethod]
    [DataRow("ab", false)] // trop court
    [DataRow("abc", true)] // longueur minimale exacte
    [DataRow("les", false)] // liste noire
    [DataRow("torpille", true)]
    public void IsValid_RejectsShortAndBlacklistedWords(string word, bool expected)
    {
        Assert.AreEqual(expected, new WeaponImporter().IsValid(word));
    }

    [TestMethod]
    public void IsValid_UsesTheConfiguredMinimumLength()
    {
        var importer = new WeaponImporter(minimumLength: 5);

        Assert.IsFalse(importer.IsValid("abcd"));
        Assert.IsTrue(importer.IsValid("abcde"));
    }

    [TestMethod]
    public void IsValid_UsesTheConfiguredBlacklist_NormalizedLikeTheWordsOfTheFile()
    {
        var importer = new WeaponImporter(blacklist: new[] { "BANANE !" });

        Assert.IsFalse(importer.IsValid("banane"));
        Assert.IsTrue(importer.IsValid("les")); // la liste fournie remplace la liste par défaut
    }

    [TestMethod]
    public void AddToBlacklist_CompletesTheBlacklist()
    {
        var importer = new WeaponImporter();

        importer.AddToBlacklist(new[] { "torpille missile" });

        Assert.IsFalse(importer.IsValid("torpille"));
        Assert.IsFalse(importer.IsValid("missile"));
        Assert.IsFalse(importer.IsValid("les"));
    }

    // ---------- Lecture du fichier ----------

    // [ExpectedException] est demandé par le sujet : on désactive ici l'avertissement qui préfère Assert.ThrowsExactly
#pragma warning disable MSTEST0006
    [TestMethod]
    [ExpectedException(typeof(FileNotFoundException))]
    public void CountWords_MissingFile_ThrowsFileNotFoundException()
    {
        new WeaponImporter().CountWords("fichier_qui_n_existe_pas.txt");
    }
#pragma warning restore MSTEST0006

    [TestMethod]
    public void CountWords_MissingDirectory_AlsoThrowsFileNotFoundException()
    {
        string path = Path.Combine("dossier_inexistant", "fichier.txt");

        Assert.ThrowsExactly<FileNotFoundException>(() => new WeaponImporter().CountWords(path));
    }

    [TestMethod]
    public void CountWords_CountsTheNormalizedValidWords()
    {
        using var file = new TemporaryFile("Laser, LASER ! Le laser.\nCanon ; canon et ab.");

        Dictionary<string, int> frequencies = new WeaponImporter().CountWords(file.Path);

        Assert.AreEqual(2, frequencies.Count);
        Assert.AreEqual(3, frequencies["laser"]);
        Assert.AreEqual(2, frequencies["canon"]);
    }

    // ---------- Fabrication des armes ----------

    [TestMethod]
    public void CreateWeapon_DerivesDamagesAndReloadTimeFromTheWordAndItsFrequency()
    {
        // 1 = Guided dans l'enum : pas de doublement du rechargement
        var importer = new WeaponImporter(random: new FixedRandom(1));

        Weapon weapon = importer.CreateWeapon("canon", 3);

        Assert.AreEqual("canon", weapon.Name);
        Assert.AreEqual(3, weapon.MinDamage); // 3 occurrences
        Assert.AreEqual(8, weapon.MaxDamage); // + 5 lettres
        Assert.AreEqual(2, weapon.ReloadTime); // 1 + 5 / 5
    }

    [TestMethod]
    public void CreateWeapon_CapsTheMinimumDamage()
    {
        Weapon weapon = new WeaponImporter().CreateWeapon("canon", 500);

        Assert.AreEqual(20, weapon.MinDamage);
        Assert.AreEqual(25, weapon.MaxDamage);
    }

    [TestMethod]
    [DataRow(0, EWeaponType.Direct)]
    [DataRow(1, EWeaponType.Guided)]
    [DataRow(2, EWeaponType.Explosive)]
    public void CreateWeapon_DrawsTheTypeAtRandom(int drawnIndex, EWeaponType expectedType)
    {
        var importer = new WeaponImporter(random: new FixedRandom(drawnIndex));

        Assert.AreEqual(expectedType, importer.CreateWeapon("canon", 1).Type);
    }

    // ---------- Import dans l'armurerie ----------

    [TestMethod]
    public void Import_AddsOneWeaponPerWord_WithoutDuplicates()
    {
        using var file = new TemporaryFile("canon canon torpille");
        var importer = new WeaponImporter();

        Assert.AreEqual(2, importer.Import(file.Path));
        Assert.AreEqual(0, importer.Import(file.Path)); // un nom déjà présent ne crée pas de doublon
        Assert.AreEqual(2, Armory.Instance.Weapons.Count);
    }

    [TestMethod]
    public void Import_IgnoresANameAlreadyInTheArmory_WhateverItsCase()
    {
        Armory.Instance.AddWeapon(new Weapon("Laser", 2, 3, EWeaponType.Direct, 2));
        using var file = new TemporaryFile("LASER canon");

        int added = new WeaponImporter().Import(file.Path);

        Assert.AreEqual(1, added);
        Assert.AreEqual(2, Armory.Instance.Weapons.Count);
    }
}
