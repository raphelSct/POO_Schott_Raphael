namespace Menus;

/// <summary>Menu numéroté réutilisable : chaque entrée associe un libellé à l'action (méthode ou lambda) qu'il déclenche.</summary>
public class Menu
{
    private readonly List<(string Label, Action Action)> _entries = new List<(string, Action)>();
    private readonly string _title;
    private readonly Func<string>? _status;
    private readonly string _exitLabel;

    /// <param name="status">Ligne d'information recalculée à chaque affichage (joueur courant, nombre d'armes…).</param>
    public Menu(string title, Func<string>? status = null, string exitLabel = "Retour")
    {
        _title = title;
        _status = status;
        _exitLabel = exitLabel;
    }

    public Menu Add(string label, Action action)
    {
        _entries.Add((label, action));
        return this;
    }

    /// <summary>Affiche le menu jusqu'à ce que l'utilisateur choisisse 0.</summary>
    public void Show()
    {
        while (true)
        {
            Display();

            string? line = ConsoleInput.ReadLine("Votre choix : ");
            if (line == null)
            {
                return; // fin de l'entrée : on quitte au lieu de boucler sans fin
            }

            if (!int.TryParse(line, out int choice) || choice < 0 || choice > _entries.Count)
            {
                Console.WriteLine($"Choix invalide : tapez un nombre entre 0 et {_entries.Count}.");
            }
            else if (choice == 0)
            {
                return;
            }
            else
            {
                _entries[choice - 1].Action();
            }
        }
    }

    private void Display()
    {
        Console.WriteLine();
        Console.WriteLine($"=== {_title} ===");
        if (_status != null)
        {
            Console.WriteLine(_status());
        }
        for (int i = 0; i < _entries.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_entries[i].Label}");
        }
        Console.WriteLine($"0. {_exitLabel}");
    }
}
