namespace Extends;

public static class EnumerableExtensions
{
    /// <summary>Renvoie les n éléments ayant la plus grande valeur du critère, du plus grand au plus petit.</summary>
    // À valeur égale, l'ordre d'origine est conservé (OrderByDescending est un tri stable).
    public static IEnumerable<T> Top<T>(this IEnumerable<T> source, Func<T, double> critere, int n)
    {
        return source.OrderByDescending(critere).Take(n);
    }
}
