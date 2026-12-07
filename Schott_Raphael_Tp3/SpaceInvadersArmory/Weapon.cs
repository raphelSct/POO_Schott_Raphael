namespace SpaceInvadersArmory;

public class Weapon : IWeapon
{
    // Source de hasard des tirs : injectable (par exemple un Random à graine fixe) pour pouvoir tester les tirs
    private readonly Random _random;

    public string Name { get; }
    public EWeaponType Type { get; }
    public double MinDamage { get; }
    public double MaxDamage { get; }
    public double AverageDamage => (MinDamage + MaxDamage) / 2;
    public int ReloadTime { get; }
    public int TimeBeforeReload { get; private set; }
    public bool IsReady => TimeBeforeReload == 0;

    // Temps de rechargement avant doublement : c'est lui qu'il faut redonner au constructeur pour recréer
    // la même arme, sinon une arme explosive serait doublée deux fois
    public int BaseReloadTime => Type == EWeaponType.Explosive ? ReloadTime / 2 : ReloadTime;

    public Weapon(string name, double minDamage, double maxDamage, EWeaponType type, int reloadTime, Random? random = null)
    {
        Name = name;
        MinDamage = minDamage;
        MaxDamage = maxDamage;
        Type = type;
        // Une arme explosive met deux fois plus de temps à recharger
        ReloadTime = type == EWeaponType.Explosive ? reloadTime * 2 : reloadTime;
        TimeBeforeReload = ReloadTime;
        _random = random ?? Random.Shared;
    }

    /// <summary>
    /// Constructeur de copie : crée une arme neuve à partir d'un modèle, avec la même source de hasard.
    /// Chaque vaisseau reçoit ainsi ses propres armes, avec son propre compteur de rechargement.
    /// </summary>
    public Weapon(Weapon model) : this(model, model._random)
    {
    }

    /// <summary>Constructeur de copie avec une source de hasard imposée (par exemple un Random à graine fixe).</summary>
    public Weapon(Weapon model, Random random)
    {
        Name = model.Name;
        MinDamage = model.MinDamage;
        MaxDamage = model.MaxDamage;
        Type = model.Type;
        // On reprend le temps de rechargement tel quel : il est déjà doublé pour une arme explosive
        ReloadTime = model.ReloadTime;
        TimeBeforeReload = ReloadTime;
        _random = random;
    }

    public void DecrementReload()
    {
        if (TimeBeforeReload > 0)
        {
            TimeBeforeReload--;
        }
    }

    public double Shoot()
    {
        if (!IsReady)
        {
            return 0;
        }
        TimeBeforeReload = ReloadTime;

        switch (Type)
        {
            case EWeaponType.Direct:
                // 1 chance sur 10 de rater : Next(10) renvoie un entier de 0 à 9
                return _random.Next(10) == 0 ? 0 : RandomDamage();

            case EWeaponType.Explosive:
                // 1 chance sur 4 de rater, dégâts doublés sinon
                return _random.Next(4) == 0 ? 0 : RandomDamage() * 2;

            case EWeaponType.Guided:
                // Touche toujours, mais avec les dégâts minimums
                return MinDamage;

            default:
                return RandomDamage();
        }
    }

    public override string ToString()
    {
        return $"{Name} ({Type}) : {MinDamage} à {MaxDamage} dégâts, recharge {ReloadTime} tour(s)";
    }

    private double RandomDamage()
    {
        return MinDamage + _random.NextDouble() * (MaxDamage - MinDamage);
    }
}
