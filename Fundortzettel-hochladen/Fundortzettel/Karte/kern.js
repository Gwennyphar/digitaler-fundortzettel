// Digitaler Fundortzettel – Rechenkern ohne Oberflaeche (laeuft im Browser und in den Tests unter Node)
// SPDX-License-Identifier: GPL-3.0-or-later
"use strict";

/**
 * Erzeugt den Rechenkern.
 * @param mineralDaten Liste [Name, Formel, System, "Synonym|Synonym"]
 * @returns Funktionen fuer Minerale, Stufen, Fehllisten, Tausch und Import
 */
function ErzeugeKern(mineralDaten) {

  // Ergaenzungen zu Wikidata: gebraeuchliche Sammlernamen ohne eindeutigen Eintrag.
  // „Stilbit“ in alter Literatur meint oft Heulandit, deshalb hier bewusst nur Desmin = Stilbit.
  var ZUSATZ_SYNONYME = {
    "desmin": "Stilbit", "schwarzer turmalin": "Schörl", "brauneisen": "Limonit", "brauneisenerz": "Limonit",
    "malakon": "Zirkon", "bleiglanz": "Galenit", "zinkblende": "Sphalerit", "kupferlasur": "Azurit"
  };

  // Elemente und Sammelbegriffe, die in der Wikidata-Auswahl der Mineralarten fehlen
  var ZUSATZ_NAMEN = ["Kupfer", "Silber", "Gold", "Wismut", "Arsen", "Antimon", "Schwefel", "Platin", "Quecksilber", "Eisen", "Blei", "Tellur",
    "Chlorit", "Kalifeldspat", "Feldspat", "Granat", "Glimmer", "Turmalin", "Limonit", "Wad", "Zeolith"];

  var ENDUNG = /-(?:\([^()]+\)|(?:[A-Z][a-z]?)+)$/;

  function Klein(text) { return String(text || "").trim().toLowerCase().replace(/\s+/g, " "); }
  function Stamm(name) { return Klein(String(name || "").trim().replace(ENDUNG, "")); }

  // ── Mineralnamen ─────────────────────────────────────────────────────────
  var hauptnamen = new Map();
  var synonyme = new Map();

  mineralDaten.forEach(function(zeile) {
    var eintrag = { name: zeile[0], formel: zeile[1], system: zeile[2], synonyme: zeile[3] ? zeile[3].split("|") : [] };
    var schluessel = Klein(eintrag.name);

    if (!hauptnamen.has(schluessel)) hauptnamen.set(schluessel, eintrag);

    eintrag.synonyme.forEach(function(synonym) {
      var klein = Klein(synonym);
      if (!synonyme.has(klein)) synonyme.set(klein, new Set());
      synonyme.get(klein).add(eintrag);
    });
  });

  ZUSATZ_NAMEN.forEach(function(name) {
    if (!hauptnamen.has(Klein(name)) && !synonyme.has(Klein(name))) hauptnamen.set(Klein(name), { name: name, formel: "", system: "", synonyme: [] });
  });

  /**
   * Schlaegt einen Mineralnamen nach. Mehrdeutige Synonyme liefern null, statt zu raten.
   * @returns Eintrag oder null
   */
  function FindeMineral(name) {
    var klein = Klein(name);
    if (ZUSATZ_SYNONYME[klein]) klein = Klein(ZUSATZ_SYNONYME[klein]);
    if (hauptnamen.has(klein)) return hauptnamen.get(klein);

    var treffer = synonyme.get(klein);
    return treffer && treffer.size === 1 ? treffer.values().next().value : null;
  }

  /** Ist der Name (auch als mehrdeutiges Synonym oder Stamm einer Art) bekannt? */
  function IstMineral(name) {
    var klein = Klein(name);
    return !!klein && (!!ZUSATZ_SYNONYME[klein] || hauptnamen.has(klein) || synonyme.has(klein) || stammnamen.has(klein));
  }

  /** Einheitlicher Schluessel: Kalkspat und Calcit ergeben dasselbe. */
  function GetSchluessel(name) {
    var eintrag = FindeMineral(name);
    if (eintrag) return Klein(eintrag.name);

    var klein = Klein(name);
    return ZUSATZ_SYNONYME[klein] ? Klein(ZUSATZ_SYNONYME[klein]) : klein;
  }

  var stammnamen = new Set();
  mineralDaten.forEach(function(zeile) { if (ENDUNG.test(zeile[0])) stammnamen.add(Stamm(zeile[0])); });

  /**
   * Gleiches Mineral? „Allanit“ passt zu „Allanit-(Ce)“, aber „Allanit-(Ce)“ nicht zu „Allanit-(La)“.
   */
  function IstGleichesMineral(a, b) {
    var links = GetSchluessel(a), rechts = GetSchluessel(b);
    if (!links || !rechts) return false;
    if (links === rechts) return true;

    // Nur wenn mindestens eine Seite ohne Endung angegeben ist, reicht der Stamm
    var stammLinks = Stamm(FindeMineral(a) ? FindeMineral(a).name : links);
    var stammRechts = Stamm(FindeMineral(b) ? FindeMineral(b).name : rechts);
    return stammLinks === stammRechts && (links === stammLinks || rechts === stammRechts);
  }

  /** Vorschlaege zum getippten Anfang; eigene Namen zuerst. */
  function GetVorschlaege(anfang, eigene, anzahl) {
    var suche = Klein(anfang), ergebnis = [], gesehen = new Set();
    if (suche.length < 2) return ergebnis;

    function Dazu(name, hinweis) {
      if (gesehen.has(Klein(name)) || ergebnis.length >= anzahl) return;
      gesehen.add(Klein(name));
      ergebnis.push({ name: name, hinweis: hinweis || "" });
    }

    (eigene || []).forEach(function(name) { if (Klein(name).indexOf(suche) === 0) Dazu(name, "in deiner Sammlung"); });
    if (hauptnamen.has(suche)) Dazu(hauptnamen.get(suche).name, hauptnamen.get(suche).formel);
    hauptnamen.forEach(function(eintrag, klein) { if (klein.indexOf(suche) === 0) Dazu(eintrag.name, eintrag.formel); });

    synonyme.forEach(function(eintraege, klein) {
      if (klein.indexOf(suche) !== 0 || ergebnis.length >= anzahl) return;
      eintraege.forEach(function(eintrag) {
        var original = eintrag.synonyme.find(function(s) { return Klein(s) === klein; });
        Dazu(original, "= " + eintrag.name);
      });
    });

    return ergebnis;
  }

  // ── Eingabezeile „Calcit, Fluorit?, Quarz“ ───────────────────────────────

  /** Zerlegt die Mineralzeile; ein Fragezeichen markiert eine unsichere Bestimmung. */
  function LeseMinerale(text) {
    var ergebnis = [];

    // Kommas innerhalb von Klammern trennen nicht
    String(text || "").split(/[,;\n](?![^(]*\))/).forEach(function(teil) {
      var unsicher = /\?/.test(teil);
      var name = teil.replace(/\?/g, "").replace(/\s+/g, " ").trim();
      if (!name) return;

      if (ergebnis.some(function(m) { return Klein(m.name) === Klein(name); })) return;
      ergebnis.push({ name: name, unsicher: unsicher });
    });

    return ergebnis;
  }

  function SchreibeMinerale(minerale) {
    return (minerale || []).map(function(m) { return m.name + (m.unsicher ? "?" : ""); }).join(", ");
  }

  // ── Nummern ──────────────────────────────────────────────────────────────

  /** Naechste freie Nummer nach dem Muster der letzten (MM-0099 -> MM-0100). */
  function GetNaechsteNummer(letzte, vergeben) {
    var belegt = new Set((vergeben || []).map(Klein));
    var muster = String(letzte || "").match(/^(.*?)(\d+)(\D*)$/);
    if (!muster) return letzte ? GetNaechsteNummer(letzte + "-0", vergeben) : GetNaechsteNummer("MM-0000", vergeben);

    var zahl = parseInt(muster[2], 10), nummer;
    do {
      zahl++;
      nummer = muster[1] + String(zahl).padStart(muster[2].length, "0") + muster[3];
    } while (belegt.has(Klein(nummer)));

    return nummer;
  }

  // ── Stufen ───────────────────────────────────────────────────────────────

  function Zahl(wert, ersatz) {
    var zahl = parseInt(wert, 10);
    return isFinite(zahl) && zahl >= 0 ? zahl : ersatz;
  }

  /** Bringt eine Stufe aus Datei, Import oder Formular in die feste Form. */
  function NormalisiereStufe(roh) {
    var minerale = Array.isArray(roh.minerale) ? roh.minerale.map(function(m) {
      return typeof m === "string" ? { name: m.trim(), unsicher: false } : { name: String(m && m.name || "").trim(), unsicher: !!(m && m.unsicher) };
    }).filter(function(m) { return m.name; }) : LeseMinerale(roh.minerale);

    var anzahl = Zahl(roh.anzahl, 1);
    return {
      id: String(roh.id || ErzeugeId()), nr: String(roh.nr || "").trim(), minerale: minerale,
      fundort: String(roh.fundort || "").trim(),
      tracht: (Array.isArray(roh.tracht) ? roh.tracht : String(roh.tracht || "").split(",")).map(function(t) { return String(t).trim(); }).filter(Boolean),
      bestimmung: String(roh.bestimmung || "").trim(),
      herkunft: String(roh.herkunft || "").trim(), von: String(roh.von || "").trim(), preis: String(roh.preis || "").trim(), datum: String(roh.datum || "").trim(),
      fach: String(roh.fach || "").trim(), anzahl: anzahl, abzugeben: Math.min(anzahl, Zahl(roh.abzugeben, 0)),
      notiz: String(roh.notiz || "").trim(), gedruckt: !!roh.gedruckt,
      // Nur Dateinamen, nie Pfade; der erste Eintrag ist das Titelbild
      fotos: (Array.isArray(roh.fotos) ? roh.fotos : []).map(function(f) {
        return { datei: String(typeof f === "string" ? f : f && f.datei || "").split(/[\\/]/).pop(), bildbreite: String(f && f.bildbreite || "") };
      }).filter(function(f) { return f.datei; }),
      abgaben: (Array.isArray(roh.abgaben) ? roh.abgaben : []).map(function(a) {
        return { an: String(a.an || ""), datum: String(a.datum || ""), anzahl: Zahl(a.anzahl, 1), gegen: String(a.gegen || "") };
      })
    };
  }

  function ErzeugeId() { return Date.now().toString(36) + Math.random().toString(36).slice(2, 8); }

  /** Gibt Stuecke weg; der Eintrag bleibt mit Empfaenger erhalten. */
  function GibWeg(stufe, abgabe) {
    var menge = Zahl(abgabe.anzahl, 0);
    if (menge < 1 || menge > stufe.anzahl) throw new Error("Es sind nur " + stufe.anzahl + " Stück vorhanden.");

    stufe.anzahl -= menge;
    stufe.abzugeben = Math.min(stufe.anzahl, Math.max(0, stufe.abzugeben - menge));
    stufe.abgaben.push({ an: String(abgabe.an || "").trim(), datum: String(abgabe.datum || ""), anzahl: menge, gegen: String(abgabe.gegen || "").trim() });
    return stufe;
  }

  // ── Fotonamen ────────────────────────────────────────────────────────────

  /** Nummer als Dateiname; unter Windows verbotene Zeichen werden ersetzt. */
  function GetFotoStamm(nr, id) {
    var stamm = String(nr || "").replace(/[\\/:*?"<>|\u0000-\u001f]/g, "-").replace(/[. ]+$/, "").trim();
    if (/^(con|prn|aux|nul|com\d|lpt\d)$/i.test(stamm)) stamm += "-";
    return stamm || "ohne Nummer " + id;
  }

  /** 0 -> „MM-0001.webp“, 1 -> „MM-0001 b.webp“, ab dem 27. mit Zahl. */
  function GetFotoName(stamm, n, endung) {
    return stamm + (n === 0 ? "" : " " + (n < 26 ? String.fromCharCode(97 + n) : n + 1)) + "." + endung;
  }

  function PasstFotoName(datei, stamm) {
    return Klein(datei).indexOf(Klein(stamm)) === 0 && /^( ([a-z]|\d+))?\.\w+$/i.test(datei.slice(stamm.length));
  }

  /** Stufe zum Dateinamen: laengste Nummer am Anfang; MM-1 passt nicht zu MM-10.jpg. */
  function FindeStufeZuDatei(datei, stufen) {
    var name = Klein(datei.replace(/\.\w+$/, "")), beste = null;

    stufen.forEach(function(s) {
      var stamm = s.nr ? Klein(GetFotoStamm(s.nr, s.id)) : "";
      if (!stamm || name.indexOf(stamm) !== 0 || beste && stamm.length <= beste.laenge) return;
      if (/\d$/.test(stamm) ? /^\d/.test(name.slice(stamm.length)) : /^[a-zäöüß0-9]/.test(name.slice(stamm.length))) return;
      beste = { stufe: s, laenge: stamm.length };
    });
    return beste && beste.stufe;
  }

  /** Alle Woerter der Vorgabe muessen im Fundort vorkommen; leere Vorgabe passt immer. */
  function PasstFundort(fundort, vorgabe) {
    var klein = Klein(fundort);
    return Klein(vorgabe).split(/[\s,;/]+/).filter(Boolean).every(function(wort) { return klein.indexOf(wort) !== -1; });
  }

  /**
   * Bestand eines Minerals, wahlweise an einem Fundort.
   * @returns stand: "da" | "unsicher" | "weg" | "fehlt" und die passenden Stufen
   */
  function GetBestand(stufen, mineral, fundort) {
    var passende = stufen.filter(function(s) {
      return PasstFundort(s.fundort, fundort) && s.minerale.some(function(m) { return IstGleichesMineral(m.name, mineral); });
    });
    var vorhandene = passende.filter(function(s) { return s.anzahl > 0; });
    var sicher = vorhandene.some(function(s) {
      return s.minerale.some(function(m) { return !m.unsicher && IstGleichesMineral(m.name, mineral); });
    });

    var stand = sicher ? "da" : vorhandene.length ? "unsicher" : passende.length ? "weg" : "fehlt";
    return { stand: stand, stufen: passende };
  }

  /** Doppelt: mehrere Stuecke desselben Hauptminerals vom selben Fundort. Liefert Stufen-IDs. */
  function GetDoppelte(stufen) {
    var gruppen = new Map();

    stufen.forEach(function(s) {
      if (!s.anzahl || !s.minerale.length) return;
      var schluessel = GetSchluessel(s.minerale[0].name) + "|" + Klein(s.fundort);
      if (!gruppen.has(schluessel)) gruppen.set(schluessel, []);
      gruppen.get(schluessel).push(s);
    });

    var doppelte = new Set();
    gruppen.forEach(function(gruppe) {
      var stueck = gruppe.reduce(function(summe, s) { return summe + s.anzahl; }, 0);
      if (stueck > 1) gruppe.forEach(function(s) { doppelte.add(s.id); });
    });
    return doppelte;
  }

  /** Volltextsuche; jedes Wort muss passen, Mineralnamen auch ueber ihre Synonyme. */
  function ErzeugeSuchtext(s) {
    var namen = s.minerale.map(function(m) {
      var eintrag = FindeMineral(m.name);
      return m.name + " " + (eintrag ? eintrag.name + " " + eintrag.synonyme.join(" ") : GetSchluessel(m.name));
    });
    var abgaben = s.abgaben.map(function(a) { return a.an + " " + a.gegen; });
    return Klein([s.nr, namen.join(" "), s.fundort, s.tracht.join(" "), s.bestimmung, s.herkunft, s.von, s.datum, s.fach, s.notiz, abgaben.join(" ")].join(" "));
  }

  // ── Tauschabgleich ───────────────────────────────────────────────────────

  /**
   * Liest eine fremde Angebotsliste: je Zeile Mineral(e) und Fundort in beliebiger Reihenfolge,
   * getrennt durch Tabulator, Semikolon, Komma, | oder Gedankenstrich.
   */
  function LeseAngebot(text) {
    return String(text || "").split(/\r?\n/).map(function(zeile) {
      var teile = zeile.split(/[\t;,|]|\s[-–—]\s/).map(function(t) { return t.replace(/^["\s•*]+|["\s]+$/g, ""); }).filter(Boolean);
      var minerale = [], rest = [];

      teile.forEach(function(teil) {
        var name = teil.replace(/\?/g, "").replace(/^(nr\.?\s*)?\d+[.):]?\s+/i, "").trim();
        if (IstMineral(name)) { minerale.push(name); return; }

        // „Fluorit mit Quarz aus Freiberg“: bekannte Namen auch innerhalb des Textes erkennen
        var woerter = name.split(/\s+/);
        var gefunden = minerale.length ? [] : woerter.filter(function(w) { return w.length > 3 && IstMineral(w); });
        minerale = minerale.concat(gefunden);
        var uebrig = woerter.filter(function(w) { return gefunden.indexOf(w) === -1 && !(gefunden.length && /^(mit|auf|und|aus|von|in|neben)$/i.test(w)); }).join(" ");
        if (uebrig && !/^\d+$/.test(uebrig)) rest.push(uebrig);
      });

      return { zeile: zeile.trim(), minerale: minerale, fundort: rest.join(", ") };
    }).filter(function(a) { return a.zeile; });
  }

  // Woerter, die viele Fundorte gemeinsam haben, sagen nichts ueber denselben Fundort aus
  var ALLERWELTSWOERTER = new Set(("grube steinbruch bruch halde schacht mine quarry deutschland germany sachsen bayern hessen thüringen "
    + "sachsen-anhalt rheinland-pfalz baden-württemberg niedersachsen nordrhein-westfalen österreich schweiz italien frankreich spanien "
    + "usa bei nahe oberer unterer gebirge erzgebirge harz eifel schwarzwald kreis bezirk stufe micromount").split(" "));

  function GetOrtswoerter(fundort) {
    return Klein(fundort).split(/[\s,;/()]+/).filter(function(w) { return w.length > 3 && !ALLERWELTSWOERTER.has(w); });
  }

  /**
   * Vergleicht ein Angebot mit der Sammlung.
   * @returns je Zeile art: "neu" | "fundort" | "da" | "unklar"; bei Wunschtreffern wunsch = Listenname
   */
  function GleicheAb(text, stufen, listen) {
    return LeseAngebot(text).map(function(angebot) {
      if (!angebot.minerale.length) return Object.assign(angebot, { art: "unklar", wunsch: "" });

      var woerter = GetOrtswoerter(angebot.fundort), art = "da", wunsch = "";
      angebot.minerale.forEach(function(name) {
        var bestand = GetBestand(stufen, name, "");
        var vorhanden = bestand.stand === "da" ? bestand.stufen.filter(function(s) { return s.anzahl > 0; }) : [];

        if (!vorhanden.length) art = "neu";
        else if (art !== "neu" && woerter.length && !vorhanden.some(function(s) {
          var eigene = GetOrtswoerter(s.fundort);
          return woerter.some(function(w) { return eigene.indexOf(w) !== -1; });
        })) art = "fundort";

        // Fehlt es auf einer der eigenen Listen (mit passendem Fundort)?
        (listen || []).forEach(function(liste) {
          if (wunsch || !PasstFundort(angebot.fundort, liste.fundort)) return;
          var gesucht = liste.minerale.some(function(m) { return IstGleichesMineral(m, name); });
          if (gesucht && GetBestand(stufen, name, liste.fundort).stand !== "da") wunsch = liste.name;
        });
      });

      return Object.assign(angebot, { art: art, wunsch: wunsch });
    });
  }

  // ── Fundorte auf der Karte ───────────────────────────────────────────────

  /** Liest „46,36; 8,19“, „46.36, 8.19“ oder „46°21'36"N 8°11'24"O“; sonst null. */
  function LeseKoordinaten(text) {
    text = String(text || "").trim();
    var zahlen, sued = false, west = false;
    var grad = text.match(/\d+(?:[.,]\d+)?\s*°[^NSEWO°]*[NSEWO]/gi);

    if (grad && grad.length === 2 && /[NS]$/i.test(grad[0]) && /[EWO]$/i.test(grad[1])) {
      zahlen = grad.map(function(g) {
        var t = g.replace(/,/g, ".").match(/\d+(?:\.\d+)?/g).map(Number);
        return t[0] + (t[1] || 0) / 60 + (t[2] || 0) / 3600;
      });
      sued = /S$/i.test(grad[0]);
      west = /W$/i.test(grad[1]);
    } else {
      // Dezimalkomma nur, wenn etwas anderes die beiden Zahlen trennt
      var teile = text.match(/^([+-]?\d+(?:[.,]\d+)?)\s*(?:;|\/|\s)\s*([+-]?\d+(?:[.,]\d+)?)$/) || text.match(/^([+-]?\d+(?:\.\d+)?)\s*,\s*([+-]?\d+(?:\.\d+)?)$/) || text.match(/^([+-]?\d+,\d+)\s*,\s+([+-]?\d+,\d+)$/);
      if (!teile || /^\d+,\d+$/.test(text)) return null;
      zahlen = [teile[1], teile[2]].map(function(z) { return Number(z.replace(",", ".")); });
    }

    var lat = sued ? -zahlen[0] : zahlen[0], lon = west ? -zahlen[1] : zahlen[1];
    return Math.abs(lat) <= 90 && Math.abs(lon) <= 180 ? { lat: lat, lon: lon } : null;
  }

  function SchreibeKoordinaten(ort) { return [ort.lat, ort.lon].map(function(z) { return String(Math.round(z * 1e5) / 1e5).replace(".", ","); }).join("; "); }

  function NormalisiereOrt(roh) {
    var lat = Number(roh && roh.lat), lon = Number(roh && roh.lon), fundort = String(roh && roh.fundort || "").trim();
    if (!fundort || roh.lat === null || roh.lon === null || !(Math.abs(lat) <= 90) || !(Math.abs(lon) <= 180)) return null;
    return { fundort: fundort, lat: lat, lon: lon, genau: !!roh.genau };
  }

  var SONDERZEICHEN = { "ß": "ss", "ø": "o", "ł": "l", "æ": "ae", "œ": "oe", "đ": "d", "ı": "i" };

  // Schreibweisen angleichen: Mont-Saint-Hilaire = Mont Saint-Hilaire, Hagendorf-Süd = Hagendorf Süd
  function Ortsform(text) { return Klein(String(text || "").normalize("NFD").replace(/[\u0300-\u036f]/g, "").replace(/[ßøłæœđı]/gi, function(z) { return SONDERZEICHEN[z.toLowerCase()]; }).replace(/[^\p{L}\d]+/gu, " ")); }

  // Allein sagen diese Woerter nichts ueber den Ort
  var OHNE_ORT = /^(unbekannt.*|unknown|ohne angabe|grube|mine|bergwerk|steinbruch|(alter|ehemaliger) steinbruch|halden?|schacht|stollen|quarry|pit|fund \d+|\d+|europa|afrika|asien|(nord|sud)amerika)$/;
  var ZUSATZ_ORT = /\b(grube|bergwerk|mine|mines|zeche|steinbruch|quarry|halde|schacht|stollen|bruch|ehem|ehemalige[rs]?|alte[rs]?|kanton|provinz|province|bezirk|landkreis|kreis|co|county|region|bei|nahe|near|der|die|das|am|im|in|an)\b/g;

  // Nur ein Bergwerk oder Steinbruch gilt als genauer Fundpunkt, eine Stadt oder ein Tal als ungefaehre Lage
  var ABBAUSTELLE = /abbaustelle|bergwerk|steinbruch|grube|\bmine\b|tagebau|zeche|lagerstätte|bergbau|halde|aufschluss|geotop|pegmatit|quarry/i;

  /** Zerlegt den Fundort in Ortsnamen und Land; die genaueste Angabe steht vorn. */
  function ZerlegeFundort(fundort, laender) {
    var land = "", region = "", teile = String(fundort || "").split(/[,;/()]|\s[-–—]\s|\s(?:bei|nahe|near)\s/i).map(function(t) { return t.trim(); }).filter(Boolean);

    teile = teile.filter(function(t, n) {
      var treffer = laender[Klein(t)];

      // Mit ~ gekennzeichnet sind Regionen: sie verraten das Land, bleiben aber als Ortsangabe stehen
      if (treffer && treffer[0] === "~") { region = region || treffer.slice(1); return true; }
      if (treffer && (n > 0 || teile.length === 1)) { land = land || treffer; return false; }
      return !OHNE_ORT.test(Ortsform(t));
    });
    return { teile: teile.slice(0, 5), land: land || region };
  }

  /**
   * Macht das mitgelieferte Fundstellenverzeichnis durchsuchbar.
   * @param text je Zeile Name, Land, Breite und Laenge mal 10.000, Art, weitere Namen
   * @returns Suchfunktion wie bei Wikidata: (Name, "Kennung|Landescode") -> Treffer
   */
  function ErzeugeVerzeichnis(text) {
    var zeilen = text.split("\n"), nachForm = new Map(), ART = { M: "Abbaustelle", P: "Ort", A: "Gebiet", G: "Gelände" };

    function Merke(form, n) {
      if (form.length < 2) return;
      var liste = nachForm.get(form);
      if (!liste) nachForm.set(form, [n]); else if (liste[liste.length - 1] !== n) liste.push(n);
    }

    zeilen.forEach(function(zeile, n) {
      var teile = zeile.split("\t"), namen = teile[5] ? [teile[0]].concat(teile[5].split("|")) : [teile[0]];
      namen.forEach(function(name) {
        var form = Ortsform(name);
        Merke(form, n);
        if (teile[4] === "M") Merke(Klein(form.replace(ZUSATZ_ORT, " ")), n);
      });
    });

    return async function(name, land) {
      var form = Ortsform(name), stamm = Klein(form.replace(ZUSATZ_ORT, " ")), code = String(land || "").split("|")[1], gesehen = new Set(), treffer = [];

      [form, stamm].forEach(function(schluessel) {
        (nachForm.get(schluessel) || []).forEach(function(n) {
          if (gesehen.has(n)) return;
          gesehen.add(n);
          var teile = zeilen[n].split("\t");
          if (code && teile[1] !== code) return;

          // „Grube Clara“ darf nicht zum Ort Clara werden
          if (schluessel !== form && ABBAUSTELLE.test(name) && teile[4] !== "M") return;
          treffer.push({ name: teile[0], namen: [teile[0]].concat(teile[5] ? teile[5].split("|") : []), hinweis: ART[teile[4]] + ", " + teile[1], lat: teile[2] / 10000, lon: teile[3] / 10000 });
        });
      });
      return treffer;
    };
  }

  /** Macht aus der Antwort von Wikidata Treffer {name, namen, hinweis, lat, lon}. */
  function LeseWikidata(antwort) {
    return (antwort.query && antwort.query.pages || []).sort(function(a, b) { return a.index - b.index; }).map(function(seite) {
      var texte = seite.entityterms || {}, stelle = (seite.coordinates || [])[0];
      if (!stelle || stelle.globe && stelle.globe !== "earth") return null;
      var namen = (texte.label || []).concat(texte.alias || []);
      return { name: namen[0] || seite.title, namen: namen, hinweis: (texte.description || [""])[0], lat: stelle.lat, lon: stelle.lon };
    }).filter(Boolean);
  }

  /** 3 = gleicher Name, 2 = gleich bis auf „Grube“ und Aehnliches, 1 = Name kommt darin vor, 0 = passt nicht. */
  function GetNamensguete(treffer, name) {
    var form = Ortsform(name), kern = Klein(form.replace(ZUSATZ_ORT, " "));

    return Math.max.apply(null, [0].concat(treffer.namen.map(function(n) {
      var andere = Ortsform(n);
      if (andere === form) return 3;
      if (kern.length > 2 && Klein(andere.replace(ZUSATZ_ORT, " ")) === kern) return 2;
      return kern && kern.split(" ").every(function(w) { return (" " + andere + " ").indexOf(" " + w + " ") !== -1; }) ? 1 : 0;
    })));
  }

  function GetEntfernung(a, b) {
    var bogen = Math.PI / 180, dLat = (b.lat - a.lat) * bogen, dLon = (b.lon - a.lon) * bogen;
    var h = Math.pow(Math.sin(dLat / 2), 2) + Math.cos(a.lat * bogen) * Math.cos(b.lat * bogen) * Math.pow(Math.sin(dLon / 2), 2);
    return 12742 * Math.asin(Math.min(1, Math.sqrt(h)));
  }

  /** Sucht einen Ortsnamen im angegebenen Land und bewertet, wie gut die Namen passen. */
  async function SucheOrtsteil(teil, land, frage) {
    // Zeichen mit Sonderbedeutung in der Suche entfernen
    var text = teil.replace(/["~*?:!\\[\]{}|<>=]/g, " ").replace(/(^|\s)-/g, " ").replace(/\s+/g, " ").trim();
    if (!text) return [];

    var treffer = await frage(text, land);
    return treffer.map(function(t) { return Object.assign({ guete: GetNamensguete(t, teil) }, t); }).filter(function(t) { return t.guete; });
  }

  /** Trefferliste fuer die Suche von Hand, die besten zuerst. */
  async function FindeOrtstreffer(fundort, frage, laender) {
    var zerlegt = ZerlegeFundort(fundort, laender), alle = [];
    for (var teil of zerlegt.teile.slice(0, 3)) alle = alle.concat((await SucheOrtsteil(teil, zerlegt.land, frage)).sort(function(a, b) { return b.guete - a.guete; }).slice(0, 6));
    return alle;
  }

  /**
   * Bestimmt die Lage eines Fundorts aus seinem Namen. Sicher ist ein Treffer nur, wenn eine zweite Angabe
   * (Nachbarort, Region oder bei nur einem Namen das Land) ihn eindeutig stuetzt.
   * @returns {name, hinweis, lat, lon, genau, sicher} oder null
   */
  async function VerorteFundort(fundort, frage, laender) {
    var zerlegt = ZerlegeFundort(fundort, laender), teile = zerlegt.teile, treffer = [];
    for (var teil of teile) treffer.push(await SucheOrtsteil(teil, zerlegt.land, frage));

    for (var n = 0; n < teile.length; n++) {
      if (!treffer[n].length) continue;

      // Abstand jedes Treffers zu den uebrigen Angaben desselben Fundorts
      var umgebung = treffer.slice(n + 1).map(function(liste) { return liste.filter(function(t) { return t.guete > 1; }); }).filter(function(liste) { return liste.length; });
      var bewertet = treffer[n].map(function(t) {
        var abstaende = umgebung.map(function(liste) { return Math.min.apply(null, liste.map(function(u) { return GetEntfernung(t, u); })); });
        return { t: t, nah: abstaende.length ? Math.min.apply(null, abstaende) : Infinity, fern: abstaende.length ? Math.max.apply(null, abstaende) : 0 };
      });

      // Stufen statt genauer Kilometer: die Mitte einer Region liegt oft weit weg
      function Rang(b) { return (b.nah < 60 ? 6 : b.nah < 350 ? 3 : 0) + b.t.guete - (b.fern > 1500 ? 3 : 0); }
      bewertet.sort(function(a, b) { return Rang(b) - Rang(a) || (Rang(a) >= 6 ? 0 : a.nah - b.nah); });

      var bester = bewertet[0], t = bester.t;
      var andere = bewertet.some(function(b) { return b !== bester && b.t.guete >= t.guete && Rang(b) >= Rang(bester) - 1 && GetEntfernung(b.t, t) > 25; });
      var gestuetzt = bester.nah < 60 || t.guete > 1 && (bester.nah < (t.guete === 3 && zerlegt.land ? 1500 : 350) || n === teile.length - 1 && !!zerlegt.land);

      // Ist nur die Region gefunden („Laacher See, Eifel“ -> Eifel), soll das niemand ungeprueft uebernehmen
      if (n > 0 && String(laender[Klein(teile[n])] || "")[0] === "~") gestuetzt = false;

      return { name: t.name, hinweis: t.hinweis, lat: t.lat, lon: t.lon, genau: n === 0 && Ortsform(fundort).indexOf(Ortsform(teile[0])) === 0 && ABBAUSTELLE.test(t.hinweis + " " + t.name), sicher: gestuetzt && !andere };
    }
    return null;
  }

  /** Koordinaten aus einer importierten Tabelle, je Fundort die erste brauchbare. */
  function LeseTabellenorte(tabelle, zuordnung) {
    var gesehen = new Set();

    return WandleTabelle(tabelle, zuordnung, false, true).map(function(z) {
      var stelle = LeseKoordinaten([z.zeile[zuordnung.breite], z.zeile[zuordnung.laenge]].join(";"));
      if (!stelle || !z.stufe.fundort || gesehen.has(Klein(z.stufe.fundort))) return null;
      gesehen.add(Klein(z.stufe.fundort));
      return { fundort: z.stufe.fundort, lat: stelle.lat, lon: stelle.lon, genau: true };
    }).filter(Boolean);
  }

  // ── CSV und fremde JSON-Dateien ──────────────────────────────────────────

  /** CSV mit Semikolon, Komma oder Tabulator, Anfuehrungszeichen und Zeilenumbruechen im Feld. */
  function LeseCsv(text) {
    text = String(text || "").replace(/^\uFEFF/, "");
    var kopf = text.split(/\r?\n/, 1)[0];
    var trenner = ["\t", ";", ","].sort(function(a, b) { return kopf.split(b).length - kopf.split(a).length; })[0];
    var zeilen = [], zeile = [], feld = "", inText = false;

    for (var i = 0; i < text.length; i++) {
      var z = text[i];

      if (inText) {
        if (z === '"' && text[i + 1] === '"') { feld += '"'; i++; }
        else if (z === '"') inText = false;
        else feld += z;
      } else if (z === '"' && !feld) inText = true;
      else if (z === trenner) { zeile.push(feld); feld = ""; }
      else if (z === "\n" || z === "\r") {
        if (z === "\r" && text[i + 1] === "\n") i++;
        zeile.push(feld); zeilen.push(zeile);
        zeile = []; feld = "";
      } else feld += z;
    }
    if (feld || zeile.length) { zeile.push(feld); zeilen.push(zeile); }

    zeilen = zeilen.filter(function(z) { return z.some(function(f) { return f.trim(); }); });
    var spalten = (zeilen.shift() || []).map(function(s, n) { return s.trim() || "Spalte " + (n + 1); });
    return { spalten: spalten, zeilen: zeilen.map(function(z) { return spalten.map(function(s, n) { return (z[n] || "").trim(); }); }) };
  }

  /** Beliebiges JSON: nimmt die laengste Liste von Objekten und macht daraus eine Tabelle. */
  function LeseFremdesJson(wurzel) {
    var beste = [];

    function Suche(wert, tiefe) {
      if (!wert || typeof wert !== "object" || tiefe > 5) return;
      if (Array.isArray(wert) && wert.length > beste.length && wert.every(function(e) { return e && typeof e === "object" && !Array.isArray(e); })) beste = wert;
      Object.keys(wert).forEach(function(k) { Suche(wert[k], tiefe + 1); });
    }
    Suche(wurzel, 0);

    // Verschachtelte Objekte flach machen: { Fundort: { Ort: "x" } } -> "Fundort.Ort"
    function Flach(objekt, vorn, ziel) {
      Object.keys(objekt).forEach(function(k) {
        var wert = objekt[k], name = vorn + k;
        if (wert === null || wert === undefined) return;
        if (Array.isArray(wert)) {
          ziel[name] = wert.map(function(e) { return e && typeof e === "object" ? String(e.name || e.Name || JSON.stringify(e)) : String(e); }).join(", ");
        } else if (typeof wert === "object") Flach(wert, name + ".", ziel);
        else ziel[name] = String(wert);
      });
      return ziel;
    }

    var flach = beste.map(function(e) { return Flach(e, "", {}); });
    var spalten = [];
    flach.forEach(function(e) { Object.keys(e).forEach(function(k) { if (spalten.indexOf(k) === -1) spalten.push(k); }); });
    return { spalten: spalten, zeilen: flach.map(function(e) { return spalten.map(function(s) { return e[s] || ""; }); }) };
  }

  // Zielfeld -> uebliche Spaltennamen
  var FELDER = [
    ["nr", "Nummer", /^(nr\.?|nummer|sammlungsnummer|inventarnummer|stufennummer|no\.?|number|code|catalog.*|stufe)$/i],
    ["minerale", "Mineral", /^(mineral(e|ien|name|ienname)?|name|hauptmineral|species|art)$/i],
    ["begleiter", "Begleiter", /^(begleit.*|nebenmineral.*|paragenese|associat.*|companions?)$/i],
    ["fundort", "Fundort", /^(fundort|fundstelle|locality|location|ort|lokalit.*)$/i],
    ["fundort2", "Fundort, Ergänzung", /^(region|bezirk|gemeinde|ortschaft|landkreis)$/i],
    ["land", "Land", /^(land|country|staat)$/i],
    ["tracht", "Tracht / Ausbildung", /^(tracht|form|habitus|ausbildung|kristallform|habit)$/i],
    ["bestimmung", "Bestimmung", /^(bestimmung|analyse|methode|analysis)$/i],
    ["herkunft", "Herkunft", /^(herkunft|erwerb|erwerbsart|art des erwerbs|acquisition)$/i],
    ["von", "Von wem", /^(von|quelle|vorbesitz.*|erworben von|händler|source|ex)$/i],
    ["preis", "Preis", /^(preis|kaufpreis|price|kosten)$/i],
    ["datum", "Datum", /^(datum|jahr|funddatum|erwerbsdatum|date|year)$/i],
    ["fach", "Fach / Kasten", /^(fach|kasten|lagerort|aufbewahrung.*|schublade|schachtel|storage)$/i],
    ["anzahl", "Anzahl", /^(anzahl|stück|stueck|menge|quantity|count)$/i],
    ["abzugeben", "Davon abzugeben", /^(abzugeben|tausch|doubletten?|dubletten?)$/i],
    ["breite", "Breitengrad", /^(breite|breitengrad|lat|latitude)$/i],
    ["laenge", "Längengrad", /^(länge|längengrad|laenge|lon|lng|long|longitude)$/i],
    ["notiz", "Notiz", /^(notiz(en)?|bemerkung(en)?|kommentar|beschreibung|notes?|remarks?)$/i]
  ];

  /** Ordnet die Spalten der Tabelle den Feldern zu; -1 = keine passende Spalte. */
  function OrdneSpalten(spalten) {
    var zuordnung = {}, belegt = new Set();

    FELDER.forEach(function(feld) {
      var treffer = spalten.findIndex(function(s, n) { return !belegt.has(n) && feld[2].test(s.split(".").pop().trim()); });
      zuordnung[feld[0]] = treffer;
      if (treffer !== -1) belegt.add(treffer);
    });
    return zuordnung;
  }

  /** Macht aus der Tabelle Stufen; nicht zugeordnete Spalten kommen auf Wunsch in die Notiz. mitZeile liefert {stufe, zeile}. */
  function WandleTabelle(tabelle, zuordnung, restInNotiz, mitZeile) {
    var benutzt = new Set(Object.keys(zuordnung).map(function(k) { return Number(zuordnung[k]); }));

    return tabelle.zeilen.map(function(zeile) {
      function Wert(feld) { return zuordnung[feld] >= 0 ? zeile[zuordnung[feld]] : ""; }

      var notiz = [Wert("notiz")];
      if (restInNotiz) tabelle.spalten.forEach(function(s, n) { if (!benutzt.has(n) && zeile[n]) notiz.push(s + ": " + zeile[n]); });

      var stufe = NormalisiereStufe({
        nr: Wert("nr"), minerale: [Wert("minerale"), Wert("begleiter")].filter(Boolean).join(", "),
        fundort: [Wert("fundort"), Wert("fundort2"), Wert("land")].filter(Boolean).join(", "),
        tracht: Wert("tracht"), bestimmung: Wert("bestimmung"), herkunft: Wert("herkunft"), von: Wert("von"), preis: Wert("preis"),
        datum: Wert("datum"), fach: Wert("fach"), anzahl: Wert("anzahl"), abzugeben: Wert("abzugeben"),
        notiz: notiz.filter(Boolean).join("; ")
      });
      return { stufe: stufe, zeile: zeile };
    }).filter(function(z) { return z.stufe.minerale.length || z.stufe.fundort || z.stufe.nr; }).map(function(z) { return mitZeile ? z : z.stufe; });
  }

  /** CSV der Stufen; Preis und Koordinaten nur fuer die eigene Sammlung, nie in Listen fuer Tauschpartner. */
  function SchreibeCsv(stufen, mitPreis, orte) {
    var stellen = new Map((orte || []).map(function(o) { return [Klein(o.fundort), o]; }));
    function Grad(s, feld) { var ort = stellen.get(Klein(s.fundort)); return ort ? String(ort[feld]).replace(".", ",") : ""; }
    function Feld(wert) { wert = String(wert); return /[";\n\r]/.test(wert) ? '"' + wert.replace(/"/g, '""') + '"' : wert; }

    var kopf = ["Nummer", "Mineral", "Fundort", "Tracht", "Bestimmung", "Herkunft", "Von", "Datum", "Fach", "Anzahl", "Abzugeben", "Notiz"].concat(mitPreis ? ["Preis", "Breitengrad", "Längengrad"] : []);
    var zeilen = stufen.map(function(s) {
      return [s.nr, SchreibeMinerale(s.minerale), s.fundort, s.tracht.join(", "), s.bestimmung, s.herkunft, s.von, s.datum, s.fach, s.anzahl, s.abzugeben, s.notiz].concat(mitPreis ? [s.preis, Grad(s, "lat"), Grad(s, "lon")] : []);
    });
    return "\uFEFF" + [kopf].concat(zeilen).map(function(z) { return z.map(Feld).join(";"); }).join("\r\n") + "\r\n";
  }

  // ── Datei ────────────────────────────────────────────────────────────────

  function ErzeugeLeereDaten() {
    return { format: "digitaler-fundortzettel", version: 1, stand: "", einstellungen: {}, stufen: [], listen: [], orte: [] };
  }

  /** Prueft und normalisiert eine eigene Datei; wirft bei fremdem oder neuerem Format. */
  function PruefeDaten(roh) {
    if (!roh || roh.format !== "digitaler-fundortzettel" || !Array.isArray(roh.stufen)) throw new Error("Das ist keine Datei des digitalen Fundortzettels.");
    if (roh.version > 1) throw new Error("Die Datei stammt aus einer neueren Programmversion.");

    var daten = ErzeugeLeereDaten();
    daten.stand = String(roh.stand || "");
    daten.einstellungen = roh.einstellungen && typeof roh.einstellungen === "object" ? roh.einstellungen : {};
    daten.stufen = roh.stufen.map(NormalisiereStufe);
    daten.listen = (Array.isArray(roh.listen) ? roh.listen : []).map(function(l) {
      return { id: String(l.id || ErzeugeId()), name: String(l.name || "Liste"), fundort: String(l.fundort || ""), minerale: (l.minerale || []).map(String) };
    });
    daten.orte = (Array.isArray(roh.orte) ? roh.orte : []).map(NormalisiereOrt).filter(Boolean);
    return daten;
  }

  return {
    Klein: Klein, FindeMineral: FindeMineral, IstMineral: IstMineral, GetSchluessel: GetSchluessel, IstGleichesMineral: IstGleichesMineral,
    GetVorschlaege: GetVorschlaege, LeseMinerale: LeseMinerale, SchreibeMinerale: SchreibeMinerale, GetNaechsteNummer: GetNaechsteNummer,
    NormalisiereStufe: NormalisiereStufe, ErzeugeId: ErzeugeId, GibWeg: GibWeg, PasstFundort: PasstFundort, GetBestand: GetBestand,
    GetFotoStamm: GetFotoStamm, GetFotoName: GetFotoName, PasstFotoName: PasstFotoName, FindeStufeZuDatei: FindeStufeZuDatei,
    GetDoppelte: GetDoppelte, ErzeugeSuchtext: ErzeugeSuchtext, LeseAngebot: LeseAngebot, GleicheAb: GleicheAb, LeseCsv: LeseCsv,
    LeseFremdesJson: LeseFremdesJson, FELDER: FELDER, OrdneSpalten: OrdneSpalten, WandleTabelle: WandleTabelle, SchreibeCsv: SchreibeCsv,
    LeseKoordinaten: LeseKoordinaten, SchreibeKoordinaten: SchreibeKoordinaten, ZerlegeFundort: ZerlegeFundort, LeseWikidata: LeseWikidata,
    FindeOrtstreffer: FindeOrtstreffer, VerorteFundort: VerorteFundort, ErzeugeVerzeichnis: ErzeugeVerzeichnis, LeseTabellenorte: LeseTabellenorte,
    ErzeugeLeereDaten: ErzeugeLeereDaten, PruefeDaten: PruefeDaten
  };
}

if (typeof module !== "undefined") module.exports = ErzeugeKern;
