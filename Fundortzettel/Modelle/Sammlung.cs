using System.Text.Json;
using System.Text.Json.Serialization;

namespace Fundortzettel.Modelle;

/// <summary>Inhalt der Datei fundortzettel.json.</summary>
public class Sammlung {
    public const string FORMAT = "digitaler-fundortzettel";

    public string Format { get; set; } = "";
    public int Version { get; set; } = 1;
    public string Stand { get; set; } = "";
    public Einstellungen Einstellungen { get; set; } = new();
    public List<Stufe> Stufen { get; set; } = [];
    public List<Ortslage> Orte { get; set; } = [];

    /// <summary>Alles, was dieses Programm noch nicht kennt (etwa die Listen der HTML-Version), bleibt beim Speichern erhalten.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> Weiteres { get; set; } = [];
}

/// <summary>Position eines Fundorts auf der Karte; sie gilt für alle Stufen mit demselben Fundorttext.</summary>
public class Ortslage {
    public string Fundort { get; set; } = "";
    public double Lat { get; set; }
    public double Lon { get; set; }

    /// <summary>Genauer Fundpunkt oder nur die ungefähre Lage.</summary>
    public bool Genau { get; set; }
}

/// <summary>Einstellungen, die zur Sammlung gehören.</summary>
public class Einstellungen {
    public string LetzteNummer { get; set; } = "";
    public Serie Serie { get; set; } = new();

    /// <summary>Kantenlänge der Etiketten in Millimetern, passend zu Döschen mit 28 mm Außenmaß.</summary>
    public double EtikettKante { get; set; } = 25;

    [JsonExtensionData]
    public Dictionary<string, JsonElement> Weiteres { get; set; } = [];
}

/// <summary>Angaben, die beim Erfassen für die nächste Stufe stehen bleiben.</summary>
public class Serie {
    public string Fundort { get; set; } = "";
    public string Herkunft { get; set; } = "";
    public string Von { get; set; } = "";
    public string Datum { get; set; } = "";
}
