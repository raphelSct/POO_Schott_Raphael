using SpaceInvadersArmory;

namespace Models.SpaceShips;

public abstract class Spaceship : ISpaceship
{
    private readonly List<Weapon> _weapons = new List<Weapon>();

    public string Name { get; }
    public double MaxStructure { get; }
    public double MaxShield { get; }
    public double CurrentStructure { get; private set; }
    public double CurrentShield { get; private set; }
    public bool IsDestroyed => CurrentStructure <= 0;
    public int MaxWeapons => 3;
    public IReadOnlyList<Weapon> Weapons => _weapons;
    public double AverageDamages => _weapons.Sum(weapon => weapon.AverageDamage);

    // Faux par défaut : seul le vaisseau du joueur (ViperMKII) redéfinit cette propriété
    public virtual bool BelongsToPlayer => false;

    // Source de hasard du vaisseau (armes, esquives, aptitudes) : injectable, par exemple un Random à graine fixe pour les tests
    protected Random RandomGenerator { get; }

    public Spaceship(string name, double maxStructure, double maxShield, Random? random = null)
    {
        Name = name;
        MaxStructure = maxStructure;
        MaxShield = maxShield;
        CurrentStructure = MaxStructure;
        CurrentShield = MaxShield;
        RandomGenerator = random ?? Random.Shared;
    }

    public void AddWeapon(Weapon weapon)
    {
        // ISpaceship.AddWeapon(Weapon) ne peut pas recevoir de paramètre supplémentaire.
        // Il n’y a qu’une armurerie dans le jeu, donc une instance statique unique a du sens.
        // Le constructeur privé garantit qu’aucune autre armurerie ne peut être créée.
        // Contrairement à une propriété publique, l’armurerie ne peut être ni null ni remplacée.

        if (!Armory.Instance.Contains(weapon))
        {
            throw new ArmoryException();
        }
        if (_weapons.Count >= MaxWeapons)
        {
            throw new InvalidOperationException($"Le vaisseau {Name} ne peut pas porter plus de {MaxWeapons} armes.");
        }
        _weapons.Add(weapon);
    }

    // Question 6.6 : List.Remove cherche l'élément à retirer en appelant Equals.
    // Weapon ne redéfinit pas Equals, c'est donc celui d'Object qui compare les références :
    // seule l'instance exacte ajoutée au vaisseau est retrouvée. Une autre instance de Weapon
    // portant le même nom n'est pas considérée comme égale : Remove renvoie false et rien n'est retiré.
    // Pour retirer par nom, il faudrait redéfinir Equals (et GetHashCode) dans Weapon, comme pour Player.

    public void RemoveWeapon(Weapon weapon)
    {
        _weapons.Remove(weapon);
    }

    public void ClearWeapons()
    {
        _weapons.Clear();
    }

    public void ViewWeapons()
    {
        if (_weapons.Count == 0)
        {
            Console.WriteLine("  Aucune arme");
            return;
        }

        foreach (Weapon weapon in _weapons)
        {
            Console.WriteLine($"  - {weapon}");
        }
    }

    public void ViewShip()
    {
        Console.WriteLine($"=== {Name} ===");
        Console.WriteLine($"Structure : {CurrentStructure} / {MaxStructure}");
        Console.WriteLine($"Bouclier  : {CurrentShield} / {MaxShield}");
        Console.WriteLine($"Armes ({_weapons.Count}/{MaxWeapons}) :");
        ViewWeapons();
        Console.WriteLine($"Dégâts moyens : {AverageDamages}");
    }

    /// <summary>
    /// Répartit les dégâts d'un tir : le bouclier absorbe en premier, le reste retombe sur la structure.
    /// Virtuelle : certains vaisseaux (Rocinante) esquivent une partie des tirs.
    /// </summary>
    public virtual void TakeDamages(double damages)
    {
        if (damages <= 0)
        {
            return;
        }

        double absorbedByShield = Math.Min(CurrentShield, damages);
        CurrentShield -= absorbedByShield;
        CurrentStructure = Math.Max(0, CurrentStructure - (damages - absorbedByShield));
    }

    public void RepairShield(double repair)
    {
        if (repair + CurrentShield > MaxShield)
        {
            CurrentShield = MaxShield;
        }
        else
        {
            CurrentShield += repair;
        }
    }

    /// <summary>
    /// Tire sur la cible avec toutes les armes prêtes et lui inflige le total des dégâts en une seule fois.
    /// Virtuelle : Dart, BWings et ViperMKII ont leur propre façon de tirer.
    /// </summary>
    public virtual void ShootTarget(Spaceship target)
    {
        ShootWith(_weapons, target);
    }

    public void ReloadWeapons()
    {
        foreach (Weapon weapon in _weapons)
        {
            weapon.DecrementReload();
        }
    }

    /// <summary>Remet le vaisseau à neuf avant une nouvelle partie, en gardant l'équipement choisi.</summary>
    public void Restore()
    {
        CurrentStructure = MaxStructure;
        CurrentShield = MaxShield;

        // Une copie neuve de chaque arme repart avec son compteur de rechargement initial. On ne repasse pas par
        // AddWeapon : le vaisseau garde ses armes même si elles ont été retirées de l'armurerie entre-temps
        for (int i = 0; i < _weapons.Count; i++)
        {
            _weapons[i] = new Weapon(_weapons[i]);
        }
    }

    /// <summary>
    /// Tire avec les armes données (une arme qui recharge renvoie 0 dégât) et
    /// inflige le total à la cible via un seul appel à TakeDamages.
    /// </summary>
    protected static void ShootWith(IEnumerable<Weapon> weapons, Spaceship target)
    {
        double totalDamages = weapons.Sum(weapon => weapon.Shoot());
        target.TakeDamages(totalDamages);
    }

    /// <summary>
    /// Équipe le vaisseau d'une copie de l'arme de l'armurerie portant ce nom.
    /// Une copie, pas l'instance de l'armurerie : sinon deux vaisseaux partageraient le même compteur de rechargement.
    /// </summary>
    protected void AddArmoryWeapon(string weaponName)
    {
        AddWeapon(Armory.Instance.CreateWeapon(weaponName, RandomGenerator));
    }

    /// <summary>Recharge immédiatement les armes du type donné (pour les vaisseaux qui ignorent leur temps de chargement).</summary>
    protected void ForceReload(EWeaponType weaponType)
    {
        foreach (Weapon weapon in _weapons.Where(weapon => weapon.Type == weaponType))
        {
            while (!weapon.IsReady)
            {
                weapon.DecrementReload();
            }
        }
    }

    /// <summary>Détruit le vaisseau (utilisé par le kamikaze F-18 après son explosion).</summary>
    protected void Destroy()
    {
        CurrentShield = 0;
        CurrentStructure = 0;
    }
}
