namespace Fundortzettel.Logik;

/// <summary>Merkt sich, welcher Sammlungsordner zuletzt offen war.</summary>
public static class Programmeinstellungen {
    /// <summary>Ablageort; die Tests stellen ihn um, damit sie die Einstellung des Nutzers nicht anfassen.</summary>
    public static string Datei { get; set; } = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Fundortzettel", "ordner.txt");

    /// <summary>Zwischenspeicher des Kartenfensters; auch ihn stellen die Tests um.</summary>
    public static string Kartenspeicher { get; set; } = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Fundortzettel", "Karte");

    /// <summary>Liefert den zuletzt benutzten Ordner oder null.</summary>
    public static string? LeseOrdner() => File.Exists(Datei) ? File.ReadAllText(Datei).Trim() : null;

    /// <summary>Merkt den Ordner für den nächsten Start.</summary>
    public static void SchreibeOrdner(string ordner) {
        Directory.CreateDirectory(Path.GetDirectoryName(Datei)!);
        File.WriteAllText(Datei, ordner);
    }
}
