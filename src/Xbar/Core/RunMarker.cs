using System.IO;

namespace Xbar.Core;

/// <summary>
/// Temoin d'execution : un fichier rafraichi regulierement et supprime a la fermeture normale.
/// Un processus tue de l'exterieur ne peut rien journaliser ; retrouver ce fichier au lancement
/// suivant revele l'arret anormal, et sa date en donne l'heure approximative.
/// </summary>
public static class RunMarker
{
    public static readonly TimeSpan RefreshInterval = TimeSpan.FromMinutes(5);

    private static string FilePath => Path.Combine(AppPaths.LogsDirectory, "xbar-running.marker");

    /// <summary>Derniere activite d'une instance qui ne s'est pas fermee normalement, sinon null.</summary>
    public static DateTime? FindUncleanExit()
    {
        try { return File.Exists(FilePath) ? File.GetLastWriteTime(FilePath) : null; }
        catch { return null; }
    }

    public static void Refresh()
    {
        try { File.WriteAllText(FilePath, string.Empty); }
        catch { /* comme le journal, le temoin ne doit jamais faire echouer l'application */ }
    }

    public static void Clear()
    {
        try { File.Delete(FilePath); }
        catch { }
    }
}
