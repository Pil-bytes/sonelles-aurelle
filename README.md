# Les Sonelles d'Aurelle

Un jeu de rôle original en 3D où chaque créature porte une note. Tu en accordes 150, tu les fais jouer en combat, et tu cherches ce qui efface les voix du pays.

**[Jouer dans le navigateur](https://pil-bytes.github.io/sonelles-aurelle/)** · **[Télécharger pour Windows](https://github.com/Pil-bytes/sonelles-aurelle/releases/latest/download/SonellesAurelle.zip)**

![Une route d'Aurelle](captures/route.jpg)

| | |
|---|---|
| ![Combat](captures/combat.jpg) | ![Village](captures/village.jpg) |
| ![Carnet](captures/carnet.jpg) | ![Carte](captures/carte.jpg) |

## Ce qu'on y fait
- **S'accorder** avec 150 Sonelles : on les fatigue, on lance un grelot, puis on superpose son onde à la leur.
- **Combattre au tempo** : force, précision, PP, 25 natures, notes physiques ou spéciales, accords d'équipe.
- **Suivre une histoire** complète, avec ses quêtes annexes, dans 23 lieux.
- **Fouiller** : mélodies au diapason, silence, concerts de nuit, œufs au berceau, tour sans fin, et des secrets.

Modèles 3D, textures, musique et sons sont fabriqués par le code : aucun fichier d'image ni de son.

## Commandes
| | Clavier | Souris ou doigt | Manette Xbox |
|---|---|---|---|
| Marcher | flèches ou ZQSD | garder appuyé | stick ou croix |
| Courir | Maj | appuyer plus loin | X ou gâchette |
| Parler, valider | Entrée ou Espace | cliquer | A |
| Menu, retour | Échap | clic droit ou bouton Menu | Menu, B |
| Diapason | R | bouton Diapason | Y |

## Windows
Décompresse l'archive et lance `SonellesAurelle.exe`. Windows peut afficher un avertissement, car le programme n'est pas signé. Il faut une carte graphique compatible OpenGL 3.3.

Dans le jeu, **Mises à jour** (écran titre) cherche une nouvelle version et l'installe si tu es d'accord. Tes parties ne bougent pas et l'ancienne version est gardée à côté.

## Navigateur
WebGL 2 est nécessaire (Chrome, Edge, Firefox ou Safari récents). La partie est gardée dans le navigateur, sur cet appareil : effacer les données du site l'efface aussi.

## Modifier le jeu
- `donnees/` : créatures, lieux et histoire, en texte simple. La syntaxe est expliquée en haut de `histoire.txt`.
- `src/` : le code C#. `compiler.cmd` fabrique la version Windows avec le compilateur fourni par Windows, sans rien installer.
- `web/` : ce qui remplace la fenêtre, le dessin, OpenGL et le son dans un navigateur. Avec le SDK .NET 10 :
  ```
  dotnet workload install wasm-tools
  dotnet publish web/SonellesWeb.csproj -c Release
  ```
  Place le dépôt dans un dossier au chemin court : l'outil refuse les chemins trop longs.
- Essais automatiques : `SonellesAurelle.exe --test histoire 1`, la liste est dans `LISEZMOI.txt`.

## Crédits
Police de la version navigateur : [Barlow](https://github.com/jpt/barlow), licence SIL Open Font 1.1.
