// Digitaler Fundortzettel – Fundortkarte und Ortssuche
// SPDX-License-Identifier: GPL-3.0-or-later

var KARTENSTIL = "https://tiles.openfreemap.org/styles/liberty";
var WIKIDATA = "https://www.wikidata.org/w/api.php";
var PUNKTABSTAND = 44;

var ortIndex = new Map(), karte = null, kartenFehler = "", kartenPunkte = [], gezeigtePunkte = "", setzMarke = null;

// Zustand der Seitenleiste: liste | orte | setzen | suche | vorschlaege
var leiste = { art: "liste" }, ortssuche = null;

function BaueOrtIndex() { ortIndex = new Map(daten.orte.map(function(o) { return [kern.Klein(o.fundort), o]; })); }
function GetOrt(fundort) { return ortIndex.get(kern.Klein(fundort)); }

/** Fasst Stufen nach Fundort zusammen, die groessten zuerst. */
function GetFundorte(stufen) {
  var gruppen = new Map();

  stufen.forEach(function(s) {
    var schluessel = kern.Klein(s.fundort);
    if (!schluessel) return;
    if (!gruppen.has(schluessel)) gruppen.set(schluessel, { fundort: s.fundort, stufen: [], ort: ortIndex.get(schluessel) });
    gruppen.get(schluessel).stufen.push(s);
  });

  return Array.from(gruppen.values()).sort(function(a, b) { return b.stufen.length - a.stufen.length || a.fundort.localeCompare(b.fundort, "de"); });
}

/** Setzt oder entfernt Positionen; neue ersetzen alte desselben Fundorts. */
function SetzeOrte(neue, entfernte) {
  var weg = new Set(neue.map(function(o) { return kern.Klein(o.fundort); }).concat((entfernte || []).map(kern.Klein)));
  Aendere(function() { daten.orte = daten.orte.filter(function(o) { return !weg.has(kern.Klein(o.fundort)); }).concat(neue); });
}

// ── Karte ──────────────────────────────────────────────────────────────────

/** Startet das mitgelieferte Kartenprogramm erst, wenn die Karte zum ersten Mal gebraucht wird. */
function LadeKartenprogramm() {
  if (window.maplibregl) return;
  var skript = document.createElement("script");
  skript.textContent = El("kartenprogramm").textContent;
  document.head.appendChild(skript);
}

/** Stil ohne Netz: nur die mitgelieferten Umrisse der Laender. */
function GetNotstil() {
  var linien = UMRISSE.map(function(d) {
    var x = 0, y = 0, punkte = [];
    for (var i = 0; i < d.length; i += 2) { x += d[i]; y += d[i + 1]; punkte.push([x / 10, y / 10]); }
    return punkte;
  });

  return {
    version: 8,
    sources: { umrisse: { type: "geojson", data: { type: "Feature", properties: {}, geometry: { type: "MultiLineString", coordinates: linien } } } },
    layers: [{ id: "grund", type: "background", paint: { "background-color": "#eef1ee" } }, { id: "umrisse", type: "line", source: "umrisse", paint: { "line-color": "#8d8672", "line-width": 1 } }]
  };
}

/** Holt den Kartenstil und stellt die Beschriftung auf deutsche Namen um; ohne Netz null. */
async function HoleStil() {
  try {
    var antwort = await fetch(KARTENSTIL, { signal: AbortSignal.timeout(8000) });
    if (!antwort.ok) return null;
    var stil = await antwort.json();

    stil.layers.forEach(function(ebene) {
      var text = ebene.layout && ebene.layout["text-field"];
      if (text && JSON.stringify(text).indexOf("name") !== -1) ebene.layout["text-field"] = ["coalesce", ["get", "name:de"], ["get", "name:latin"], ["get", "name"]];
    });
    return stil;
  } catch (e) { return null; }
}

