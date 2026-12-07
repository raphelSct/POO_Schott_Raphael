using System.Globalization;
using Extends;

namespace SpaceInvadersArmory;

/// <summary>Fabrique des armes à partir des mots d'un fichier texte et les range dans l'armurerie.</summary>
public class WeaponImporter
{
    public const int DefaultMinimumLength = 3;

    // Mots très fréquents en français, sans intérêt pour une arme
    public static readonly IReadOnlyList<string> DefaultBlacklist = new[]
    {
        "le", "la", "les", "de", "des", "du", "un", "une", "et", "ou", "où", "mais", "donc", "car", "ni",
        "que", "qui", "quoi", "dont", "ce", "cet", "cette", "ces", "son", "sa", "ses", "leur", "leurs",
        "je", "tu", "il", "elle", "nous", "vous", "ils", "elles", "on", "se", "au", "aux",
        "à", "en", "dans", "par", "pour", "sur", "avec", "sans", "sous",
        "est", "sont", "être", "été", "avoir", "ont", "ne", "pas", "plus", "tout", "tous", "très", "comme"
    };

    // Plafond des dégâts minimums : sans lui, un mot répété 500 fois dans un long texte donnerait une arme absurde
    private const int MaxMinimumDamage = 20;

    // Un tour de rechargement de plus toutes les 5 lettres
    private const int LettersPerReloadTurn = 5;

    private readonly HashSet<string> _blacklist = new HashSet<string>();
    private readonly Random _random;

    // Paramètres de validation, configurables (au constructeur ou ensuite)
    public int MinimumLength { get; set; }
    public IReadOnlyCollection<string> Blacklist => _blacklist;

    public WeaponImporter(int minimumLength = DefaultMinimumLength, IEnumerable<string>? blacklist = null, Random? random = null)
    {
        MinimumLength = minimumLength;
        _random = random ?? Random.Shared;
        AddToBlacklist(blacklist ?? DefaultBlacklist);
    }

    /// <summary>Ajoute des mots à la liste noire, normalisés comme les mots lus dans le fichier.</summary>
    public void AddToBlacklist(IEnumerable<string> words)
    {
        foreach (string word in words.SelectMany(SplitIntoWords))
        {
            _blacklist.Add(word);
        }
    }

    /// <summary>Un mot (déjà normalisé) est retenu s'il est assez long et absent de la liste noire.</summary>
    public bool IsValid(string word)
    {
        return word.Length >= MinimumLength && !_blacklist.Contains(word);
    }

    /// <summary>Compte les occurrences des mots valides d'un fichier.</summary>
    /// <exception cref="FileNotFoundException">Le fichier n'existe pas.</exception>
    public Dictionary<string, int> CountWords(string path)
    {
        // Vérification explicite : si c'est le dossier qui manque, File.ReadAllText lèverait une autre exception
        if (!File.Exists(path))
        {
            throw new FileNotFoundException($"Fichier introuvable : {path}", path);
        }

        var frequencies = new Dictionary<string, int>();
        foreach (string word in SplitIntoWords(File.ReadAllText(path)).Where(IsValid))
        {
            frequencies.TryGetValue(word, out int count); // count vaut 0 si le mot est nouveau
            frequencies[word] = count + 1;
        }
        return frequencies;
    }

    /// <summary>Fabrique l'arme correspondant à un mot, qui lui donne son nom.</summary>
    // Formule :
    //  - dégâts minimums = nombre d'occurrences du mot, plafonné à 20 (plus un mot revient, plus l'arme est costaude) ;
    //  - dégâts maximums = dégâts minimums + longueur du mot ;
    //  - rechargement = 1 tour, plus 1 tour par tranche de 5 lettres : un mot long fait une arme lourde ;
    //  - type = tiré au hasard.
    public Weapon CreateWeapon(string word, int frequency)
    {
        double minDamage = Math.Min(frequency, MaxMinimumDamage);
        double maxDamage = minDamage + word.Length;
        int reloadTime = 1 + word.Length / LettersPerReloadTurn;

        EWeaponType[] types = Enum.GetValues<EWeaponType>();
        EWeaponType type = types[_random.Next(types.Length)];

        return new Weapon(word, minDamage, maxDamage, type, reloadTime);
    }

    /// <summary>
    /// Ajoute à l'armurerie une arme par mot du fichier et renvoie le nombre d'armes ajoutées
    /// (un nom déjà présent dans l'armurerie ne crée pas de doublon).
    /// </summary>
    /// <exception cref="FileNotFoundException">Le fichier n'existe pas.</exception>
    public int Import(string path)
    {
        int addedWeapons = 0;
        foreach ((string word, int frequency) in CountWords(path))
        {
            if (Armory.Instance.AddWeapon(CreateWeapon(word, frequency)))
            {
                addedWeapons++;
            }
        }
        return addedWeapons;
    }

    // La normalisation précède tout traitement ; les mots sont ensuite séparés par un seul espace
    private static string[] SplitIntoWords(string text)
    {
        return text.Normalize(CultureInfo.InvariantCulture).Split(' ', StringSplitOptions.RemoveEmptyEntries);
    }
}
