using System.Text.RegularExpressions;
using Fundortzettel.Modelle;

namespace Fundortzettel.Logik;

/// <summary>Kleine Helfer für Texte, Mineralzeilen und Nummern.</summary>
public static partial class Text {

    [GeneratedRegex(@"\d+")]
    private static partial Regex Ziffern();

    /// <summary>Sortierschlüssel, mit dem MM-9 vor MM-10 steht.</summary>
    public static string GetSortierschluessel(string nr) => Ziffern().Replace(Klein(nr), z => z.Value.PadLeft(12, '0'));

    [GeneratedRegex(@"\s+")]
    private static partial Regex Leerraum();

    // Kommas innerhalb von Klammern trennen nicht
    [GeneratedRegex(@"[,;\n](?![^(]*\))")]
    private static partial Regex Trenner();

    [GeneratedRegex(@"^(.*?)(\d+)(\D*)$")]
    private static partial Regex Nummernmuster();

    /// <summary>Kleinschreibung ohne überflüssige Leerzeichen, für Vergleiche.</summary>
    public static string Klein(string? text) => Leerraum().Replace((text ?? "").Trim(), " ").ToLowerInvariant();

    /// <summary>Zerlegt „Calcit, Fluorit?, Quarz“; ein Fragezeichen markiert eine unsichere Bestimmung.</summary>
    public static List<MineralAngabe> LeseMinerale(string text) {
        var ergebnis = new List<MineralAngabe>();

        foreach (var teil in Trenner().Split(text)) {
            var name = Leerraum().Replace(teil.Replace("?", ""), " ").Trim();

            if (name == "" || ergebnis.Any(m => Klein(m.Name) == Klein(name))) {
                continue;
            }

            ergebnis.Add(new MineralAngabe { Name = name, Unsicher = teil.Contains('?') });
        }

        return ergebnis;
    }

    /// <summary>Gegenstück zu LeseMinerale.</summary>
    public static string SchreibeMinerale(IEnumerable<MineralAngabe> minerale) => string.Join(", ", minerale.Select(m => m.Name + (m.Unsicher ? "?" : "")));

    /// <summary>Zerlegt eine Aufzählung mit Kommas.</summary>
    public static List<string> LeseListe(string text) => text.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();

    /// <summary>Nächste freie Nummer nach dem Muster der letzten: MM-0099 wird zu MM-0100.</summary>
    public static string GetNaechsteNummer(string letzte, IEnumerable<string> vergeben) {
        var belegt = vergeben.Select(Klein).ToHashSet();
        var muster = Nummernmuster().Match(letzte == "" ? "MM-0000" : letzte);

        // Ohne Ziffern oder mit einer unsinnig langen Zahl neu beginnen
        if (!muster.Success || !long.TryParse(muster.Groups[2].Value, out var zahl) || zahl == long.MaxValue) {
            return GetNaechsteNummer(muster.Success ? "" : letzte + "-0", belegt);
        }

        string nummer;

        do {
            zahl++;
            nummer = muster.Groups[1].Value + zahl.ToString().PadLeft(muster.Groups[2].Length, '0') + muster.Groups[3].Value;
        } while (belegt.Contains(Klein(nummer)));

        return nummer;
    }
}