/** Legt die Karte einmalig an; ohne WebGL bleibt die Liste benutzbar. */
function StarteKarte() {
  if (karte || kartenFehler) return;

  try {
    LadeKartenprogramm();
    karte = new maplibregl.Map({
      container: "kartenbild", style: GetNotstil(), center: [11, 48], zoom: 2, maxZoom: 18, renderWorldCopies: false, dragRotate: false, attributionControl: { compact: false },
      locale: { "NavigationControl.ZoomIn": "Vergrößern", "NavigationControl.ZoomOut": "Verkleinern", "Map.Title": "Fundortkarte", "Marker.Title": "Position", "AttributionControl.ToggleAttribution": "Quellen" }
    });
  } catch (e) {
    karte = null;
    kartenFehler = "Dieser Browser kann die Karte nicht zeichnen. Positionen lassen sich trotzdem eintragen.";
    El("kartenhinweis").textContent = kartenFehler;
    return;
  }

  karte.touchZoomRotate.disableRotation();
  karte.addControl(new maplibregl.NavigationControl({ showCompass: false }), "top-right");
  karte.on("moveend", ZeichnePunkte);
  karte.on("resize", ZeichnePunkte);
  karte.on("click", function(e) { if (leiste.art === "setzen") SetzeMarke(e.lngLat.lat, e.lngLat.lng, true); });
  LadeGrundkarte();
}

async function LadeGrundkarte() {
  var stil = await HoleStil();
  El("kartenhinweis").textContent = stil ? "" : "Kein Netz: Die Karte zeigt nur Ländergrenzen. ";

  if (stil) { karte.setStyle(stil, { diff: false }); return; }
  var knopf = document.createElement("button");
  knopf.type = "button";
  knopf.className = "link";
  knopf.textContent = "Noch einmal versuchen";
  knopf.onclick = LadeGrundkarte;
  El("kartenhinweis").appendChild(knopf);
}

/** Buendelt nahe Punkte zu Kreisen und zeichnet sie als Knoepfe. */
function ZeichnePunkte() {
  if (!karte) return;
  kartenPunkte.forEach(function(p) { p.remove(); });
  kartenPunkte = [];

  var buendel = [];
  if (leiste.art !== "setzen") GetFundorte(FiltereStufen()).forEach(function(f) {
    if (!f.ort) return;
    var stelle = karte.project([f.ort.lon, f.ort.lat]);
    var nah = buendel.find(function(b) { return Math.hypot(b.x - stelle.x, b.y - stelle.y) < PUNKTABSTAND; });
    if (nah) nah.orte.push(f); else buendel.push({ x: stelle.x, y: stelle.y, orte: [f] });
  });

  // Nur zeichnen, was im Bild liegt
  var breite = karte.getContainer().clientWidth, hoehe = karte.getContainer().clientHeight;
  buendel.filter(function(b) { return b.x > -60 && b.y > -60 && b.x < breite + 60 && b.y < hoehe + 60; }).forEach(function(b) {
    var anzahl = b.orte.reduce(function(summe, f) { return summe + f.stufen.length; }, 0), einzeln = b.orte.length === 1;
    var knopf = document.createElement("button"), titel = einzeln ? b.orte[0].fundort : b.orte.length + " Fundorte";

    knopf.type = "button";
    knopf.className = einzeln ? "nadel" + (b.orte[0].ort.genau ? "" : " ungefaehr") + (anzahl === 1 ? " einzelstueck" : "") : "buendel";
    if (!einzeln) knopf.style.width = knopf.style.height = Math.min(64, 34 + Math.log2(anzahl) * 4) + "px";
    knopf.innerHTML = "<span>" + anzahl + "</span>";
    knopf.title = titel + ", " + anzahl + (anzahl === 1 ? " Stufe" : " Stufen") + (einzeln && !b.orte[0].ort.genau ? ", ungefähre Lage" : "");
    knopf.setAttribute("aria-label", knopf.title);
    knopf.onclick = function(e) { e.stopPropagation(); OeffneBuendel(b.orte); };

    // Kreise sitzen im Schwerpunkt, Nadeln mit der Spitze auf dem Fundort
    var lon = 0, lat = 0;
    b.orte.forEach(function(f) { lon += f.ort.lon / b.orte.length; lat += f.ort.lat / b.orte.length; });
    kartenPunkte.push(new maplibregl.Marker({ element: knopf, anchor: einzeln ? "bottom" : "center" }).setLngLat([lon, lat]).addTo(karte));
  });
}

/** Zoomt so, dass alle Fundorte zu sehen sind. */
function ZeigeAusschnitt(orte, sofort) {
  if (!karte || !orte.length) return;
  var rahmen = new maplibregl.LngLatBounds();
  orte.forEach(function(o) { rahmen.extend([o.lon, o.lat]); });
  karte.fitBounds(rahmen, { padding: 60, maxZoom: 11, duration: sofort ? 0 : 600 });
}

