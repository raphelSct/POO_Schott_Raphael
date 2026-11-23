namespace Schott_Raphael_Tp2.Tests.Helpers;

/// <summary>
/// Random dont les tirages sont écrits à l'avance : un test choisit exactement ce que « le hasard » renvoie.
/// Un tirage non prévu (ou hors des bornes demandées) fait échouer le test, ce qui détecte aussi
/// les appels au hasard inutiles (par exemple une arme guidée qui tirerait au sort).
/// </summary>
public class ScriptedRandom : Random
{
    private readonly Queue<int> _integers;
    private readonly Queue<double> _doubles;

    public ScriptedRandom(IEnumerable<int>? integers = null, IEnumerable<double>? doubles = null)
    {
        _integers = new Queue<int>(integers ?? Array.Empty<int>());
        _doubles = new Queue<double>(doubles ?? Array.Empty<double>());
    }

    /// <summary>Nombre de tirages prévus mais pas encore utilisés.</summary>
    public int RemainingDraws => _integers.Count + _doubles.Count;

    public override int Next(int maxValue)
    {
        if (_integers.Count == 0)
        {
            throw new InvalidOperationException($"Next({maxValue}) appelé alors qu'aucun tirage entier n'est prévu.");
        }

        int value = _integers.Dequeue();
        if (value < 0 || value >= maxValue)
        {
            throw new InvalidOperationException($"Le tirage prévu {value} est hors de l'intervalle [0 ; {maxValue}[.");
        }
        return value;
    }

    public override double NextDouble()
    {
        if (_doubles.Count == 0)
        {
            throw new InvalidOperationException("NextDouble() appelé alors qu'aucun tirage décimal n'est prévu.");
        }
        return _doubles.Dequeue();
    }
}
