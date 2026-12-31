// Berechnet die Kristallformen als drehbare Körper: node Werkzeug/formen.js
// Schreibt Fundortzettel/Daten/trachten.json. Neue Form: unten in FORMEN ergänzen (Miller-Indizes und Abstand vom Mittelpunkt).
"use strict";
const fs = require("fs"), pfad = require("path");

// ---------------------------------------------------------------------------
// Vektorrechnung
// ---------------------------------------------------------------------------
const add = (a, b) => [a[0] + b[0], a[1] + b[1], a[2] + b[2]];
const sub = (a, b) => [a[0] - b[0], a[1] - b[1], a[2] - b[2]];
const mul = (a, s) => [a[0] * s, a[1] * s, a[2] * s];
const dot = (a, b) => a[0] * b[0] + a[1] * b[1] + a[2] * b[2];
const kreuz = (a, b) => [a[1] * b[2] - a[2] * b[1], a[2] * b[0] - a[0] * b[2], a[0] * b[1] - a[1] * b[0]];
const norm = a => mul(a, 1 / Math.hypot(...a));

/**
 * Reziproke Basisvektoren aus den Gitterkonstanten.
 * Liefert die Flaechennormale fuer (hkl) als h a* + k b* + l c*.
 */
function erzeugeGitter(a, b, c, alpha, beta, gamma) {
  const rad = Math.PI / 180;
  const ca = Math.cos(alpha * rad), cb = Math.cos(beta * rad), cg = Math.cos(gamma * rad), sg = Math.sin(gamma * rad);

  // Direkte Basis: a entlang x, b in der xy-Ebene
  const va = [a, 0, 0];
  const vb = [b * cg, b * sg, 0];
  const cx = c * cb;
  const cy = c * (ca - cb * cg) / sg;
  const vc = [cx, cy, Math.sqrt(c * c - cx * cx - cy * cy)];

  // Reziproke Basis
  const vol = dot(va, kreuz(vb, vc));
  const ra = mul(kreuz(vb, vc), 1 / vol), rb = mul(kreuz(vc, va), 1 / vol), rc = mul(kreuz(va, vb), 1 / vol);
  return { normale: (h, k, l) => norm(add(add(mul(ra, h), mul(rb, k)), mul(rc, l))), c: vc };
}

// ---------------------------------------------------------------------------
// Symmetrie: alle gleichwertigen Flaechen einer Form erzeugen
// ---------------------------------------------------------------------------

// Trigonal-rhomboedrisch (-3 2/m), Miller-Bravais (h k i l) mit i = -(h+k)
function formTrigonal(h, k, l) {
  const ergebnis = [];
  let [p, q] = [h, k];

  // Drehung um 120 Grad: (h,k,i) -> (k,i,h)
  for (let n = 0; n < 3; n++) {
    const i = -(p + q);
    ergebnis.push([p, q, l]);

    // Zweizaehlige Achse: (h,k,i,l) -> (k,h,i,-l)
    ergebnis.push([q, p, -l]);
    [p, q] = [q, i];
  }

  // Inversion
  const alle = ergebnis.concat(ergebnis.map(([a, b, c]) => [-a, -b, -c]));
  return eindeutig(alle);
}

// Hexagonal 6/m 2/m 2/m (fuer das Prisma genuegt das)
function formHexagonal(h, k, l) {
  const t = formTrigonal(h, k, l).concat(formTrigonal(h, k, -l));
  return eindeutig(t);
}

// Kubisch m-3m: alle Vorzeichen und Vertauschungen
function formKubisch(h, k, l) {
  const perm = [[h, k, l], [h, l, k], [k, h, l], [k, l, h], [l, h, k], [l, k, h]];
  const alle = [];
  perm.forEach(([a, b, c]) => [1, -1].forEach(s1 => [1, -1].forEach(s2 => [1, -1].forEach(s3 => alle.push([a * s1, b * s2, c * s3])))));
  return eindeutig(alle);
}

// Monoklin 2/m (b-Achse): (h,k,l), (h,-k,l), (-h,-k,-l), (-h,k,-l)
function formMonoklin(h, k, l) {
  return eindeutig([[h, k, l], [h, -k, l], [-h, -k, -l], [-h, k, -l]]);
}