/** Buendel anklicken: hineinzoomen, bis sich nichts mehr trennt, dann die Fundorte auflisten. */
function OeffneBuendel(orte) {
  var rahmen = new maplibregl.LngLatBounds();
  orte.forEach(function(f) { rahmen.extend([f.ort.lon, f.ort.lat]); });
  var weite = Math.max(rahmen.getEast() - rahmen.getWest(), rahmen.getNorth() - rahmen.getSouth());

  leiste = { art: "orte", fundorte: orte.map(function(f) { return kern.Klein(f.fundort); }) };
  ZeigeLeiste();
  if (orte.length > 1 && weite > 0.0005) karte.fitBounds(rahmen, { padding: 90, maxZoom: 16 });
  if (window.innerWidth < 860) El("kartenleiste").scrollIntoView({ behavior: "smooth", block: "nearest" });
}

// ── Seite und Seitenleiste ─────────────────────────────────────────────────

function ZeigeKarte() {
  El("karten-suche").value = El("suche").value;
  El("karten-filter").innerHTML = BaueFilter();
  StarteKarte();
  if (karte) karte.resize();

  // Neuer Treffersatz: Ausschnitt anpassen, sonst den gewaehlten behalten
  var orte = GetFundorte(FiltereStufen()).filter(function(f) { return f.ort; }).map(function(f) { return f.ort; });
  var kennung = orte.map(function(o) { return o.lat + "," + o.lon; }).sort().join("|");
  var neu = kennung !== gezeigtePunkte;
  gezeigtePunkte = kennung;
  if (neu && leiste.art !== "setzen" && leiste.art !== "vorschlaege" && !leiste.behalte) ZeigeAusschnitt(orte, true);
  leiste.behalte = false;

  ZeichnePunkte();
  ZeigeLeiste();
}

function ZeigeLeiste() {
  var feld = El("kartenleiste");
  if (leiste.art === "setzen") { ZeigeSetzen(feld); return; }
  if (leiste.art === "suche") { ZeigeSuchlauf(feld); return; }
  if (leiste.art === "vorschlaege") { ZeigeVorschlaege(feld); return; }

  var alle = GetFundorte(FiltereStufen());
  if (leiste.art === "orte") {
    var gewaehlt = alle.filter(function(f) { return leiste.fundorte.indexOf(kern.Klein(f.fundort)) !== -1; });
    if (gewaehlt.length === 1) { ZeigeFundort(feld, gewaehlt[0]); return; }
    if (gewaehlt.length) { feld.innerHTML = '<button type="button" class="link" data-karte="liste">Alle Fundorte</button><h3>' + gewaehlt.length + " Fundorte</h3>" + BaueOrtsliste(gewaehlt); return; }
    leiste = { art: "liste" };
  }

  var ohne = alle.filter(function(f) { return !f.ort; }), mit = alle.filter(function(f) { return f.ort; });
  feld.innerHTML = !alle.length ? "<p>" + (daten.stufen.length ? "Kein Fundort passt zu Suche und Filter." : "Sobald du Stufen mit Fundort erfasst, erscheinen sie hier.") + "</p>"
    : (ohne.length ? "<h3>" + ohne.length + " ohne Position</h3>" + '<p class="leise">Die automatische Suche nutzt das mitgelieferte Fundstellenverzeichnis und braucht kein Netz. Bei Wikidata steht mehr, dorthin gehen dann aber die Namen dieser Fundorte. Einzeln setzt du sie per Klick auf den Namen.</p>'
      + '<div class="knoepfe"><button type="button" class="haupt" data-karte="suchen">Automatisch suchen</button><button type="button" data-karte="online">Bei Wikidata suchen</button></div>' + BaueOrtsliste(ohne) : "")
      + (mit.length ? "<h3>" + mit.length + " auf der Karte</h3>" + BaueOrtsliste(mit) : "");
}

function BaueOrtsliste(orte) {
  return '<div class="ortsliste">' + orte.slice(0, 300).map(function(f) {
    return '<button type="button" data-fundort="' + Esc(f.fundort) + '"><span>' + Esc(f.fundort) + "</span><b>" + f.stufen.length + "</b></button>";
  }).join("") + (orte.length > 300 ? '<p class="leise">und ' + (orte.length - 300) + " weitere. Grenze sie mit der Suche ein.</p>" : "") + "</div>";
}

