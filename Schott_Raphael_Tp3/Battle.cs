using Models.SpaceShips;

namespace Schott_Raphael_Tp3;

/// <summary>Une partie : le vaisseau du joueur courant contre un ennemi de chaque type (boucle de jeu du TP2).</summary>
public class Battle
{
    // Points de bouclier qu'un vaisseau regagne au maximum au début de chaque tour
    private const double ShieldRepairPerRound = 2;

    // Garde-fou : avec des armes trop faibles face au bouclier qui se répare, la partie ne finirait jamais
    private const int MaxRounds = 100;

    private readonly Spaceship _playerShip;
    private readonly List<Spaceship> _enemies;

    // Source de hasard de toute la partie : avec une graine fixe (new Random(42)), elle se rejoue à l'identique
    private readonly Random _random;
    private int _roundNumber;

    // La partie continue tant que le joueur est en vie et qu'il reste au moins un ennemi
    private bool IsRunning => !_playerShip.IsDestroyed && _enemies.Any(enemy => !enemy.IsDestroyed);

    public Battle(Spaceship playerShip, Random? random = null)
    {
        _playerShip = playerShip;
        _random = random ?? Random.Shared;
        _enemies = new List<Spaceship>
        {
            new Dart(_random),
            new BWings(_random),
            new Rocinante(_random),
            new F18(),
            new Tardis(_random)
        };
    }

    /// <summary>Joue la partie : présentation, puis un tour après l'autre jusqu'à la victoire ou la défaite.</summary>
    public EBattleResult Run()
    {
        // Le vaisseau garde les dégâts de la partie précédente : on le remet à neuf
        _playerShip.Restore();
        ShowSetup();

        while (IsRunning && _roundNumber < MaxRounds)
        {
            PlayRound();
        }

        return ShowResult();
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
            if (_playerShip.IsDestroyed)
            {
                break;
            }

            // Un vaisseau détruit pendant le tour ne joue plus
            if (ship.IsDestroyed)
            {
                continue;
            }

            if (ship == _playerShip)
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
        playOrder.Insert(_random.Next(playOrder.Count + 1), _playerShip);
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

        Attack(_playerShip, targets[_random.Next(targets.Count)]);
    }

    /// <summary>Un ennemi tire sur le vaisseau du joueur.</summary>
    private void EnemyTurn(Spaceship enemy)
    {
        // Un vaisseau sans arme (le F-18, le Tardis) ne tire pas
        if (enemy.Weapons.Count == 0)
        {
            return;
        }

        Attack(enemy, _playerShip);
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
        Console.WriteLine("=== Vaisseau du joueur ===");
        _playerShip.ViewShip();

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
        Console.WriteLine($"    {DescribeState(_playerShip)}");
        foreach (Spaceship enemy in _enemies.Where(enemy => !enemy.IsDestroyed))
        {
            Console.WriteLine($"    {DescribeState(enemy)}");
        }
        Console.WriteLine();
    }

    private EBattleResult ShowResult()
    {
        if (_playerShip.IsDestroyed)
        {
            Console.WriteLine($"Défaite : {_playerShip.Name} est détruit au tour {_roundNumber}.");
            return EBattleResult.Defeat;
        }

        if (_enemies.All(enemy => enemy.IsDestroyed))
        {
            Console.WriteLine($"Victoire : tous les ennemis sont détruits au tour {_roundNumber} !");
            return EBattleResult.Victory;
        }

        Console.WriteLine($"Match nul : aucun vainqueur après {MaxRounds} tours.");
        return EBattleResult.Draw;
    }

    private string DescribePlayOrder(List<Spaceship> playOrder)
    {
        return string.Join(", ", playOrder.Select((ship, position) =>
            $"{position}:{ship.Name}{(ship == _playerShip ? " (joueur)" : "")}"));
    }

    private static string DescribeState(Spaceship ship)
    {
        return $"{ship.Name} : structure {ship.CurrentStructure:F1}/{ship.MaxStructure}, bouclier {ship.CurrentShield:F1}/{ship.MaxShield}";
    }
}
