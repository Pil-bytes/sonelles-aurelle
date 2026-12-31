// Démarrage, taille de l'écran, commandes, sauvegardes, ouvriers.
import { dotnet } from './_framework/dotnet.fghk704e21.js';
import { toile, ecran } from './toile.js?v=342ddccd59';
const $ = i => document.getElementById(i), scene = $('scene'), monde = $('monde'), ui = $('interface'), barre = document.querySelector('#corde i');
const dire = (s, p) => { $('dit').textContent = s; if (p !== undefined) barre.style.width = Math.round(p * 100) + '%'; };
const echec = s => { $('attente').hidden = false; $('attente').className = 'ko'; $('attente').style.display = ''; dire(s); };
const doigt = matchMedia('(pointer: coarse)').matches && !matchMedia('(any-pointer: fine)').matches, CLE = 'sonelles.';
let x, visible = true;

// ---- ouvriers : ceux qui taillent, et celui du son
const file = [], tailleurs = [], temps = []; let total = 0, faits = 0, musicien;
function donner() { for (const o of tailleurs) if (o.libre && file.length) { o.libre = false; o.tache = file.shift(); o.postMessage({ k: o.tache }); } }
function embaucher(reponse) { const o = new Worker(new URL('ouvrier.js?v=342ddccd59', import.meta.url), { type: 'module' }); o.onmessage = e => { if (e.data.pret) { o.libre = true; o.pret = true; } reponse?.(o, e.data); donner(); }; o.onerror = e => { console.error('ouvrier', e.message); o.mort = true; if (o.tache !== undefined) { x.Ouvriers.Recevoir(o.tache, null); o.tache = undefined; } if (tailleurs.every(t => t.mort)) while (file.length) { x.Ouvriers.Recevoir(file.shift(), null); faits++; } }; return o; }
function atelier() {
  const coeurs = navigator.hardwareConcurrency || 4, memoire = navigator.deviceMemory || 4, n = memoire < 4 ? 2 : Math.max(2, Math.min(doigt ? 4 : 5, doigt ? coeurs >> 1 : coeurs - 2));
  for (let i = 0; i < n; i++) tailleurs.push(embaucher((o, m) => { if (m.k === undefined) return; o.libre = true; o.tache = undefined; faits++; temps.push([m.k, Math.round(m.ms), m.o?.length]); x.Ouvriers.Recevoir(m.k, m.o); })); musicien = embaucher(); musicien.libre = false;
}

// ---- son : il ne peut commencer qu'après un premier geste
let audio; async function sonner() {
  if (audio) { if (audio.state === 'suspended' && visible) audio.resume(); return; }
  try { audio = new AudioContext({ sampleRate: 44100, latencyHint: 'interactive' }); await audio.audioWorklet.addModule(new URL('son.js?v=342ddccd59', import.meta.url)); const n = new AudioWorkletNode(audio, 'sonelles', { numberOfInputs: 0, outputChannelCount: [2] }), c = new MessageChannel(); n.port.postMessage(c.port1, [c.port1]); musicien.postMessage({ port: c.port2 }, [c.port2]); n.connect(audio.destination); audio.resume(); } catch (e) { console.error('son', e); }
}

const imports = {
  demander(k) { if (tailleurs.length && tailleurs.every(t => t.mort)) return false; total++; file.push(k); donner(); return true; },
  presser(k) { const i = file.indexOf(k); if (i > 0) file.unshift(...file.splice(i, 1)); },
  son(d) { musicien?.postMessage({ son: d }); }, etat(s) { musicien?.postMessage({ etat: s }); },
  ranger(nom, t) { try { if (t === null) localStorage.removeItem(CLE + nom); else localStorage.setItem(CLE + nom, t); } catch (e) { console.error('sauvegarde', e); } },
  chercher() { fetch('version.txt?' + Date.now(), { cache: 'no-store' }).then(r => r.ok ? r.text() : null).then(t => x.Page.Fiche(t), () => x.Page.Fiche(null)); },
  recharger() { x.Page.Quitter(); location.replace(location.pathname + '?v=' + Date.now()); }, ouvrir(u) { window.open(u, '_blank', 'noopener'); },
  nommer(s) { return prompt('Ton nom', s); }, main(b) { const c = b ? 'pointer' : 'default'; if (scene.style.cursor !== c) scene.style.cursor = c; },
};

