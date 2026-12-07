namespace Schott_Raphael_Tp3.Tests.Helpers;

/// <summary>Random qui renvoie toujours le même entier : le test choisit le « hasard ».</summary>
internal sealed class FixedRandom : Random
{
    private readonly int _value;

    public FixedRandom(int value)
    {
        _value = value;
    }

    public override int Next(int maxValue)
    {
        return _value;
    }
}
