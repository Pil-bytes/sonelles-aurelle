// Un ouvrier : le même jeu sans image. Il taille des volumes, ou fabrique le son.
import { dotnet } from './_framework/dotnet.fghk704e21.js';
const { getAssemblyExports, getConfig, setModuleImports } = await dotnet.create();
const rien = () => {}; const vide = new Proxy({}, { get: (_, n) => n === 'then' ? undefined : rien, has: () => true });
setModuleImports('toile', Object.fromEntries('creer effacer pixels vider rect trace degrade image texte largeur sauver rendre decouper bouger tourner grossir remettre'.split(' ').map(n => [n, rien])));
setModuleImports('atelier', Object.fromEntries('demander presser son etat ranger chercher recharger ouvrir nommer main'.split(' ').map(n => [n, rien])));
const x = await getAssemblyExports(getConfig().mainAssemblyName);
x.Page.Installer();
let sortie; const fournir = n => { for (; n > 0 && sortie; n--) { const m = x.Musique.Morceau(); sortie.postMessage(m.buffer, [m.buffer]); } };
onmessage = e => {
  const m = e.data;
  if (m.k !== undefined) { const d = performance.now(); let o = null; try { o = x.Ouvriers.Faire(m.k); } catch (q) { console.error(m.k, q); } postMessage({ k: m.k, o, ms: performance.now() - d }, o ? [o.buffer] : []); }
  else if (m.port) { sortie = m.port; sortie.onmessage = q => fournir(q.data); }
  else if (m.etat !== undefined) x.Musique.Etat(m.etat); else if (m.son) x.Musique.Son(m.son);
};
postMessage({ pret: true });
