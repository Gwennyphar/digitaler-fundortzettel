# Digitaler Fundortzettel

Windows-Programm für eine Micromount-Sammlung, C# mit WinForms (.NET 9). Rein lokal, ohne Datenbankserver.

## Starten

**Zum Benutzen:** Unter „Releases“ die ZIP-Datei herunterladen, vollständig entpacken und `Fundortzettel.exe` doppelklicken. Visual Studio und .NET sind dafür nicht nötig, Windows 10 oder 11 (64 Bit) genügt. Meldet Windows einen unbekannten Herausgeber: „Weitere Informationen“ → „Trotzdem ausführen“.

**Zum Weiterentwickeln:** `Fundortzettel.sln` in Visual Studio 2022 öffnen und F5 drücken. Die ZIP-Datei baut `Werkzeug/baue_zip.ps1`.

Beim ersten Start einen eigenen Ordner für die Sammlung wählen.

## Sammlungsordner

| Name | Inhalt |
|---|---|
| `fundortzettel.json` | alle Stufen, mit jedem Editor lesbar |
| `fotos\` | Fotos als WebP, nach der Nummer benannt (`MM-0001.webp`, `MM-0001 b.webp`) |
| `fotos\entfernt\` | aus Stufen entfernte Fotos; wird nie automatisch geleert |
| `sicherungen\` | täglich die Fassung vor der ersten Änderung, die letzten zehn |

Das Format ist dasselbe wie bei der HTML-Version. Was dieses Programm noch nicht kennt (Listen, Kartenpositionen), bleibt beim Speichern erhalten.

## Aufbau

| Ordner | Inhalt |
|---|---|
| `Modelle` | Stufe und Sammlung, so wie sie in der JSON-Datei stehen |
| `Logik` | Speichern, Fotos, Mineralnamen, Suche; ohne Oberfläche |
| `Fenster` | Hauptfenster, Eingabe, Kristallformen, Karte, Etiketten; im Designer bearbeitbar. Farben und Schriften stehen alle in `Gestaltung.cs` |
| `Karte` | Weltkarte als Webseite (JavaScript, MapLibre), Fundstellenverzeichnis aus Crystal journey |
| `Daten` | Mineralliste (Wikidata, CC0) und Kristallformen; werden ins Programm eingebettet |
| `..\Werkzeug\formen.js` | berechnet die Kristallformen aus Miller-Indizes, Aufruf mit Node: `node Werkzeug/formen.js` |

Neues Feld für die Stufe: Eigenschaft in `Modelle\Stufe.cs`, Eingabefeld in `StufeFenster`, dort in `Fuelle`, `LeseFelder` und `GetEingabestand` ergänzen, in `Sammlungsspeicher.BringeInOrdnung` gegen null absichern.

Tests: `dotnet test`. Fotos wandelt Magick.NET um (Apache-2.0).

## Etiketten

„Sammlung“ → „Etiketten drucken“. Voreingestellt sind 25 × 25 mm für Döschen mit 28 mm Außenmaß; das Probeblatt zeigt, welche Größe passt. Im Druckdialog die Skalierung auf 100 % stellen.

## Quellen der Karte

Kartenbild: OpenFreeMap, © OpenMapTiles, © OpenStreetMap-Mitwirkende. Zeichnung: MapLibre GL JS (BSD-3). Fundstellenverzeichnis: zusammengestellt von [Crystal journey](https://github.com/RaffaelSchaefer/mineralDB) aus Wikidata (CC0), GeoNames (CC BY 4.0) und OpenStreetMap (ODbL), hier gekürzt. Ländergrenzen ohne Netz: Natural Earth.
