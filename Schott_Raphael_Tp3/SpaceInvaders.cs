using Menus;
using Models;
using SpaceInvadersArmory;

namespace Schott_Raphael_Tp3;

/// <summary>Le programme : les joueurs, le menu principal et le lancement des parties.</summary>
public class SpaceInvaders
{
    private readonly PlayerRoster _roster = new PlayerRoster();
    private readonly Random _random;
    private readonly PlayerMenu _playerMenu;
    private readonly ShipMenu _shipMenu;
    private readonly ArmoryMenu _armoryMenu;

    public SpaceInvaders(Random? random = null)
    {
        _random = random ?? Random.Shared;
        _playerMenu = new PlayerMenu(_roster, _random);
        _shipMenu = new ShipMenu(_roster, _random);
        _armoryMenu = new ArmoryMenu(new WeaponImporter(random: _random));
        Init();
    }

    private void Init()
    {
        // Le premier joueur inscrit devient le joueur courant
        _roster.Add(new Player("tHOMAS", "anderson", "Neo", _random));
        _roster.Add(new Player("EMMET", "brown", "Doc", _random));
        _roster.Add(new Player("ellen", "RiPlEy", "Ripley", _random));
    }

    static void Main(string[] args)
    {
        var spaceInvaders = new SpaceInvaders();

        // Chaque chemin de fichier passé en argument est importé au démarrage
        foreach (string path in args)
        {
            spaceInvaders._armoryMenu.ImportFile(path);
        }

        spaceInvaders.Run();
    }

    /// <summary>Affiche le menu principal jusqu'à ce que l'utilisateur quitte.</summary>
    public void Run()
    {
        new Menu("SPACE INVADERS", _roster.DescribeCurrent, "Quitter")
            .Add("Gérer les joueurs", _playerMenu.Show)
            .Add("Gérer le vaisseau", _shipMenu.Show)
            .Add("Armurerie", _armoryMenu.Show)
            .Add("Lancer une partie", StartBattle)
            .Show();
    }

    private void StartBattle()
    {
        if (_roster.Current is not Player player)
        {
            Console.WriteLine(PlayerMenu.NoCurrentPlayerMessage);
            return;
        }
        if (player.BattleShip.Weapons.Count == 0)
        {
            Console.WriteLine($"{player.BattleShip.Name} n'a aucune arme : ajoutez-en une dans le menu du vaisseau.");
            return;
        }

        new Battle(player.BattleShip, _random).Run();
    }
}
