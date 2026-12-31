namespace Fundortzettel.Logik;

/// <summary>Merkt sich, welcher Sammlungsordner zuletzt offen war.</summary>
public static class Programmeinstellungen {
    private static string Datei => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Fundortzettel", "ordner.txt");

    /// <summary>Liefert den zuletzt benutzten Ordner oder null.</summary>
    public static string? LeseOrdner() => File.Exists(Datei) ? File.ReadAllText(Datei).Trim() : null;

    /// <summary>Merkt den Ordner für den nächsten Start.</summary>
    public static void SchreibeOrdner(string ordner) {
        Directory.CreateDirectory(Path.GetDirectoryName(Datei)!);
        File.WriteAllText(Datei, ordner);
    }
}
