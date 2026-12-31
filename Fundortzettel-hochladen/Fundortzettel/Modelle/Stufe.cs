using System.Text.Json;
using System.Text.Json.Serialization;

namespace Fundortzettel.Modelle;

/// <summary>Ein Eintrag der Sammlung: eine Stufe oder mehrere gleiche Stücke.</summary>
public class Stufe {
    public string Id { get; set; } = "";
    public string Nr { get; set; } = "";
    public List<MineralAngabe> Minerale { get; set; } = [];
    public string Fundort { get; set; } = "";
    public List<string> Tracht { get; set; } = [];
    public string Bestimmung { get; set; } = "";
    public string Herkunft { get; set; } = "";
    public string Von { get; set; } = "";
    public string Preis { get; set; } = "";
    public string Datum { get; set; } = "";
    public int Anzahl { get; set; } = 1;
    public int Abzugeben { get; set; }
    public string Notiz { get; set; } = "";
    public bool Gedruckt { get; set; }
    public List<Foto> Fotos { get; set; } = [];
    public List<Abgabe> Abgaben { get; set; } = [];

    /// <summary>Felder in der Datei, die dieses Programm nicht kennt, bleiben erhalten.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> Weiteres { get; set; } = [];

    /// <summary>Erzeugt eine neue, eindeutige Kennung.</summary>
    public static string ErzeugeId() => Guid.NewGuid().ToString("N")[..14];
}

/// <summary>Ein Mineral der Stufe; das erste in der Liste ist das Hauptmineral.</summary>
public class MineralAngabe {
    public string Name { get; set; } = "";
    public bool Unsicher { get; set; }
}

/// <summary>Verweis auf eine Bilddatei im Unterordner „fotos“.</summary>
public class Foto {
    public string Datei { get; set; } = "";
    public string Bildbreite { get; set; } = "";
}

/// <summary>Weggegebene Stücke.</summary>
public class Abgabe {
    public string An { get; set; } = "";
    public string Datum { get; set; } = "";
    public int Anzahl { get; set; } = 1;
    public string Gegen { get; set; } = "";
}
