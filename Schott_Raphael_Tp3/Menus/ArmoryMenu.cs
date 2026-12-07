using SpaceInvadersArmory;

namespace Menus;

/// <summary>Menu de l'armurerie : classements, import depuis un fichier, ajout, modification et suppression d'armes.</summary>
public class ArmoryMenu
{
    // Bornes des saisies : elles empêchent les valeurs absurdes (négatives, ou débordant une fois doublées)
    private const double MaxDamageInput = 1000;
    private const int MaxReloadInput = 100;

    private readonly WeaponImporter _importer;

    public ArmoryMenu(WeaponImporter importer)
    {
        _importer = importer;
    }

    public void Show()
    {
        new Menu("Armurerie", () => $"{Armory.Instance.Weapons.Count} armes")
            .Add("Afficher l'armurerie", Armory.Instance.ViewArmory)
            .Add("Afficher les 5 meilleures armes", ShowTopWeapons)
            .Add("Importer des armes depuis un fichier", AskAndImportFile)
            .Add("Régler l'import (longueur minimale, mots ignorés)", ConfigureImport)
            .Add("Ajouter une arme", AddWeapon)
            .Add("Modifier une arme", ModifyWeapon)
            .Add("Supprimer une arme", RemoveWeapon)
            .Show();
    }

    /// <summary>Importe un fichier et annonce le résultat : un fichier illisible donne un message, pas un plantage.</summary>
    public void ImportFile(string path)
    {
        try
        {
            int addedWeapons = _importer.Import(path);
            Console.WriteLine($"{addedWeapons} arme(s) importée(s) depuis {path}.");
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine($"Fichier introuvable : {path}");
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            // Fichier verrouillé par un autre programme, droits insuffisants…
            Console.WriteLine($"Impossible de lire {path} : {exception.Message}");
        }
    }

    private void AskAndImportFile()
    {
        if (ConsoleInput.ReadText("Chemin du fichier (Entrée pour annuler) : ") is string path)
        {
            // Un fichier glissé dans la console arrive entouré de guillemets
            ImportFile(path.Trim('"'));
        }
    }

    private void ConfigureImport()
    {
        Console.WriteLine($"Longueur minimale actuelle : {_importer.MinimumLength} ; {_importer.Blacklist.Count} mots ignorés.");

        if (ConsoleInput.ReadInt("Nouvelle longueur minimale (Entrée pour garder) : ", 1, 50) is int length)
        {
            _importer.MinimumLength = length;
        }
        if (ConsoleInput.ReadText("Mots à ignorer en plus, séparés par des espaces (Entrée pour aucun) : ") is string words)
        {
            _importer.AddToBlacklist(new[] { words });
        }
    }

    private static void ShowTopWeapons()
    {
        ShowRanking("Plus gros dommages moyens", Armory.Instance.GetTopAverageDamageWeapons());
        ShowRanking("Dommages minimums les plus hauts", Armory.Instance.GetTopMinDamageWeapons());
    }

    private static void ShowRanking(string title, IReadOnlyList<Weapon> weapons)
    {
        Console.WriteLine($"=== {title} ===");
        for (int i = 0; i < weapons.Count; i++)
        {
            Console.WriteLine($"  {i + 1}. {weapons[i]}");
        }
    }

    private static void AddWeapon()
    {
        if (ConsoleInput.ReadText("Nom de la nouvelle arme (Entrée pour annuler) : ") is not string name)
        {
            return;
        }
        if (Armory.Instance.Contains(name))
        {
            Console.WriteLine($"Une arme nommée {name} existe déjà.");
            return;
        }
        if (!ConsoleInput.TryChoose("Type :", Enum.GetValues<EWeaponType>(), out var type))
        {
            return;
        }
        if (ConsoleInput.ReadDouble("Dégâts minimums : ", 0, MaxDamageInput) is not double minDamage
            || ConsoleInput.ReadDouble("Dégâts maximums : ", minDamage, MaxDamageInput) is not double maxDamage
            || ConsoleInput.ReadInt("Rechargement en tours (doublé pour une arme explosive) : ", 0, MaxReloadInput) is not int reloadTime)
        {
            return;
        }

        Armory.Instance.AddWeapon(new Weapon(name, minDamage, maxDamage, type, reloadTime));
        Console.WriteLine($"{name} est ajoutée à l'armurerie.");
    }

    // Les propriétés d'une arme ne sont pas modifiables (contrat IWeapon) : on la remplace par une nouvelle instance
    private static void ModifyWeapon()
    {
        if (!ConsoleInput.TryChoose("Quelle arme modifier ?", Armory.Instance.Weapons, out var current))
        {
            return;
        }

        Console.WriteLine("Entrée seule pour conserver la valeur actuelle.");
        string name = ConsoleInput.ReadText($"Nom [{current.Name}] : ") ?? current.Name;
        bool isNewType = ConsoleInput.TryChoose($"Type [{current.Type}] :", Enum.GetValues<EWeaponType>(), out var chosenType,
            "Numéro (Entrée pour conserver) : ");
        EWeaponType type = isNewType ? chosenType : current.Type;
        double minDamage = ConsoleInput.ReadDouble($"Dégâts minimums [{current.MinDamage}] : ", 0, MaxDamageInput)
            ?? current.MinDamage;
        double maxDamage = ConsoleInput.ReadDouble($"Dégâts maximums [{current.MaxDamage}] : ", minDamage, MaxDamageInput)
            ?? Math.Max(minDamage, current.MaxDamage);
        int reloadTime = ConsoleInput.ReadInt($"Rechargement de base [{current.BaseReloadTime}] : ", 0, MaxReloadInput)
            ?? current.BaseReloadTime;

        try
        {
            Armory.Instance.ReplaceWeapon(current, new Weapon(name, minDamage, maxDamage, type, reloadTime));
            Console.WriteLine($"{name} est modifiée.");
        }
        catch (ArmoryException exception)
        {
            Console.WriteLine(exception.Message);
        }
    }

    private static void RemoveWeapon()
    {
        if (!ConsoleInput.TryChoose("Quelle arme supprimer ?", Armory.Instance.Weapons, out var weapon))
        {
            return;
        }

        try
        {
            Armory.Instance.RemoveWeapon(weapon);
            Console.WriteLine($"{weapon.Name} est supprimée de l'armurerie.");
        }
        catch (ArmoryException exception)
        {
            Console.WriteLine(exception.Message);
        }
    }
}
