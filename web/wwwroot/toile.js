// Dessin 2D : chaque « Bitmap » du jeu est une toile de la page ; la toile 0 est l'interface affichée.
const T = [], libres = [], teintes = new Map();
const css = c => { let s = teintes.get(c); if (!s) { if (teintes.size > 4000) teintes.clear(); s = `rgba(${c >> 16 & 255},${c >> 8 & 255},${c & 255},${(c >>> 24) / 255})`; teintes.set(c, s); } return s; };
// Largeurs accordées à celles de la police de la version Windows.
export const POLICES = [{ nom: '500 100px Courant', k: 1 }, { nom: '600 100px Titre', k: .95 }];
const police = (x, no, t) => { const c = no * 1000 + t; if (x.pol !== c) { x.pol = c; x.c.font = POLICES[no].nom.replace('100px', t * POLICES[no].k + 'px'); } };
let mesure;
function contexte(toile, e) { const c = toile.getContext('2d'); return { t: toile, c, e, pile: 0, pol: -1 }; }
export function ecran(toile, e) { T[0] = contexte(toile, e); T[0].c.setTransform(e, 0, 0, e, 0, 0); }
// Trait net : un rectangle droit s'aligne sur les points réels de l'écran.
const net = (x, a, b) => { if (x.pile) return [a, b]; const p = Math.round(a * x.e), q = Math.max(p + 1, Math.round((a + b) * x.e)); return [p / x.e, (q - p) / x.e]; };
function chemin(c, d) { c.beginPath(); for (let i = 0; i < d.length;) switch (d[i]) { case 0: c.moveTo(d[i + 1], d[i + 2]); i += 3; break; case 1: c.lineTo(d[i + 1], d[i + 2]); i += 3; break; case 2: c.bezierCurveTo(d[i + 1], d[i + 2], d[i + 3], d[i + 4], d[i + 5], d[i + 6]); i += 7; break; case 3: c.ellipse(d[i + 1], d[i + 2], Math.abs(d[i + 3]), Math.abs(d[i + 4]), 0, d[i + 5] * Math.PI / 180, d[i + 6] * Math.PI / 180); i += 7; break; default: c.closePath(); i++; } }
let calque;
export const toile = {
  creer(w, h, e) { const t = document.createElement('canvas'); t.width = Math.max(1, Math.ceil(w * e)); t.height = Math.max(1, Math.ceil(h * e)); const x = contexte(t, e); x.w = w; x.h = h; x.c.setTransform(e, 0, 0, e, 0, 0); const i = libres.pop() ?? Math.max(1, T.length); T[i] = x; return i; },
  effacer(i) { if (i > 0 && T[i]) { T[i].t.width = T[i].t.height = 0; T[i] = null; libres.push(i); } },
  pixels(i, w, h, v) { const d = new ImageData(new Uint8ClampedArray(v.slice().buffer), w, h); T[i].c.putImageData(d, 0, 0); },
  vider(i) { const { c, t } = T[i]; c.save(); c.setTransform(1, 0, 0, 1, 0, 0); c.clearRect(0, 0, t.width, t.height); c.restore(); },
  rect(i, x, y, w, h, c, trou) { const q = T[i]; [x, w] = net(q, x, w); [y, h] = net(q, y, h); if (trou) q.c.clearRect(x, y, w, h); else { q.c.fillStyle = css(c); q.c.fillRect(x, y, w, h); } },
  trace(i, d, fond, trait, ep, rond) { const c = T[i].c; chemin(c, d); if (fond) { c.fillStyle = css(fond); c.fill(); } if (trait) { c.strokeStyle = css(trait); c.lineWidth = ep; c.lineCap = rond ? 'round' : 'butt'; c.lineJoin = rond ? 'round' : 'miter'; c.stroke(); } },
  degrade(i, d, y0, y1, a, b) { const c = T[i].c, g = c.createLinearGradient(0, y0, 0, y1); g.addColorStop(0, css(a)); g.addColorStop(1, css(b)); chemin(c, d); c.fillStyle = g; c.fill(); },
  image(i, s, x, y, w, h, teinte) { const q = T[i], o = T[s]; if (!o) return; let t = o.t; if (teinte) { calque ??= document.createElement('canvas'); calque.width = t.width; calque.height = t.height; const k = calque.getContext('2d'); k.drawImage(t, 0, 0); k.globalCompositeOperation = 'source-in'; k.fillStyle = css(teinte); k.fillRect(0, 0, t.width, t.height); t = calque; } q.c.imageSmoothingQuality = 'high'; q.c.drawImage(t, x, y, t === o.t && o.e !== 1 ? w * t.width / (o.w * o.e) : w, t === o.t && o.e !== 1 ? h * t.height / (o.h * o.e) : h); },
  texte(i, s, no, t, c, x, y) { const q = T[i]; police(q, no, t); q.c.fillStyle = css(c); q.c.fillText(s, x, y); },
  largeur(s, no, t) { mesure ??= contexte(document.createElement('canvas'), 1); police(mesure, no, t); return mesure.c.measureText(s).width; },
  sauver(i) { const x = T[i]; x.pile++; x.c.save(); }, rendre(i) { const x = T[i]; x.pile = Math.max(0, x.pile - 1); x.c.restore(); x.pol = -1; },
  decouper(i, x, y, w, h) { const c = T[i].c; c.beginPath(); c.rect(x, y, w, h); c.clip(); }, bouger(i, x, y) { T[i].c.translate(x, y); }, tourner(i, a) { T[i].c.rotate(a * Math.PI / 180); }, grossir(i, x, y) { T[i].c.scale(x, y); },
  remettre(i) { const x = T[i]; x.c.setTransform(x.e, 0, 0, x.e, 0, 0); },
};
