namespace Schott_Raphael_Tp3.Tests.Helpers;

internal static class ConsoleSession
{
    /// <summary>
    /// Exécute l'action comme si l'utilisateur tapait ces lignes, puis fermait l'entrée.
    /// Renvoie tout ce qui a été affiché.
    /// </summary>
    public static string Run(Action action, params string[] typedLines)
    {
        TextReader originalInput = Console.In;
        TextWriter originalOutput = Console.Out;
        var output = new StringWriter();
        Console.SetIn(new StringReader(string.Concat(typedLines.Select(line => line + "\n"))));
        Console.SetOut(output);
        try
        {
            action();
        }
        finally
        {
            Console.SetIn(originalInput);
            Console.SetOut(originalOutput);
        }
        return output.ToString();
    }
}
