using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace Menus;

/// <summary>
/// Toutes les saisies du programme. Aucune ne peut le faire planter : une saisie invalide est signalée et redemandée,
/// et une saisie vide (ou la fin de l'entrée : Ctrl+Z, entrée redirigée) annule.
/// </summary>
public static class ConsoleInput
{
    /// <summary>Lit une ligne ; null si l'entrée est terminée.</summary>
    public static string? ReadLine(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine()?.Trim();
    }

    /// <summary>Lit un texte ; null si l'utilisateur annule.</summary>
    public static string? ReadText(string prompt)
    {
        string? line = ReadLine(prompt);
        return string.IsNullOrEmpty(line) ? null : line;
    }

    /// <summary>Lit un entier compris entre min et max ; null si l'utilisateur annule.</summary>
    public static int? ReadInt(string prompt, int min, int max)
    {
        while (ReadText(prompt) is string text)
        {
            if (int.TryParse(text, out int value) && value >= min && value <= max)
            {
                return value;
            }
            ShowInvalidNumber("un nombre entier", min, max);
        }
        return null;
    }

    /// <summary>Lit un nombre compris entre min et max (virgule ou point) ; null si l'utilisateur annule.</summary>
    public static double? ReadDouble(string prompt, double min, double max)
    {
        while (ReadText(prompt) is string text)
        {
            if (double.TryParse(text.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out double value)
                && value >= min && value <= max)
            {
                return value;
            }
            ShowInvalidNumber("un nombre", min, max);
        }
        return null;
    }

    /// <summary>
    /// Affiche une liste numérotée et lit le choix. Renvoie false si la liste est vide ou si rien n'est choisi.
    /// </summary>
    public static bool TryChoose<T>(string title, IReadOnlyList<T> items, [MaybeNullWhen(false)] out T chosen,
        string prompt = "Numéro (Entrée pour annuler) : ")
    {
        chosen = default;
        if (items.Count == 0)
        {
            Console.WriteLine("Il n'y a rien à choisir.");
            return false;
        }

        Console.WriteLine(title);
        for (int i = 0; i < items.Count; i++)
        {
            Console.WriteLine($"  {i + 1}. {items[i]}");
        }

        if (ReadInt(prompt, 1, items.Count) is not int number)
        {
            return false;
        }
        chosen = items[number - 1];
        return true;
    }

    private static void ShowInvalidNumber(string expected, double min, double max)
    {
        Console.WriteLine($"Saisie invalide : entrez {expected} entre {min} et {max}.");
    }
}
