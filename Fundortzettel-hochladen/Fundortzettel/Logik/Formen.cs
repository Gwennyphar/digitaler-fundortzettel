namespace Fundortzettel.Logik;

/// <summary>Mitgelieferte Kristallformen und gebräuchliche Wörter für die Ausbildung.</summary>
public static class Formen {
    private static readonly Lazy<Tracht[]> trachten = new(() => Ressourcen.LeseJson<Tracht[]>("trachten.json"));

    public static IReadOnlyList<Tracht> Trachten => trachten.Value;

    public static IReadOnlyList<string> Ausbildungen { get; } = ["nadelig", "haarförmig", "büschelig", "radialstrahlig", "rosettenförmig", "kugelig", "nierig",
        "krustig", "blättrig", "moosig", "Skelettkristall", "Zwilling", "Pseudomorphose", "derb"];

    /// <summary>Findet die Form zum Namen; null bei frei eingetippten Angaben.</summary>
    public static Tracht? Finde(string name) => Trachten.FirstOrDefault(t => Text.Klein(t.Name) == Text.Klein(name));

    /// <summary>Formen, die zum Mineral passen, zuerst; dann solche seines Kristallsystems.</summary>
    public static IEnumerable<Tracht> OrdneNach(Mineralverzeichnis verzeichnis, string hauptmineral) {
        var system = verzeichnis.FindeMineral(hauptmineral)?.System ?? "";
        return Trachten.OrderBy(t => t.Minerale.Any(m => verzeichnis.IstGleichesMineral(m, hauptmineral)) ? 0 : system != "" && system.Contains(t.System) ? 1 : 2);
    }
}
