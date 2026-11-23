using Models;
using Models.SpaceShips;
using SpaceInvadersArmory;

namespace Schott_Raphael_Tp2;

public class SpaceInvaders
{
    // Points de bouclier qu'un vaisseau regagne au maximum au début de chaque tour
    private const double ShieldRepairPerRound = 2;

    private readonly List<Player> _players = new List<Player>();
    private readonly List<Spaceship> _enemies = new List<Spaceship>();
    private readonly Armory _armory;

    // Source de hasard de toute la partie : avec une graine fixe (new Random(42)), la partie se rejoue à l'identique
    private readonly Random _random;
    private int _roundNumber;

    // Le vaisseau du joueur est celui du premier joueur
    private Spaceship PlayerShip => _players[0].BattleShip;

    // La partie continue tant que le joueur est en vie et qu'il reste au moins un ennemi
    private bool IsGameRunning => !PlayerShip.IsDestroyed && _enemies.Any(enemy => !enemy.IsDestroyed);

    public SpaceInvaders(Random? random = null)
    {
        _random = random ?? Random.Shared;
        _armory = Armory.Instance;
        Init();
    }

    private void Init()
    {
        // Casse volontairement mélangée pour vérifier le formatage de Player
        _players.Add(new Player("tHOMAS", "anderson", "Neo", _random));
        _players.Add(new Player("EMMET", "brown", "Doc", _random));
        _players.Add(new Player("ellen", "RiPlEy", "Ripley", _random));

        // Un ennemi de chaque type
        _enemies.Add(new Dart(_random));
        _enemies.Add(new BWings(_random));
        _enemies.Add(new Rocinante(_random));
        _enemies.Add(new F18());
        _enemies.Add(new Tardis(_random));
    }

    static void Main(string[] args)
    {
        new SpaceInvaders().Run();
    }

    /// <summary>Joue une partie complète : présentation, puis un tour après l'autre jusqu'à la victoire ou la défaite.</summary>
    public void Run()
    {
        ShowSetup();

        while (IsGameRunning)
        {
            PlayRound();
        }

        ShowResult();
    }

    /// <summary>
    /// Joue un tour complet : ordre de jeu, début de tour (recharge, bouclier, aptitudes),
    /// puis chaque vaisseau joue l'un après l'autre.
    /// </summary>
    private void PlayRound()
    {
        _roundNumber++;
        List<Spaceship> playOrder = BuildPlayOrder();
        Console.WriteLine($"=== Tour {_roundNumber} ===");
        string initialOrder = DescribePlayOrder(playOrder);
        Console.WriteLine($"Ordre de jeu : {initialOrder}");

        StartRound(playOrder);

        // Une aptitude (le Tardis) peut avoir modifié l'ordre de jeu : on l'affiche à nouveau dans ce cas
        string finalOrder = DescribePlayOrder(playOrder);
        if (finalOrder != initialOrder)
        {
            Console.WriteLine($"Ordre de jeu modifié : {finalOrder}");
        }

        foreach (Spaceship ship in playOrder)
        {
            // Plus personne ne joue si le joueur est détruit (par exemple par un F-18)
            if (PlayerShip.IsDestroyed)
            {
                break;
            }

            // Un vaisseau détruit pendant le tour ne joue plus
            if (ship.IsDestroyed)
            {
                continue;
            }

            if (ship.BelongsToPlayer)
            {
                PlayerTurn();
            }
            else
            {
                EnemyTurn(ship);
            }
        }

        ShowRoundSummary();
    }

    /// <summary>
    /// Ordre de jeu du tour : les ennemis encore en vie, avec le vaisseau du joueur
    /// inséré à une position tirée au hasard (de 0 jusqu'à la fin de la liste).
    /// </summary>
    private List<Spaceship> BuildPlayOrder()
    {
        List<Spaceship> playOrder = _enemies.Where(enemy => !enemy.IsDestroyed).ToList();
        playOrder.Insert(_random.Next(playOrder.Count + 1), PlayerShip);
        return playOrder;
    }