/** Ein Fundort mit seinen Stufen. */
function ZeigeFundort(feld, f) {
  var stufen = f.stufen.slice().sort(function(a, b) { return (a.minerale[0] || { name: "" }).name.localeCompare((b.minerale[0] || { name: "" }).name, "de"); });

  feld.innerHTML = '<button type="button" class="link" data-karte="liste">Alle Fundorte</button><h3>' + Esc(f.fundort) + "</h3>"
    + '<p class="leise">' + stufen.length + (stufen.length === 1 ? " Stufe" : " Stufen") + (f.ort ? " · " + kern.SchreibeKoordinaten(f.ort) + (f.ort.genau ? "" : " · ungefähre Lage") : "") + "</p>"
    + '<div class="knoepfe"><button type="button" data-karte="setzen">' + (f.ort ? "Position ändern" : "Position setzen") + "</button>" + (f.ort ? '<button type="button" data-karte="entfernen">Position entfernen</button>' : "") + "</div>"
    + '<div class="ortsliste">' + stufen.slice(0, 200).map(function(s) {
      var name = s.minerale[0] ? s.minerale[0].name + (s.minerale[0].unsicher ? " ?" : "") : "ohne Mineral";
      return '<button type="button" data-stufe="' + Esc(s.id) + '"' + (s.anzahl ? "" : ' class="leer"') + '><i class="bild">' + (s.fotos.length ? '<img alt="" data-klein="' + Esc(s.fotos[0].datei) + '">' : GetZeichnung(s)) + "</i><span>" + Esc(name) + (s.anzahl ? "" : " (weggegeben)") + "</span><small>" + Esc(s.nr) + "</small></button>";
    }).join("") + (stufen.length > 200 ? '<p class="leise">und ' + (stufen.length - 200) + " weitere in der Sammlung.</p>" : "") + "</div>";
  LadeVorschaubilder(feld);
}

// ── Position von Hand ──────────────────────────────────────────────────────

function BeginneSetzen(fundort) {
  var ort = GetOrt(fundort);
  leiste = { art: "setzen", fundort: fundort, genau: ort ? ort.genau : true, lat: ort ? ort.lat : null, lon: ort ? ort.lon : null };
  ZeichnePunkte();
  ZeigeLeiste();

  if (ort) {
    SetzeMarke(ort.lat, ort.lon, true);
    if (karte) karte.jumpTo({ center: [ort.lon, ort.lat], zoom: Math.max(karte.getZoom(), 9) });
  }
}

function BeendeSetzen() {
  if (setzMarke) setzMarke.remove();
  setzMarke = null;
  leiste = { art: "orte", fundorte: [kern.Klein(leiste.fundort)], behalte: true };
}

function ZeigeSetzen(feld) {
  feld.innerHTML = "<h3>" + Esc(leiste.fundort) + "</h3><p>Klicke auf die Karte. Die Nadel lässt sich danach verschieben.</p>"
    + '<div class="felder"><label><span>oder Koordinaten</span><input id="koordinaten" autocomplete="off" placeholder="46,3667; 8,1917"></label>'
    + '<label><span>oder Ort suchen (fragt Wikidata)</span><input id="ortsname" type="search" autocomplete="off" value="' + Esc(leiste.fundort) + '"></label></div>'
    + '<div class="knoepfe"><button type="button" data-karte="ortsuchen">Suchen</button></div><div id="ortstreffer" aria-live="polite"></div>'
    + '<p><label><input type="checkbox" id="ungefaehr"' + (leiste.genau ? "" : " checked") + "> Lage nur ungefähr bekannt</label></p>"
    + '<div class="knoepfe"><button type="button" class="haupt" id="ort-speichern" data-karte="speichern" disabled>Position speichern</button><button type="button" data-karte="abbrechen">Abbrechen</button></div>';

  El("koordinaten").oninput = function() {
    var stelle = kern.LeseKoordinaten(this.value);
    El("ort-speichern").disabled = !stelle;
    if (!stelle) return;
    SetzeMarke(stelle.lat, stelle.lon, false);
    if (karte) karte.jumpTo({ center: [stelle.lon, stelle.lat], zoom: Math.max(karte.getZoom(), 9) });
  };
  El("ungefaehr").onchange = function() { leiste.genau = !this.checked; };
  El("ortsname").onkeydown = function(e) { if (e.key === "Enter") { e.preventDefault(); SucheEinenOrt(); } };
}