// Tetragonal 4/m 2/m 2/m: h,k vertauschen, alle Vorzeichen
function formTetragonal(h, k, l) {
  const alle = [];
  [[h, k], [k, h]].forEach(([a, b]) => [1, -1].forEach(s1 => [1, -1].forEach(s2 => [1, -1].forEach(s3 => alle.push([a * s1, b * s2, l * s3])))));
  return eindeutig(alle);
}

// Orthorhombisch 2/m 2/m 2/m: alle Vorzeichen
function formOrthorhombisch(h, k, l) {
  const alle = [];
  [1, -1].forEach(a => [1, -1].forEach(b => [1, -1].forEach(c => alle.push([h * a, k * b, l * c]))));
  return eindeutig(alle);
}

function eindeutig(liste) {
  const gesehen = new Set();
  return liste.filter(v => {
    const s = v.join(',');
    if (gesehen.has(s)) return false;
    gesehen.add(s);
    return true;
  });
}

// ---------------------------------------------------------------------------
// Polyeder aus Halbraeumen n.x <= d
// ---------------------------------------------------------------------------
function erzeugePolyeder(ebenen) {
  const eps = 1e-7;
  const ecken = [];

  // Jede Dreierkombination von Ebenen schneiden
  for (let i = 0; i < ebenen.length; i++) for (let j = i + 1; j < ebenen.length; j++) for (let k = j + 1; k < ebenen.length; k++) {
    const [a, b, c] = [ebenen[i], ebenen[j], ebenen[k]];
    const det = dot(a.n, kreuz(b.n, c.n));
    if (Math.abs(det) < 1e-9) continue;

    const p = mul(add(add(mul(kreuz(b.n, c.n), a.d), mul(kreuz(c.n, a.n), b.d)), mul(kreuz(a.n, b.n), c.d)), 1 / det);

    // Nur Punkte innerhalb aller Halbraeume
    if (ebenen.every(e => dot(e.n, p) <= e.d + eps)) {
      if (!ecken.some(q => Math.hypot(...sub(p, q)) < 1e-6)) ecken.push(p);
    }
  }

  // Flaechen: Ecken je Ebene sammeln und im Kreis sortieren
  const flaechen = [];
  ebenen.forEach(e => {
    const auf = ecken.filter(p => Math.abs(dot(e.n, p) - e.d) < 1e-6);
    if (auf.length < 3) return;

    const mitte = mul(auf.reduce(add, [0, 0, 0]), 1 / auf.length);
    const u = norm(sub(auf[0], mitte));
    const v = kreuz(e.n, u);
    auf.sort((p, q) => Math.atan2(dot(sub(p, mitte), v), dot(sub(p, mitte), u)) - Math.atan2(dot(sub(q, mitte), v), dot(sub(q, mitte), u)));
    flaechen.push({ n: e.n, punkte: auf, mitte });
  });
  return flaechen;
}

// ---------------------------------------------------------------------------
// Weitere Symmetrien
// ---------------------------------------------------------------------------

// Pyritklasse m-3: zyklisch vertauschen, alle Vorzeichen
function formPyrit(h, k, l) {
  return eindeutig([[h, k, l], [l, h, k], [k, l, h]].flatMap(([a, b, c]) => formOrthorhombisch(a, b, c)));
}

// Tetraeder: jede zweite Oktaederfläche
function formTetraeder() { return [[1, 1, 1], [-1, -1, 1], [-1, 1, -1], [1, -1, -1]]; }

function einzeln(h, k, l) { return [[h, k, l]]; }

/** Flächen einer Form mit ihrem Abstand vom Mittelpunkt. */
function form(gitter, symmetrie, hkl, d) { return symmetrie(...hkl).map(m => ({ n: gitter.normale(...m), d })); }

// ---------------------------------------------------------------------------
// Zwillinge
// ---------------------------------------------------------------------------
const drehe = (v, achse, grad) => {
  const a = norm(achse), w = grad * Math.PI / 180;
  return add(add(mul(v, Math.cos(w)), mul(kreuz(a, v), Math.sin(w))), mul(a, dot(a, v) * (1 - Math.cos(w))));
};
const spiegle = (v, n) => sub(v, mul(n, 2 * dot(v, n)));

/** Durchdringungszwilling: derselbe Körper mehrfach um eine Achse gedreht. */
function durchdringe(ebenen, achse, winkel) { return winkel.map(w => ebenen.map(e => ({ n: drehe(e.n, achse, w), d: e.d }))); }

