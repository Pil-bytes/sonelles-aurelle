// Après la publication : relie les fichiers par leur empreinte, pour qu'un navigateur ne mélange jamais deux versions.
// node web/empaqueter.js <dossier wwwroot publié>
const fs = require('fs'), p = require('path'), c = require('crypto'), R = process.argv[2], lire = f => fs.readFileSync(p.join(R, f), 'utf8'), ecrire = (f, t) => fs.writeFileSync(p.join(R, f), t);
const moteur = fs.readdirSync(p.join(R, '_framework')).find(f => /^dotnet\.[a-z0-9]{10}\.js$/.test(f)) || 'dotnet.js';
for (const f of ['jeu.js', 'ouvrier.js']) ecrire(f, lire(f).replace(/_framework\/dotnet[^'"]*\.js/, '_framework/' + moteur));
const v = c.createHash('sha256').update(['jeu.js', 'ouvrier.js', 'toile.js', 'son.js'].map(lire).join()).digest('hex').slice(0, 10), nu = t => t.replace(/\.js\?v=[0-9a-f]+/g, '.js');
ecrire('jeu.js', nu(lire('jeu.js')).replace(/(toile|ouvrier|son)\.js'/g, `$1.js?v=${v}'`)); ecrire('index.html', nu(lire('index.html')).replace('src="jeu.js"', `src="jeu.js?v=${v}"`)); ecrire('.nojekyll', '');
console.log(moteur, v);