/** Stecknadel zum Setzen und Verschieben einer Position. */
function ErzeugeSetznadel() {
  var nadel = document.createElement("div");
  nadel.className = "nadel einzelstueck";
  return nadel;
}

function SetzeMarke(lat, lon, insFeld) {
  leiste.lat = Math.round(lat * 1e6) / 1e6;
  leiste.lon = Math.round(lon * 1e6) / 1e6;
  El("ort-speichern").disabled = false;
  if (insFeld) El("koordinaten").value = kern.SchreibeKoordinaten(leiste);
  if (!karte) return;

  if (!setzMarke) {
    setzMarke = new maplibregl.Marker({ element: ErzeugeSetznadel(), anchor: "bottom", draggable: true }).setLngLat([lon, lat]).addTo(karte);
    setzMarke.on("dragend", function() { var p = setzMarke.getLngLat(); SetzeMarke(p.lat, p.lng, true); });
  }
  setzMarke.setLngLat([lon, lat]);
}

async function SucheEinenOrt() {
  var feld = El("ortstreffer"), name = El("ortsname").value;
  feld.textContent = "Suche …";

  try {
    var treffer = await kern.FindeOrtstreffer(name, FrageWikidata, LAENDER);
    if (!document.body.contains(feld)) return;
    feld.innerHTML = treffer.length ? '<div class="ortsliste">' + treffer.slice(0, 12).map(function(t) {
      return '<button type="button" data-lat="' + t.lat + '" data-lon="' + t.lon + '"><span>' + Esc(t.name) + '<br><small>' + Esc(t.hinweis) + "</small></span></button>";
    }).join("") + "</div>" : "<p>Nichts gefunden. Versuche einen kürzeren Namen oder den nächsten Ort.</p>";
  } catch (e) { feld.textContent = "Wikidata antwortet nicht. Setze die Position von Hand."; }
}

// ── Automatische Suche ─────────────────────────────────────────────────────

var verzeichnis = null;

/** Laedt das Fundstellenverzeichnis aus fundstellen.js, erst bei der ersten Suche. */
async function LadeVerzeichnis() {
  if (verzeichnis) return verzeichnis;

  await new Promise(function(fertig, fehler) {
    var skript = document.createElement("script");
    skript.src = "fundstellen.js";
    skript.onload = fertig;
    skript.onerror = function() { fehler(new Error("Neben der index.html fehlt die Datei fundstellen.js.")); };
    document.head.appendChild(skript);
  });

  var bytes = Uint8Array.from(atob(window.FUNDSTELLEN), function(z) { return z.charCodeAt(0); });
  window.FUNDSTELLEN = null;
  verzeichnis = kern.ErzeugeVerzeichnis(await new Response(new Blob([bytes]).stream().pipeThrough(new DecompressionStream("gzip"))).text());
  return verzeichnis;
}

var letzteAnfrage = 0;

/** Eine Suchanfrage an Wikidata, hoechstens 150 je Minute (erlaubt sind 200); bei Ueberlast wird gewartet. */
async function FrageWikidata(name, land) {
  var kennung = String(land || "").split("|")[0];
  var suchtext = name + " haswbstatement:P625" + (kennung ? " haswbstatement:P17=" + kennung : "");

  for (var versuch = 1; ; versuch++) {
    var pause = letzteAnfrage + 400 - Date.now();
    letzteAnfrage = Date.now() + Math.max(0, pause);
    if (pause > 0) await new Promise(function(f) { setTimeout(f, pause); });

    var antwort = await fetch(WIKIDATA + "?" + new URLSearchParams({
      action: "query", format: "json", formatversion: "2", origin: "*", generator: "search", gsrsearch: suchtext, gsrlimit: "20", gsrnamespace: "0",
      prop: "coordinates|entityterms", colimit: "max", wbetterms: "label|alias|description", wbetlanguage: "de", uselang: "de"
    }), { signal: AbortSignal.timeout(15000) });
    var ergebnis = antwort.ok ? await antwort.json() : { error: { code: antwort.status } };

    if (!ergebnis.error) return kern.LeseWikidata(ergebnis);
    if (versuch === 4) throw new Error("Wikidata: " + ergebnis.error.code);
    await new Promise(function(f) { setTimeout(f, Math.min(30, Number(antwort.headers.get("retry-after")) || versuch * 2) * 1000); });
  }
}