/** Berührungszwilling: halber Körper und sein Spiegelbild an der Zwillingsebene. */
function verwachse(ebenen, n) {
  const halb = ebenen.concat([{ n: norm(n), d: 0, naht: true }]);
  return [halb, halb.map(e => ({ ...e, n: spiegle(e.n, norm(n)) }))];
}

// ---------------------------------------------------------------------------
// Körper für die Anzeige: Flächen und Kanten im Bildsystem (z nach oben)
// ---------------------------------------------------------------------------

/** Teil der Strecke p-q, der außerhalb des Körpers liegt; der verdeckte Rest eines Zwillings ist nicht zu sehen. */
function schneideAus(strecken, ebenen) {
  return strecken.flatMap(([p, q]) => {
    let von = 0, bis = 1;
    for (const e of ebenen) {
      const a = dot(e.n, p) - (e.d - 1e-5), b = dot(e.n, q) - (e.d - 1e-5);
      if (a >= 0 && b >= 0) return [[p, q]];
      if (a > 0) von = Math.max(von, a / (a - b)); else if (b > 0) bis = Math.min(bis, a / (a - b));
    }
    if (von >= bis - 1e-6) return [[p, q]];
    const bei = t => add(p, mul(sub(q, p), t)), rest = [];
    if (von > 1e-6) rest.push([p, bei(von)]);
    if (bis < 1 - 1e-6) rest.push([bei(bis), q]);
    return rest;
  });
}

/** Schnittlinie zweier Flächen verschiedener Körper, dort laufen die einspringenden Kanten. */
function schneideFlaechen(f, g) {
  const r = kreuz(f.n, g.n);
  if (Math.hypot(...r) < 1e-6) return [];
  const df = dot(f.n, f.punkte[0]), dg = dot(g.n, g.punkte[0]), rr = dot(r, r);
  const p = mul(add(mul(kreuz(g.n, r), df), mul(kreuz(r, f.n), dg)), 1 / rr);
  let von = -100, bis = 100;

  for (const x of [f, g]) x.punkte.forEach((a, i) => {
    // Nach innen zeigende Normale der Flächenkante
    const innen = kreuz(x.n, sub(x.punkte[(i + 1) % x.punkte.length], a));
    const s = dot(innen, sub(x.mitte, a)) < 0 ? -1 : 1, steigung = s * dot(innen, r), wert = s * dot(innen, sub(p, a));
    if (Math.abs(steigung) < 1e-9) { if (wert < -1e-7) von = 1, bis = 0; return; }
    const t = -wert / steigung;
    if (steigung > 0) von = Math.max(von, t); else bis = Math.min(bis, t);
  });
  return bis - von > 1e-5 ? [[add(p, mul(r, von)), add(p, mul(r, bis))]] : [];
}

function erzeugeKoerper(koerper, hochAchse, mitNaht) {
  const z = norm(hochAchse);
  const x = mul(Math.abs(z[0]) < 0.9 ? norm(kreuz([1, 0, 0], z)) : norm(kreuz([0, 1, 0], z)), -1), y = kreuz(z, x);
  const teile = koerper.map(ebenen => {
    const naehte = ebenen.filter(e => e.naht);
    return { ebenen, flaechen: erzeugePolyeder(ebenen).filter(f => !naehte.some(e => dot(e.n, f.n) > 0.99999 && Math.abs(dot(e.n, f.mitte) - e.d) < 1e-6)) };
  });

  // Kanten jedes Teils, ohne die Stücke im Inneren der anderen Teile
  let kanten = [];
  teile.forEach((t, i) => {
    let strecken = t.flaechen.flatMap(f => f.punkte.map((p, n) => [p, f.punkte[(n + 1) % f.punkte.length]]));
    teile.forEach((u, j) => {
      if (i === j) return;
      strecken = schneideAus(strecken, u.ebenen);
      if (j > i) strecken = strecken.concat(t.flaechen.flatMap(f => u.flaechen.flatMap(g => schneideFlaechen(f, g))));
    });
    kanten = kanten.concat(strecken);
  });

  // Zwillingsnähte auf Grund- und Deckfläche: Linien durch die Mitte zwischen gegenüberliegenden Ecken
  if (mitNaht) teile[0].flaechen.filter(f => Math.abs(dot(f.n, z)) > 0.999).forEach(f => f.punkte.slice(0, 3).forEach((p, i) => kanten.push([p, f.punkte[i + 3]])));

  const punkte = teile.flatMap(t => t.flaechen.flatMap(f => f.punkte));
  const mitte = [0, 1, 2].map(i => (Math.min(...punkte.map(p => p[i])) + Math.max(...punkte.map(p => p[i]))) / 2);
  const radius = Math.max(...punkte.map(p => Math.hypot(...sub(p, mitte))));
  const runde = v => v.map(w => Math.round(w * 1e4) / 1e4 + 0);
  const ort = p => { const q = mul(sub(p, mitte), 1 / radius); return runde([dot(q, x), dot(q, y), dot(q, z)]); };

  const gesehen = new Set();
  return {
    flaechen: teile.flatMap(t => t.flaechen.map(f => f.punkte.map(ort))),
    kanten: kanten.map(k => k.map(ort)).filter(([a, b]) => {
      const s = [a.join(), b.join()].sort().join("|");
      if (gesehen.has(s) || a.join() === b.join()) return false;
      gesehen.add(s);
      return true;
    })
  };
}

