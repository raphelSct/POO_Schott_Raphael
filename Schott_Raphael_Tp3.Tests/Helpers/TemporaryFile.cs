namespace Schott_Raphael_Tp3.Tests.Helpers;

/// <summary>Fichier texte créé pour un test et supprimé à la fin du bloc « using ».</summary>
internal sealed class TemporaryFile : IDisposable
{
    public string Path { get; } = System.IO.Path.GetTempFileName();

    public TemporaryFile(string content)
    {
        File.WriteAllText(Path, content);
    }

    public void Dispose()
    {
        File.Delete(Path);
    }
}