/** Sucht alle Fundorte ohne Position nacheinander; uebernommen wird erst nach Bestaetigung. */
async function SucheOrte(online) {
  var offene = GetFundorte(FiltereStufen()).filter(function(f) { return !f.ort; }).map(function(f) { return f.fundort; });
  var lauf = ortssuche = { gesamt: offene.length, fertig: 0, funde: [], ohne: [], abbruch: false, fehler: "" }, bekannt = new Map(), fehlschlaege = 0;
  leiste = { art: "suche" };
  ZeigeLeiste();

  var frage = FrageWikidata;
  if (!online) {
    // Kurz warten, damit die Anzeige erscheint, bevor das Verzeichnis geladen wird
    await new Promise(function(f) { setTimeout(f, 30); });
    try { frage = await LadeVerzeichnis(); } catch (e) { leiste = { art: "liste" }; ZeigeLeiste(); Melde(e.message); return; }
  }

  // Gleiche Ortsteile („Sachsen“) nur einmal abfragen
  function FrageEinmal(name, land) {
    var schluessel = name + "|" + land;
    if (!bekannt.has(schluessel)) bekannt.set(schluessel, frage(name, land).catch(function(e) { bekannt.delete(schluessel); throw e; }));
    return bekannt.get(schluessel);
  }

  for (var fundort of offene) {
    if (lauf.abbruch) break;
    try {
      var fund = await kern.VerorteFundort(fundort, FrageEinmal, LAENDER);
      if (fund) lauf.funde.push(Object.assign(fund, { fundort: fundort, nehmen: fund.sicher })); else lauf.ohne.push(fundort);
      fehlschlaege = 0;
    } catch (e) {
      lauf.ohne.push(fundort);
      if (++fehlschlaege === 3) { lauf.fehler = "Wikidata antwortet nicht mehr, die Suche wurde beendet."; break; }
    }
    lauf.fertig++;
    if (leiste.art === "suche" && online) ZeigeLeiste();
  }

  lauf.funde.sort(function(a, b) { return b.sicher - a.sicher || a.fundort.localeCompare(b.fundort, "de"); });
  leiste = { art: lauf.funde.length ? "vorschlaege" : "liste" };
  if (!lauf.funde.length) Melde(lauf.fehler || "Keinen der Fundorte gefunden. Du kannst sie einzeln setzen.");
  if (aktuelleSeite === "karte") ZeigeLeiste(); else if (lauf.funde.length) Melde(lauf.funde.length + " Fundorte gefunden. Prüfe sie unter „Karte“.");
}

function ZeigeSuchlauf(feld) {
  feld.innerHTML = "<h3>Suche Fundorte</h3><progress max=\"" + ortssuche.gesamt + '" value="' + ortssuche.fertig + '"></progress><p>' + ortssuche.fertig + " von " + ortssuche.gesamt + " geprüft, " + ortssuche.funde.length + " gefunden.</p>"
    + '<div class="knoepfe"><button type="button" data-karte="anhalten">Anhalten</button></div>';
}

function ZeigeVorschlaege(feld) {
  var gewaehlt = ortssuche.funde.filter(function(f) { return f.nehmen; }).length;

  feld.innerHTML = "<h3>" + ortssuche.funde.length + " gefunden</h3>" + (ortssuche.fehler ? "<p>" + Esc(ortssuche.fehler) + "</p>" : "")
    + '<p class="leise">Angehakt ist, was zu Land oder Nachbarorten passt. Ein Klick auf den Namen zeigt die Stelle. Prüfe vor allem die Einträge ohne Haken.' + (ortssuche.ohne.length ? " " + ortssuche.ohne.length + " ohne Treffer." : "") + "</p>"
    + '<div class="knoepfe"><button type="button" class="haupt" data-karte="uebernehmen"' + (gewaehlt ? "" : " disabled") + ">" + gewaehlt + ' übernehmen</button><button type="button" data-karte="verwerfen">Verwerfen</button></div><div class="ortsliste">'
    + ortssuche.funde.map(function(f, n) {
      return '<div class="fund"><input type="checkbox" data-fund="' + n + '"' + (f.nehmen ? " checked" : "") + ' aria-label="' + Esc(f.fundort) + ' übernehmen"><button type="button" data-zeige="' + n + '"><span>' + Esc(f.fundort) + "<br><small>" + Esc(f.name + (f.hinweis ? ", " + f.hinweis : "") + (f.genau ? "" : " · nur die Umgebung")) + "</small></span></button></div>";
    }).join("") + "</div>";
}

