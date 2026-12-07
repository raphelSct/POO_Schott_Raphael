using System.Globalization;
using System.Text.RegularExpressions;

namespace Extends;

public static class StringExtensions
{
    // Ponctuation (\p{P} : . , ! ? ' - « » …) et symboles (\p{S} : € + = © …)
    private const string PunctuationPattern = @"[\p{P}\p{S}]";

    // Toute suite d'espaces, de tabulations et de retours à la ligne
    private const string SpacesPattern = @"\s+";

    /// <summary>
    /// Normalise un texte : minuscules, sans ponctuation, un seul espace entre les mots.
    /// La ponctuation est remplacée par un espace et non effacée : sinon « l'arme » deviendrait « larme ».
    /// </summary>
    // Attention : string possède déjà une méthode d'instance Normalize() (normalisation Unicode), et une méthode d'instance
    // passe toujours avant une méthode d'extension. Sans paramètre, la nôtre ne serait donc jamais appelée : le paramètre
    // culture, utilisé pour la mise en minuscules, lui donne une signature différente.
    public static string Normalize(this string text, CultureInfo culture)
    {
        string withoutPunctuation = Regex.Replace(text, PunctuationPattern, " ");
        return Regex.Replace(withoutPunctuation, SpacesPattern, " ").Trim().ToLower(culture);
    }
}
