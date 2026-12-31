// Verbindung zwischen Karte und Programm. Das Programm schickt die Sammlung, die Karte schickt geänderte
// Positionen und angeklickte Stufen zurück. karte.js und kern.js stammen unverändert aus der HTML-Version.
"use strict";

var kern = ErzeugeKern(MINERALE);
var daten = kern.ErzeugeLeereDaten();
var suchtexte = new Map();
var aktuellerFilter = "sammlung", sichtbareAnzahl = 0, aktuelleSeite = "karte";
var FILTER = [["sammlung", "Sammlung"], ["abzugeben", "Abzugeben"], ["unsicher", "Unsicher"], ["weg", "Weggegeben"], ["alles", "Alles"]];

function El(id) { return document.getElementById(id); }
function Esc(text) { return String(text).replace(/[&<>"']/g, function(z) { return { "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#39;" }[z]; }); }
function Sende(nachricht) { window.chrome.webview.postMessage(nachricht); }

/** Wird aufgerufen, wenn alle Skripte geladen sind. */
function Beginne() {
  window.chrome.webview.addEventListener("message", function(e) {
    daten = kern.PruefeDaten(e.data.sammlung);
    suchtexte.clear();
    daten.stufen.forEach(function(s) { suchtexte.set(s.id, kern.ErzeugeSuchtext(s)); });
    if (typeof e.data.suche === "string") El("suche").value = e.data.suche;

    BaueOrtIndex();
    ZeigeKarte();
  });
  Sende({ art: "bereit" });
}

/** Ändert Positionen, zeigt sie an und lässt das Programm speichern. */
function Aendere(aenderung) {
  aenderung();
  BaueOrtIndex();
  ZeigeKarte();
  Sende({ art: "orte", orte: daten.orte });
}

function OeffneStufe(id) { Sende({ art: "stufe", id: id }); }

function FiltereStufen() {
  var woerter = kern.Klein(El("suche").value).split(" ").filter(Boolean);

  return daten.stufen.filter(function(s) {
    if (aktuellerFilter === "sammlung" && !s.anzahl) return false;
    if (aktuellerFilter === "abzugeben" && !s.abzugeben) return false;
    if (aktuellerFilter === "unsicher" && (!s.anzahl || !s.minerale.some(function(m) { return m.unsicher; }))) return false;
    if (aktuellerFilter === "weg" && s.anzahl && !s.abgaben.length) return false;

    var text = suchtexte.get(s.id);
    return woerter.every(function(w) { return text.indexOf(w) !== -1; });
  });
}

function BaueFilter() {
  return FILTER.map(function(f) { return '<button type="button" class="chip" data-filter="' + f[0] + '" aria-pressed="' + (f[0] === aktuellerFilter) + '">' + f[1] + "</button>"; }).join("");
}

function GetZeichnung() { return ""; }

/** Die Fotos kommen direkt aus dem Sammlungsordner. */
function LadeVorschaubilder(bereich) {
  bereich.querySelectorAll("img[data-klein]").forEach(function(bild) {
    bild.loading = "lazy";
    bild.src = "https://fotos.fundortzettel.example/" + encodeURIComponent(bild.dataset.klein);
  });
}

var meldungsUhr = 0;

/** Kurze Meldung, wahlweise mit „Rückgängig“. */
function Melde(text, rueckgaengig) {
  var feld = El("meldung");
  feld.textContent = text;

  if (rueckgaengig) {
    var knopf = document.createElement("button");
    knopf.type = "button";
    knopf.textContent = "Rückgängig";
    knopf.onclick = function() { feld.hidden = true; rueckgaengig(); };
    feld.appendChild(knopf);
  }

  feld.hidden = false;
  clearTimeout(meldungsUhr);
  meldungsUhr = setTimeout(function() { feld.hidden = true; }, rueckgaengig ? 9000 : 4000);
}