El("kartenleiste").onchange = function(e) {
  if (e.target.dataset.fund === undefined) return;
  var rollen = this.scrollTop;
  ortssuche.funde[e.target.dataset.fund].nehmen = e.target.checked;
  ZeigeLeiste();
  this.scrollTop = rollen;
  this.querySelector('[data-fund="' + e.target.dataset.fund + '"]').focus({ preventScroll: true });
};

El("kartenleiste").onclick = function(e) {
  var knopf = e.target.closest("button");
  if (!knopf) return;
  var d = knopf.dataset;

  if (d.stufe) { OeffneStufe(d.stufe); return; }
  if (d.lat) { SetzeMarke(Number(d.lat), Number(d.lon), true); if (karte) karte.jumpTo({ center: [Number(d.lon), Number(d.lat)], zoom: 10 }); return; }
  if (d.zeige) { ZeigeFund(ortssuche.funde[d.zeige]); return; }

  if (d.fundort) {
    var ort = GetOrt(d.fundort);
    if (!ort) { BeginneSetzen(d.fundort); return; }
    leiste = { art: "orte", fundorte: [kern.Klein(d.fundort)] };
    ZeigeLeiste();
    if (karte) karte.flyTo({ center: [ort.lon, ort.lat], zoom: Math.max(karte.getZoom(), 9) });
    return;
  }

  if (d.karte === "liste") { leiste = { art: "liste" }; ZeigeLeiste(); }
  if (d.karte === "suchen") SucheOrte(false);
  if (d.karte === "online") SucheOrte(true);
  if (d.karte === "anhalten") { ortssuche.abbruch = true; knopf.disabled = true; }
  if (d.karte === "ortsuchen") SucheEinenOrt();
  if (d.karte === "abbrechen") { BeendeSetzen(); ZeichnePunkte(); ZeigeLeiste(); }
  if (d.karte === "verwerfen") { EntferneFundmarke(); leiste = { art: "liste" }; ZeigeLeiste(); }

  if (d.karte === "setzen") BeginneSetzen(GetFundorte(daten.stufen).find(function(f) { return kern.Klein(f.fundort) === leiste.fundorte[0]; }).fundort);
  if (d.karte === "speichern") {
    var neu = { fundort: leiste.fundort, lat: leiste.lat, lon: leiste.lon, genau: leiste.genau };
    BeendeSetzen();
    SetzeOrte([neu]);
    Melde("Position gespeichert.");
  }
  if (d.karte === "entfernen") {
    var alt = ortIndex.get(leiste.fundorte[0]);
    leiste.behalte = true;
    SetzeOrte([], [alt.fundort]);
    Melde("Position entfernt.", function() { SetzeOrte([alt]); });
  }
  if (d.karte === "uebernehmen") {
    var neue = ortssuche.funde.filter(function(f) { return f.nehmen; }).map(function(f) { return { fundort: f.fundort, lat: f.lat, lon: f.lon, genau: f.genau }; });
    EntferneFundmarke();
    leiste = { art: "liste" };
    SetzeOrte(neue);
    Melde(neue.length + " Positionen übernommen.", function() { SetzeOrte([], neue.map(function(o) { return o.fundort; })); });
  }
};

function EntferneFundmarke() { if (setzMarke) setzMarke.remove(); setzMarke = null; }

function ZeigeFund(fund) {
  if (!karte) return;
  EntferneFundmarke();
  setzMarke = new maplibregl.Marker({ element: ErzeugeSetznadel(), anchor: "bottom" }).setLngLat([fund.lon, fund.lat]).addTo(karte);
  karte.jumpTo({ center: [fund.lon, fund.lat], zoom: 9 });
}

El("karten-suche").oninput = function() { El("suche").value = this.value; sichtbareAnzahl = 200; ZeigeKarte(); };
El("karten-filter").onclick = function(e) {
  var knopf = e.target.closest("[data-filter]");
  if (knopf) { aktuellerFilter = knopf.dataset.filter; ZeigeKarte(); }
};
