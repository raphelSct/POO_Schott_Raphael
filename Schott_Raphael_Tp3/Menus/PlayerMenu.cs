using Models;

namespace Menus;

/// <summary>Gestion des joueurs : création, suppression, choix du joueur courant.</summary>
public class PlayerMenu
{
    public const string NoCurrentPlayerMessage = "Aucun joueur courant : choisissez-en un dans le menu des joueurs.";

    private readonly PlayerRoster _roster;
    private readonly Random _random;

    public PlayerMenu(PlayerRoster roster, Random random)
    {
        _roster = roster;
        _random = random;
    }

    public void Show()
    {
        new Menu("Joueurs", _roster.DescribeCurrent)
            .Add("Afficher les joueurs et leurs vaisseaux", ShowPlayers)
            .Add("Créer un joueur", CreatePlayer)
            .Add("Supprimer un joueur", DeletePlayer)
            .Add("Choisir le joueur courant", SelectPlayer)
            .Show();
    }

    private void ShowPlayers()
    {
        if (_roster.Players.Count == 0)
        {
            Console.WriteLine("Aucun joueur.");
            return;
        }

        foreach (Player player in _roster.Players)
        {
            Console.WriteLine();
            Console.WriteLine(player.Equals(_roster.Current) ? $"{player} [joueur courant]" : $"{player}");
            player.BattleShip.ViewShip();
        }
    }

    private void CreatePlayer()
    {
        if (ConsoleInput.ReadText("Prénom (Entrée pour annuler) : ") is not string firstName
            || ConsoleInput.ReadText("Nom : ") is not string lastName
            || ConsoleInput.ReadText("Pseudo : ") is not string alias)
        {
            return;
        }

        var player = new Player(firstName, lastName, alias, _random);
        Console.WriteLine(_roster.Add(player) ? $"Joueur créé : {player}" : $"Le pseudo {alias} est déjà pris.");
    }

    private void DeletePlayer()
    {
        if (!ConsoleInput.TryChoose("Quel joueur supprimer ?", _roster.Players, out var player))
        {
            return;
        }

        _roster.Remove(player);
        Console.WriteLine($"{player} est supprimé.");
        if (_roster.Current == null)
        {
            Console.WriteLine(NoCurrentPlayerMessage);
        }
    }

    private void SelectPlayer()
    {
        if (ConsoleInput.TryChoose("Qui joue ?", _roster.Players, out var player))
        {
            _roster.Select(player);
            Console.WriteLine(_roster.DescribeCurrent());
        }
    }
}