    /// <summary>
    /// Début de tour : chaque vaisseau recharge ses armes et regagne un peu de bouclier,
    /// puis les aptitudes spéciales sont utilisées avant que le premier vaisseau ne tire.
    /// </summary>
    private static void StartRound(List<Spaceship> playOrder)
    {
        foreach (Spaceship ship in playOrder)
        {
            ship.ReloadWeapons();
            // RepairShield plafonne au bouclier maximum : un vaisseau qui a perdu moins de 2 points regagne ce qui lui manque
            ship.RepairShield(ShieldRepairPerRound);
        }

        // Parcours d'une copie : une aptitude peut modifier l'ordre de jeu
        foreach (Spaceship ship in playOrder.ToList())
        {
            if (ship is IAbility ability && !ship.IsDestroyed)
            {
                ability.UseAbility(playOrder);
            }
        }
    }

    /// <summary>Le joueur tire sur un ennemi non détruit choisi au hasard.</summary>
    private void PlayerTurn()
    {
        List<Spaceship> targets = _enemies.Where(enemy => !enemy.IsDestroyed).ToList();
        if (targets.Count == 0)
        {
            return;
        }

        Attack(PlayerShip, targets[_random.Next(targets.Count)]);
    }

    /// <summary>Un ennemi tire sur le vaisseau du joueur.</summary>
    private void EnemyTurn(Spaceship enemy)
    {
        // Un vaisseau sans arme (le F-18, le Tardis) ne tire pas
        if (enemy.Weapons.Count == 0)
        {
            return;
        }

        Attack(enemy, PlayerShip);
    }

    /// <summary>
    /// Fait tirer l'attaquant sur la cible et affiche le résultat.
    /// Les dégâts affichés sont ceux réellement subis par la cible (bouclier + structure perdus).
    /// </summary>
    private static void Attack(Spaceship attacker, Spaceship target)
    {
        double healthBefore = target.CurrentShield + target.CurrentStructure;
        attacker.ShootTarget(target);
        double damages = healthBefore - target.CurrentShield - target.CurrentStructure;

        string result = damages > 0
            ? $"{damages:F1} dégâts"
            : "aucun dégât (arme en rechargement, tir raté ou esquivé)";
        Console.WriteLine($"  {attacker.Name} tire sur {target.Name} : {result}");

        if (target.IsDestroyed)
        {
            Console.WriteLine($"  >>> {target.Name} est détruit !");
        }
    }

    private void ShowSetup()
    {
        Console.WriteLine("=== Joueurs ===");
        foreach (Player player in _players)
        {
            Console.WriteLine(player);
        }

        Console.WriteLine();
        _armory.ViewArmory();

        Console.WriteLine();
        Console.WriteLine("=== Vaisseau du joueur ===");
        PlayerShip.ViewShip();

        Console.WriteLine();
        Console.WriteLine("=== Ennemis ===");
        foreach (Spaceship enemy in _enemies)
        {
            enemy.ViewShip();
        }

        Console.WriteLine();
    }

    private void ShowRoundSummary()
    {
        Console.WriteLine("  Fin du tour :");
        Console.WriteLine($"    {DescribeState(PlayerShip)}");
        foreach (Spaceship enemy in _enemies.Where(enemy => !enemy.IsDestroyed))
        {
            Console.WriteLine($"    {DescribeState(enemy)}");
        }
        Console.WriteLine();
    }

    private void ShowResult()
    {
        if (PlayerShip.IsDestroyed)
        {
            Console.WriteLine($"Défaite : {PlayerShip.Name} est détruit au tour {_roundNumber}.");
        }
        else
        {
            Console.WriteLine($"Victoire : tous les ennemis sont détruits au tour {_roundNumber} !");
        }
    }

    private static string DescribePlayOrder(List<Spaceship> playOrder)
    {
        return string.Join(", ", playOrder.Select((ship, position) =>
            $"{position}:{ship.Name}{(ship.BelongsToPlayer ? " (joueur)" : "")}"));
    }

    private static string DescribeState(Spaceship ship)
    {
        return $"{ship.Name} : structure {ship.CurrentStructure:F1}/{ship.MaxStructure}, bouclier {ship.CurrentShield:F1}/{ship.MaxShield}";
    }
}
