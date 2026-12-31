using System.Reflection;
using System.Text.Json;

namespace Fundortzettel.Logik;

/// <summary>Liest die mitgelieferten Dateien aus dem Ordner „Daten“.</summary>
public static class Ressourcen {

    /// <summary>Öffnet eine eingebettete Datei, z. B. „minerale.json“.</summary>
    public static Stream Oeffne(string name) {
        var programm = Assembly.GetExecutingAssembly();

        // Unter Windows steht im Ressourcennamen ein Backslash
        return programm.GetManifestResourceStream("Daten/" + name)
            ?? programm.GetManifestResourceStream("Daten/" + name.Replace('/', '\\'))
            ?? throw new FileNotFoundException("Mitgelieferte Datei fehlt: " + name);
    }

    /// <summary>Liest eine eingebettete JSON-Datei.</summary>
    public static T LeseJson<T>(string name) {
        using var strom = Oeffne(name);
        return JsonSerializer.Deserialize<T>(strom, JsonSerializerOptions.Web)!;
    }
}