// ---------------------------------------------------------------------------
// Achsenverhältnisse
// ---------------------------------------------------------------------------
const kub = erzeugeGitter(1, 1, 1, 90, 90, 90);
const kalk = erzeugeGitter(1, 1, 0.8543, 90, 90, 120);
const ortho = erzeugeGitter(8.56, 12.96, 7.21, 90, 116.0, 90);
const zirkon = erzeugeGitter(1, 1, 0.6404, 90, 90, 90);
const scheel = erzeugeGitter(1, 1, 1.5355, 90, 90, 90);
const epid = erzeugeGitter(8.93, 5.75, 10.15, 90, 114.9, 90);
const titan = erzeugeGitter(0.7547, 1, 0.8543, 90, 119.72, 90);
const apat = erzeugeGitter(1, 1, 0.734, 90, 90, 120);
const turm = erzeugeGitter(1, 1, 0.4477, 90, 90, 120);
const anat = erzeugeGitter(1, 1, 2.514, 90, 90, 90);
const heul = erzeugeGitter(0.4035, 1, 0.8585, 90, 91.4, 90);
const laum = erzeugeGitter(14.75, 13.10, 7.55, 90, 112, 90);
const quar = erzeugeGitter(1, 1, 1.1, 90, 90, 120);
const bary = erzeugeGitter(0.8152, 1, 1.3136, 90, 90, 90);
const natr = erzeugeGitter(0.9785, 1, 0.3536, 90, 90, 90);
const schwef = erzeugeGitter(0.8131, 1, 1.9034, 90, 90, 90);
const topas = erzeugeGitter(0.5285, 1, 0.4770, 90, 90, 90);
const gips = erzeugeGitter(0.6895, 1, 0.4134, 90, 99.3, 90);
const staur = erzeugeGitter(0.4734, 1, 0.6828, 90, 90, 90);
const arag = erzeugeGitter(0.6224, 1, 0.7206, 90, 90, 90);

const wuerfel = form(kub, formKubisch, [1, 0, 0], 1);
const oktaeder = form(kub, formKubisch, [1, 1, 1], 1);
const gipstafel = [...form(gips, formMonoklin, [0, 1, 0], 0.42), ...form(gips, formMonoklin, [1, 1, 0], 1), ...form(gips, formMonoklin, [1, 1, 1], 1.75)];
const gipsNaht = gips.normale(1, 0, 0);

