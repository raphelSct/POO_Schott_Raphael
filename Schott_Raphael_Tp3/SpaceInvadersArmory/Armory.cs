using Extends;

namespace SpaceInvadersArmory;

/// <summary>L'unique armurerie du jeu (singleton). Les noms d'armes y sont uniques, sans tenir compte de la casse.</summary>
public class Armory
{
    private const int TopSize = 5;

    // La « liste minimum » du TP1 : les vaisseaux en sont équipés d'office. On ne peut donc ni les supprimer
    // ni les renommer, sinon plus aucun vaisseau ne pourrait être créé (leurs caractéristiques restent modifiables)
    private static readonly string[] RequiredWeaponNames = { "Laser", "Hammer", "Torpille", "Mitrailleuse", "EMG", "Missile" };

    // Singleton : Lazy<T> ne crée l'armurerie qu'au premier accès à Instance, et une seule fois
    private static readonly Lazy<Armory> LazyInstance = new Lazy<Armory>(() => new Armory());

    private readonly List<Weapon> _weapons = new List<Weapon>();

    public static Armory Instance => LazyInstance.Value;

    public IReadOnlyList<Weapon> Weapons => _weapons;

    // Constructeur privé : la seule armurerie du jeu est Armory.Instance
    private Armory()
    {
        Init();
    }

    private void Init()
    {
        // Liste minimum du sujet (temps de rechargement de base, doublé pour les explosives)
        _weapons.Add(new Weapon("Laser", 2, 3, EWeaponType.Direct, 2));
        _weapons.Add(new Weapon("Hammer", 1, 8, EWeaponType.Explosive, 2));
        _weapons.Add(new Weapon("Torpille", 3, 3, EWeaponType.Guided, 2));
        _weapons.Add(new Weapon("Mitrailleuse", 6, 8, EWeaponType.Direct, 1));
        _weapons.Add(new Weapon("EMG", 1, 7, EWeaponType.Explosive, 2));
        _weapons.Add(new Weapon("Missile", 4, 100, EWeaponType.Guided, 4));

        // Armes supplémentaires
        _weapons.Add(new Weapon("Canon Laser", 5, 20, EWeaponType.Direct, 2));
        _weapons.Add(new Weapon("Bombe à fragmentation", 20, 50, EWeaponType.Explosive, 3));
        _weapons.Add(new Weapon("Guidage thermique", 1, 10, EWeaponType.Guided, 2));
    }

    public void ViewArmory()
    {
        Console.WriteLine($"=== Armurerie ({_weapons.Count} armes) ===");
        foreach (Weapon weapon in _weapons)
        {
            Console.WriteLine($"  - {weapon}");
        }
    }

    /// <summary>Ajoute une arme, sauf si une arme porte déjà ce nom : renvoie alors false (pas de doublon).</summary>
    public bool AddWeapon(Weapon weapon)
    {
        if (Contains(weapon.Name))
        {
            return false;
        }
        _weapons.Add(weapon);
        return true;
    }

    // Question 3.2 : supprimer ou modifier une arme de l'armurerie n'a aucun effet sur les vaisseaux qui en sont équipés.
    // Chaque vaisseau possède sa propre copie (constructeur de copie, TP2) : la liste de l'armurerie et celle du vaisseau
    // contiennent des objets différents. Seuls les vaisseaux équipés ensuite reçoivent la nouvelle version.

    public void RemoveWeapon(Weapon weapon)
    {
        if (!_weapons.Contains(weapon))
        {
            return;
        }
        if (IsRequired(weapon.Name))
        {
            throw new ArmoryException($"{weapon.Name} équipe d'office des vaisseaux : elle ne peut pas être supprimée.");
        }
        _weapons.Remove(weapon);
    }

    /// <summary>Remplace une arme par une nouvelle instance, à la même place (une arme n'est pas modifiable).</summary>
    public void ReplaceWeapon(Weapon oldWeapon, Weapon newWeapon)
    {
        int position = _weapons.IndexOf(oldWeapon);
        if (position < 0)
        {
            throw new ArmoryException($"{oldWeapon.Name} n'est pas dans l'armurerie.");
        }

        if (!HaveSameName(oldWeapon.Name, newWeapon.Name))
        {
            if (IsRequired(oldWeapon.Name))
            {
                throw new ArmoryException($"{oldWeapon.Name} équipe d'office des vaisseaux : elle ne peut pas être renommée.");
            }
            if (Contains(newWeapon.Name))
            {
                throw new ArmoryException($"Une arme nommée {newWeapon.Name} existe déjà.");
            }
        }

        _weapons[position] = newWeapon;
    }

    /// <summary>Vide complètement l'armurerie (les tests s'en servent, puisqu'ils se partagent le singleton).</summary>
    public void Clear()
    {
        _weapons.Clear();
    }

    /// <summary>Remet l'armurerie dans son état de départ.</summary>
    public void Reset()
    {
        Clear();
        Init();
    }

    public bool Contains(Weapon weapon)
    {
        return Contains(weapon.Name);
    }

    public bool Contains(string name)
    {
        return Find(name) != null;
    }

    /// <summary>
    /// Renvoie une copie neuve de l'arme de l'armurerie portant ce nom.
    /// La copie utilise la source de hasard donnée (Random.Shared si aucune).
    /// </summary>
    public Weapon CreateWeapon(string name, Random? random = null)
    {
        Weapon? model = Find(name);
        if (model == null)
        {
            throw new ArmoryException($"Aucune arme nommée \"{name}\" dans l'armurerie.");
        }
        return new Weapon(model, random ?? Random.Shared);
    }

    /// <summary>Les 5 armes aux plus gros dommages moyens.</summary>
    public IReadOnlyList<Weapon> GetTopAverageDamageWeapons()
    {
        return _weapons.Top(weapon => weapon.AverageDamage, TopSize).ToList();
    }

    /// <summary>Les 5 armes aux dommages minimums les plus hauts.</summary>
    public IReadOnlyList<Weapon> GetTopMinDamageWeapons()
    {
        return _weapons.Top(weapon => weapon.MinDamage, TopSize).ToList();
    }

    private Weapon? Find(string name)
    {
        return _weapons.FirstOrDefault(weapon => HaveSameName(weapon.Name, name));
    }

    private static bool IsRequired(string name)
    {
        return RequiredWeaponNames.Any(requiredName => HaveSameName(requiredName, name));
    }

    // Les mots importés d'un fichier sont en minuscules : « laser » et « Laser » désignent la même arme
    private static bool HaveSameName(string first, string second)
    {
        return string.Equals(first, second, StringComparison.OrdinalIgnoreCase);
    }
}