// ---- taille : seize neuvièmes, le plus grand possible
let l = 1280, h = 720, net = 1; function taille() {
  const W = innerWidth, H = innerHeight, k = Math.min(W / 16, H / 9), w = Math.floor(k * 16), v = Math.floor(k * 9); net = Math.min(devicePixelRatio || 1, 2); Object.assign(scene.style, { left: (W - w >> 1) + 'px', top: (H - v >> 1) + 'px', width: w + 'px', height: v + 'px' }); l = Math.round(w * net); h = Math.round(v * net);
  if (monde.width !== l || monde.height !== h) { monde.width = l; monde.height = h; ui.width = l; ui.height = h; ecran(ui, l / 1280); }
  const place = Math.max(W - w, H - v) > 100; $('plein').hidden = !(place && doigt && document.fullscreenEnabled && !document.fullscreenElement);
}
const pt = e => { const r = scene.getBoundingClientRect(); return [(e.clientX - r.left) * 1280 / r.width, (e.clientY - r.top) * 720 / r.height, e.pointerType !== 'mouse']; };
function commandes() {
  addEventListener('keydown', e => { sonner(); if (e.ctrlKey || e.altKey || e.metaKey) return; if (e.key === 'F11') return; if (x.Page.Touche(e.key, true, e.repeat)) { e.preventDefault(); return; } if (e.key === 'Backspace') { x.Page.Car('\b'); e.preventDefault(); } else if (e.key.length === 1) x.Page.Car(e.key); });
  addEventListener('keyup', e => { x.Page.Touche(e.key, false, false); });
  scene.addEventListener('pointerdown', e => { sonner(); scene.focus({ preventScroll: true }); if (e.button === 0) { scene.setPointerCapture(e.pointerId); x.Page.Appuie(...pt(e)); } else if (e.button === 2) x.Page.Droit(); });
  scene.addEventListener('pointermove', e => x.Page.Pointe(...pt(e))); for (const n of ['pointerup', 'pointercancel']) scene.addEventListener(n, () => { sonner(); x.Page.Lache(); });
  scene.addEventListener('contextmenu', e => e.preventDefault()); scene.addEventListener('wheel', e => { e.preventDefault(); x.Page.Molette(-Math.sign(e.deltaY)); }, { passive: false });
  $('plein').onclick = () => document.documentElement.requestFullscreen().then(() => screen.orientation?.lock?.('landscape').catch(() => {}));
  document.addEventListener('visibilitychange', () => { visible = !document.hidden; if (!visible) { x.Page.Silence(true); x.Page.Quitter(); audio?.suspend(); } else { x.Page.Silence(false); audio?.resume(); } }); addEventListener('blur', () => { x.Page.Silence(true); x.Page.Silence(false); }); addEventListener('pagehide', () => x.Page.Quitter()); addEventListener('resize', taille); document.addEventListener('fullscreenchange', taille);
}
let padLa = false; function manette() {
  const p = navigator.getGamepads?.().find?.(q => q && q.mapping === 'standard'); if (!p) { if (padLa) { padLa = false; x.Page.Pad([]); } return; } padLa = true; const b = i => p.buttons[i]?.pressed ? 1 : 0;
  x.Page.Pad([b(12) | b(13) << 1 | b(14) << 2 | b(15) << 3 | b(9) << 4 | b(4) << 8 | b(5) << 9 | b(0) << 12 | b(1) << 13 | b(2) << 14 | b(3) << 15, Math.round((p.buttons[7]?.value || 0) * 255), Math.round(p.axes[0] * 32767), Math.round(-p.axes[1] * 32767)]);
}
let erreurs = 0; function boucle() { requestAnimationFrame(boucle); if (!visible) return; manette(); try { x.Page.Trame(performance.now() / 1000, l, h); erreurs = 0; } catch (e) { console.error(e); if (++erreurs > 20) { visible = false; echec("Le jeu s'est arrêté sur une erreur : " + (e.message || e) + '. Recharge la page pour reprendre ta dernière sauvegarde.'); } } }

try {
  if (!document.createElement('canvas').getContext('webgl2')) throw new Error('Ce navigateur ne propose pas WebGL 2, nécessaire pour afficher le jeu. Essaie une version récente de Chrome, Edge, Firefox ou Safari.');
  const polices = Promise.all([document.fonts.load('500 20px Courant'), document.fonts.load('600 20px Titre')]);
  const { getAssemblyExports, getConfig, setModuleImports } = await dotnet.withModuleConfig({ onDownloadResourceProgress: (a, b) => dire('Téléchargement du jeu', b ? a / b * .6 : 0) }).create();
  setModuleImports('toile', toile); setModuleImports('atelier', imports); x = await getAssemblyExports(getConfig().mainAssemblyName); await polices; dire('Accord des instruments', .62); x.Page.Installer(); atelier();
  for (let i = 0; i < localStorage.length; i++) { const k = localStorage.key(i); if (k.startsWith(CLE + 'partie')) x.Page.Remettre(k.slice(CLE.length), localStorage.getItem(k)); }
  taille(); const e = x.Page.Lancer(l / 1280, doigt); if (e) throw new Error(e); let ici = 0; window.sonelles = { infos: () => x.Page.Infos(), /* essais : avance de n images sans attendre l'écran, rend la durée moyenne d'une image */ avancer(n) { ici = Math.max(ici, performance.now() / 1000); const d = performance.now(); for (let i = 0; i < n; i++) x.Page.Trame(ici += 1 / 60, l, h); const g = monde.getContext('webgl2'), p = new Uint8Array(4); g.readPixels(0, 0, 1, 1, g.RGBA, g.UNSIGNED_BYTE, p); return (performance.now() - d) / n; }, etat: () => ({ total, faits, temps, ouvriers: tailleurs.map(o => o.mort ? 'mort' : o.pret ? 'prêt' : 'arrive') }) };
  const debut = performance.now(); await new Promise(ok => { const suivre = () => { dire('Sculpture du décor', .62 + .38 * (total ? faits / total : 0)); if (faits >= total || performance.now() - debut > 45000) ok(); else setTimeout(suivre, 80); }; suivre(); });
  commandes(); boucle(); $('attente').style.display = 'none'; scene.focus({ preventScroll: true });
} catch (e) { console.error(e); echec(e.message || String(e)); }