// id, Name, System, Minerale, Teilkörper, Hochachse, Drehung, Neigung, Naht zeichnen. Allgemeine Formen zuerst, dann typische Trachten, dann Zwillinge.
const FORMEN = [
  ["wuerfel", "Würfel", "kubisch", "Fluorit,Halit,Pyrit,Analcim,Galenit", [wuerfel], [0, 0, 1], 25, 22],
  ["oktaeder", "Oktaeder", "kubisch", "Magnetit,Fluorit,Spinell,Cuprit,Diamant,Gold", [oktaeder], [0, 0, 1], 20, 16],
  ["rhombendodekaeder", "Rhombendodekaeder", "kubisch", "Granat,Almandin,Andradit,Grossular,Pyrop,Spessartin,Uwarowit,Sodalith,Magnetit", [form(kub, formKubisch, [1, 1, 0], 1)], [0, 0, 1], 20, 18],
  ["ikositetraeder", "Ikositetraeder", "kubisch", "Analcim,Granat,Leucit,Almandin,Andradit,Spessartin", [form(kub, formKubisch, [1, 1, 2], 1)], [0, 0, 1], 25, 18],
  ["pentagondodekaeder", "Pentagondodekaeder", "kubisch", "Pyrit,Cobaltin", [form(kub, formPyrit, [2, 1, 0], 1)], [0, 0, 1], 25, 18],
  ["tetraeder", "Tetraeder", "kubisch", "Tetraedrit,Tennantit,Sphalerit,Helvin", [form(kub, formTetraeder, [], 1)], [-1, -1, -1], 20, 18],
  ["kuboktaeder", "Würfel mit Oktaeder", "kubisch", "Galenit,Fluorit,Pyrit,Silber", [[...wuerfel, ...form(kub, formKubisch, [1, 1, 1], 1.22)]], [0, 0, 1], 22, 18],
  ["rhomboeder", "Rhomboeder", "trigonal", "Calcit,Dolomit,Siderit,Chabasit,Rhodochrosit", [form(kalk, formTrigonal, [1, 0, 1], 1)], kalk.c, 0, 55],
  ["flachesRhomboeder", "flaches Rhomboeder", "trigonal", "Calcit", [form(kalk, formTrigonal, [0, 1, 2], 1)], kalk.c, 20, 30],
  ["skalenoeder", "Skalenoeder", "trigonal", "Calcit,Rhodochrosit", [form(kalk, formTrigonal, [2, 1, 1], 1)], kalk.c, 20, 14],
  ["saeuleBasis", "Prisma mit Basis (säulig)", "trigonal", "Calcit", [[...form(kalk, formHexagonal, [1, 0, 0], 1), ...form(kalk, formHexagonal, [0, 0, 1], 1.5)]], kalk.c, 20, 22],
  ["tafelig", "Prisma mit Basis (tafelig)", "trigonal", "Calcit,Hämatit", [[...form(kalk, formHexagonal, [1, 0, 0], 1), ...form(kalk, formHexagonal, [0, 0, 1], 0.32)]], kalk.c, 20, 28],
  ["saeuleFlachRhomboeder", "Prisma mit flachem Rhomboeder", "trigonal", "Calcit", [[...form(kalk, formHexagonal, [1, 0, 0], 1), ...form(kalk, formTrigonal, [0, 1, 2], 1.32)]], kalk.c, 20, 32],
  ["beryll", "sechsseitiges Prisma", "hexagonal", "Beryll,Apatit,Fluorapatit,Pyromorphit,Mimetesit,Vanadinit", [[...form(apat, formHexagonal, [1, 0, 0], 1), ...form(apat, formHexagonal, [0, 0, 1], 2.6)]], apat.c, 20, 22],
  ["molybdaen", "sechsseitige Blättchen", "hexagonal", "Molybdänit,Graphit", [[...form(apat, formHexagonal, [1, 0, 0], 1), ...form(apat, formHexagonal, [0, 0, 1], 0.12)]], apat.c, 20, 35],
  ["scheelit", "Dipyramide", "tetragonal", "Scheelit,Anatas,Powellit", [form(scheel, formTetragonal, [1, 0, 1], 1)], [0, 0, 1], 20, 16],
  ["anatas", "tafelige Dipyramide", "tetragonal", "Anatas,Wulfenit", [[...form(anat, formTetragonal, [0, 0, 1], 0.55), ...form(anat, formTetragonal, [1, 0, 1], 1)]], [0, 0, 1], 25, 30],
  ["natrolith", "nadeliges Prisma mit Dipyramide", "orthorhombisch", "Natrolith", [[...form(natr, formOrthorhombisch, [1, 1, 0], 1), ...form(natr, formOrthorhombisch, [1, 1, 1], 5.2)]], [0, 0, 1], 25, 20],
  ["laumontit", "Prisma mit schiefer Endfläche", "monoklin", "Laumontit", [[...form(laum, formMonoklin, [1, 1, 0], 1), ...form(laum, formMonoklin, [-2, 0, 1], 2.2)]], laum.c, 25, 25],

  ["quarz", "Prisma mit Rhomboedern (Quarz)", "trigonal", "Quarz,Amethyst,Rauchquarz,Citrin", [[...form(quar, formHexagonal, [1, 0, 0], 1), ...form(quar, formHexagonal, [1, 0, 1], 1.55)]], quar.c, 20, 22],
  ["schoerl", "dreiseitiges Prisma (Turmalin)", "trigonal", "Turmalin,Schörl,Elbait,Dravit", [[
    ...[[1, 0, 0], [-1, 1, 0], [0, -1, 0]].flatMap(m => form(turm, einzeln, m, 1)), ...[[1, 1, 0], [-1, 2, 0], [-2, 1, 0], [-1, -1, 0], [1, -2, 0], [2, -1, 0]].flatMap(m => form(turm, einzeln, m, 1.32)),
    ...[[1, 0, 1], [-1, 1, 1], [0, -1, 1]].flatMap(m => form(turm, einzeln, m, 2.6)), { n: [0, 0, -1], d: 2.6 }]], turm.c, 15, 38],
  ["malakon", "Prisma mit Dipyramide (Zirkon)", "tetragonal", "Zirkon,Rutil,Kassiterit", [[...form(zirkon, formTetragonal, [1, 0, 0], 1), ...form(zirkon, formTetragonal, [1, 1, 1], 2.2)]], [0, 0, 1], 20, 18],
  ["schwerspat", "tafelig (Baryt)", "orthorhombisch", "Baryt,Coelestin", [[...form(bary, formOrthorhombisch, [0, 0, 1], 0.32), ...form(bary, formOrthorhombisch, [1, 1, 0], 1), ...form(bary, formOrthorhombisch, [1, 0, 2], 0.62)]], [0, 0, 1], 25, 40],
  ["schwefel", "rhombische Dipyramide (Schwefel)", "orthorhombisch", "Schwefel", [[...form(schwef, formOrthorhombisch, [1, 1, 1], 1), ...form(schwef, formOrthorhombisch, [1, 1, 3], 1.62), ...form(schwef, formOrthorhombisch, [0, 0, 1], 2.05)]], [0, 0, 1], 25, 16],
  ["topas", "rhombisches Prisma (Topas)", "orthorhombisch", "Topas,Danburit", [[...form(topas, formOrthorhombisch, [1, 1, 0], 1), ...form(topas, formOrthorhombisch, [1, 2, 0], 1.27), ...form(topas, formOrthorhombisch, [1, 1, 1], 2.1), ...form(topas, formOrthorhombisch, [0, 2, 1], 2.06)]], [0, 0, 1], 60, 20],
  ["gips", "Tafel (Gips)", "monoklin", "Gips", [gipstafel], gips.c, 60, 14],
  ["titanit", "keilförmig (Titanit)", "monoklin", "Titanit", [[...form(titan, formMonoklin, [1, 1, 1], 1), ...form(titan, formMonoklin, [1, 0, 0], 1.2), ...form(titan, formMonoklin, [0, 0, 1], 1.2), ...form(titan, formMonoklin, [1, 0, 2], 1.6)]], [0, 0, 1], 90, 35],
  ["stilbit", "tafelig sargdeckelförmig (Heulandit)", "monoklin", "Heulandit", [[...form(heul, formMonoklin, [0, 1, 0], 0.45), ...form(heul, formMonoklin, [0, 0, 1], 1.0), ...form(heul, formMonoklin, [-1, 0, 1], 0.9), ...form(heul, formMonoklin, [1, 0, 1], 0.9), ...form(heul, formMonoklin, [1, 1, 0], 1.05)]], [0, 0, 1], 60, 20],
  ["orthoklas", "Orthoklas-Tracht", "monoklin", "Orthoklas,Sanidin", [[...form(ortho, formMonoklin, [0, 0, 1], 0.95), ...form(ortho, formMonoklin, [0, 1, 0], 0.62), ...form(ortho, formMonoklin, [1, 1, 0], 1.0), ...form(ortho, formMonoklin, [-1, 0, 1], 1.0), ...form(ortho, formMonoklin, [-2, 0, 1], 1.12), ...form(ortho, formMonoklin, [-1, 1, 1], 1.08)]], ortho.c, -120, 35],
  ["adular", "Adular-Tracht", "monoklin", "Adular,Orthoklas", [[...form(ortho, formMonoklin, [1, 1, 0], 1), ...form(ortho, formMonoklin, [-1, 0, 1], 1), ...form(ortho, formMonoklin, [0, 0, 1], 1.15)]], ortho.c, 150, 30],
  ["epidot", "gestreckt flächenreich (Epidot)", "monoklin", "Epidot,Allanit,Klinozoisit", [[...form(epid, formMonoklin, [0, 0, 1], 0.55), ...form(epid, formMonoklin, [1, 0, 0], 0.62), ...form(epid, formMonoklin, [-1, 0, 1], 0.62), ...form(epid, formMonoklin, [-1, 1, 1], 1.5), ...form(epid, formMonoklin, [1, 1, 0], 1.55)]], [0, 1, 0], 25, 20],

  ["fluoritzwilling", "Durchdringungszwilling (Fluorit)", "kubisch", "Fluorit", durchdringe(wuerfel, [1, 1, 1], [0, 180]), [0, 0, 1], 28, 24],
  ["spinellzwilling", "Berührungszwilling (Spinell)", "kubisch", "Spinell,Diamant,Magnetit", verwachse(oktaeder.map(e => Math.abs(dot(e.n, norm([1, 1, 1]))) > 0.999 ? { ...e, d: 0.6 } : e), [1, 1, 1]), [1, 1, 1], 15, 28],
  ["gipszwilling", "Schwalbenschwanzzwilling (Gips)", "monoklin", "Gips", verwachse(gipstafel, gipsNaht), gips.c, 75, 12],
  ["staurolithzwilling", "Kreuzzwilling (Staurolith)", "monoklin", "Staurolith", durchdringe([...form(staur, formOrthorhombisch, [1, 1, 0], 1), ...form(staur, formOrthorhombisch, [0, 1, 0], 1.45), ...form(staur, formOrthorhombisch, [0, 0, 1], 4.2)], [1, 0, 0], [0, 90]), [0, 0, 1], 60, 20],
  ["aragonitdrilling", "sechsseitiger Drilling (Aragonit)", "orthorhombisch", "Aragonit,Cerussit,Witherit", [[...form(arag, formOrthorhombisch, [1, 1, 0], 1), ...form(arag, formOrthorhombisch, [0, 1, 0], 1.02), ...form(arag, formOrthorhombisch, [0, 0, 1], 1.2)]], [0, 0, 1], 20, 38, true],
  ["phillipsit", "Zwilling (Phillipsit)", "monoklin", "Phillipsitreihe,Harmotom", [[...form(kub, formTetragonal, [1, 0, 0], 1), ...form(kub, formTetragonal, [1, 1, 1], 1.9)]], [0, 0, 1], 25, 22]
];

