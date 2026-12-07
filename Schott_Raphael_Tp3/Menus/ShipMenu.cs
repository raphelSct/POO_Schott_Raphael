using Models;
using Models.SpaceShips;
using SpaceInvadersArmory;

namespace Menus;

/// <summary>Gestion du vaisseau du joueur courant : ajout et suppression d'armes.</summary>
public class ShipMenu
{
    private readonly PlayerRoster _roster;
    private readonly Random _random;

    public ShipMenu(PlayerRoster roster, Random random)
    {
        _roster = roster;
        _random = random;
    }

    public void Show()
    {
        if (_roster.Current is not Player player)
        {
            Console.WriteLine(PlayerMenu.NoCurrentPlayerMessage);
            return;
        }

        Spaceship ship = player.BattleShip;
        new Menu($"Vaisseau de {player.Alias}", () => $"Armes : {ship.Weapons.Count}/{ship.MaxWeapons}")
            .Add("Afficher le vaisseau", ship.ViewShip)
            .Add("Ajouter une arme", () => AddWeapon(ship))
            .Add("Supprimer une arme", () => RemoveWeapon(ship))
            .Show();
    }

    private void AddWeapon(Spaceship ship)
    {
        if (!ConsoleInput.TryChoose("Quelle arme de l'armurerie ?", Armory.Instance.Weapons, out var model))
        {
            return;
        }

        try
        {
            // Une copie : le vaisseau a son propre compteur de rechargement
            ship.AddWeapon(Armory.Instance.CreateWeapon(model.Name, _random));
            Console.WriteLine($"{model.Name} est installée sur {ship.Name}.");
        }
        catch (InvalidOperationException exception)
        {
            Console.WriteLine(exception.Message);
        }
    }

    private static void RemoveWeapon(Spaceship ship)
    {
        if (ConsoleInput.TryChoose("Quelle arme retirer ?", ship.Weapons, out var weapon))
        {
            ship.RemoveWeapon(weapon);
            Console.WriteLine($"{weapon.Name} est retirée de {ship.Name}.");
        }
    }
}