const winkel = (g, a, b) => Math.acos(dot(g.normale(...a), g.normale(...b))) * 180 / Math.PI;

const ergebnis = FORMEN.map(([id, name, system, minerale, koerper, hoch, drehung, neigung, mitNaht]) => ({ id, name, system, minerale: minerale.split(","), drehung, neigung, ...erzeugeKoerper(koerper, hoch, mitNaht) }));
fs.writeFileSync(pfad.join(__dirname, "../Fundortzettel/Daten/trachten.json"), "[\n" + ergebnis.map(e => JSON.stringify(e)).join(",\n") + "\n]\n");
console.log(ergebnis.length + " Formen");

// Kontrolle gegen Winkel aus der Literatur
if (process.argv[2] === "winkel") console.log({
  "Gips m:m''' (68,5)": winkel(gips, [1, 1, 0], [1, -1, 0]), "Gips l:l' (36,2)": winkel(gips, [1, 1, 1], [1, -1, 1]), "Gips n:n' (41,3)": winkel(gips, [-1, 1, 1], [-1, -1, 1]),
  "Topas m:m''' (55,7)": winkel(topas, [1, 1, 0], [1, -1, 0]), "Staurolith m:m''' (50,7)": winkel(staur, [1, 1, 0], [1, -1, 0]), "Aragonit m:m''' (63,8)": winkel(arag, [1, 1, 0], [1, -1, 0]),
  "Schwefel p:p' (73,6)": winkel(schwef, [1, 1, 1], [1, -1, 1]), "Flächen": ergebnis.map(e => e.id + " " + e.flaechen.length + "/" + e.kanten.length).join(", ")
});
