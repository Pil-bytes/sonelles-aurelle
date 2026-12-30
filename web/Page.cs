// La page web tient lieu de fenêtre : boucle d'affichage, clavier, souris, doigt, manette, sauvegardes.
using System; using System.Collections.Generic; using System.Drawing; using System.IO; using System.Runtime.InteropServices.JavaScript;
public static partial class Page {
    const string D = "/jeu/"; static Jeu j; static Rendu r; static Bitmap ecran; static Graphics g; static readonly List<Vig> vigs = new List<Vig>(); static readonly Manette manette = new Manette();
    static double avant = -1, acc, moy = .016, juge = 8, uiT = -1; static int essais, uiP; static Et uiE; static float finesse = 1; static double baisse = 9; static bool petit;
    [JSImport("ranger", "atelier")] internal static partial void Ranger(string nom, string texte); [JSImport("chercher", "atelier")] internal static partial void Chercher(); [JSImport("recharger", "atelier")] internal static partial void Recharger(); [JSImport("ouvrir", "atelier")] internal static partial void Ouvrir(string u); [JSImport("nommer", "atelier")] internal static partial string Nommer(string s); [JSImport("main", "atelier")] internal static partial void Doigt(bool b);
    public static void Main() { }
    /// Déballe les données ; commun à la page et aux ouvriers.
    [JSExport] internal static void Installer() {
        Directory.CreateDirectory(D); foreach (string n in new string[] { "creatures.txt", "lieux.txt", "histoire.txt" }) using (Stream s = typeof(Page).Assembly.GetManifestResourceStream(n)) using (FileStream f = File.Create(D + n)) s.CopyTo(f);
        Bestiaire.Charger(D + "creatures.txt"); Atlas.Charger(D + "lieux.txt"); Histoire.Charger(D + "histoire.txt");
    }
    [JSExport] internal static void Remettre(string nom, string texte) { File.WriteAllText(D + nom, texte); }
    [JSExport] internal static string Lancer(double nettete, bool telephone) {
        try { Bitmap.Finesse = nettete; petit = telephone; GL.Creer(); Audio.Relais = Musique.Envoyer; ecran = Bitmap.Ecran(1280, 720); g = Graphics.FromImage(ecran); r = new Rendu(); r.Leger = telephone; j = new Jeu(D + "partie.txt", true, Environment.TickCount); j.Web = true; j.Tactile = telephone; j.Rangee = Garder; if (telephone) j.Clavier = delegate { string s = Nommer(j.Saisie); if (s == null) return; j.Saisie = ""; foreach (char c in s) j.Car(c); };
            MiseAJour.Chercheur = Chercher; MiseAJour.Poseur = Recharger; MiseAJour.Site = delegate { Ouvrir(MiseAJour.Depot); }; return ""; } catch (Exception e) { return e.ToString(); }
    }
    static void Garder() { foreach (string f in Directory.GetFiles(D, "partie*.txt")) Ranger(Path.GetFileName(f), File.ReadAllText(f)); for (int k = 0; k < Jeu.Places; k++) if (!File.Exists(j.FichierDe(k))) Ranger(Path.GetFileName(j.FichierDe(k)), null); }
    [JSExport] internal static void Quitter() { if (j != null && j.E != Et.Titre && j.E != Et.Nom && j.L != null && j.P.Equipe.Count > 0) j.Sauver(false); }
    [JSExport] internal static void Fiche(string s) { if (s == null) MiseAJour.Rate("Pas de réponse. Vérifie la connexion."); else MiseAJour.Lire(s); }
    /// Une image. l, h : taille en points réels de la toile du monde.
    [JSExport] internal static void Trame(double t, int l, int h) {
        if (avant < 0) avant = t; double d = Math.Min(.1, t - avant); avant = t; acc += d; int n = 0; manette.Maj(j, t); while (acc >= 1 / 60.0 - .0005 && n < 6) { j.Maj(1 / 60f); acc = Math.Max(0, acc - 1 / 60.0); n++; } if (n == 6) acc = 0; j.Alpha = (float)Math.Min(1, acc * 60);
        r.Ox = r.Oy = 0; r.Lx = l; r.Ly = h; float k = l / 1280f; int ql = j.Qualite; if (ql > 0) { r.Leger = ql == 1; finesse = 1; } else if (d < .099) { /* un onglet en veille ne dit rien de la vitesse */ moy += (d - moy) * .02; if (t > juge) { if (moy > .024) { if (!r.Leger) { r.Leger = true; juge = t + 6; essais++; } else if (essais > 9) { } else if (moy > baisse * .93) { /* moins fin sans aller plus vite : la carte graphique n'y est pour rien, on revient */ if (finesse < 1) finesse += .17f; essais = 10; } else if (finesse > .7f) { baisse = moy; finesse -= .17f; juge = t + 6; } } else if (moy < .0175 && r.Leger && finesse == 1 && essais < 2 && !petit) { r.Leger = false; juge = t + 8; } } }
        float q = Math.Min(k, 1.5f) * (r.Leger ? .8f : 1) * finesse; r.Taille((int)(1280 * q), (int)(720 * q)); bool neuf = t - uiT > .0155 || j.E != uiE || j.Mp != uiP; j.Scene3D(r, (float)d);
        if (neuf) { uiT = t; uiE = j.E; uiP = j.Mp; vigs.Clear(); g.ResetTransform(); g.Clear(Color.Transparent); j.Interface(g, vigs); } foreach (Vig v in vigs) r.Vignette(v.O, v.R, v.Oeil, v.Cible, v.Fov, v.Fond); r.Finir(null, false, Math.Min(1, Math.Max(j.Fondu, j.Ombrage)), Color.FromArgb(24, 22, 38), 0); Musique.Suivre(j.Au); Bitmap.Balayer();
    }
    [JSExport] internal static void Silence(bool s) { if (j != null) { j.Au.Sourdine = s; if (s) { j.Relacher(); j.PtrLache(); avant = -1; Musique.Suivre(j.Au); } } }
    [JSExport] internal static string Infos() { return GL.Carte + " | " + r.Leger + " " + finesse + " | erreur " + GL.glGetError() + " | " + (int)(moy * 10000) / 10.0 + " ms | " + j.E + " " + (j.L == null ? "" : j.L.Id) + " | en cours " + Ouvriers.EnCours + " fondu " + j.Fondu; }
    static string Action(string k) { switch (k) { case "ArrowLeft": case "q": case "a": return "gauche"; case "ArrowRight": case "d": return "droite"; case "ArrowUp": case "z": case "w": return "haut"; case "ArrowDown": case "s": return "bas"; case "Enter": case " ": case "e": return "ok"; case "Escape": return "retour"; case "Shift": return "courir"; case "r": return "diapason"; } return null; }
    /// Même partage que sous Windows ; vrai si le jeu s'est servi de la touche.
    [JSExport] internal static bool Touche(string k, bool bas, bool repete) {
        if (k.Length == 1) k = k.ToLowerInvariant(); string a = Action(k); if (!bas) { if (a != null) j.Maintenir(a, false); return a != null; }
        if (j.E == Et.Nom || j.E == Et.Surnom) { switch (k) { case "ArrowLeft": j.Presser("gauche"); return true; case "ArrowRight": j.Presser("droite"); return true; case "ArrowUp": j.Presser("haut"); return true; case "ArrowDown": j.Presser("bas"); return true; case "Enter": if (!repete) j.Presser("valider"); return true; case "Escape": j.Presser("annuler"); return true; } return false; }
        if (a == null) return false; if (!repete || a != "ok" && a != "retour" && a != "courir" && a != "diapason" && j.E != Et.Diapason && j.E != Et.Monde && j.E != Et.Combat) { j.Presser(a); if (a == "retour") j.Presser("menu"); } j.Maintenir(a, true); return true;
    }
    [JSExport] internal static void Car(string c) { if (c.Length > 0) j.Car(c[0]); }
    [JSExport] internal static void Pointe(double x, double y, bool doigt) { if (j.Tactile != doigt) j.Tactile = doigt; j.PtrBouge((float)x, (float)y); Doigt(j.SurZone); } [JSExport] internal static void Appuie(double x, double y, bool doigt) { if (j.Tactile != doigt) j.Tactile = doigt; j.PtrAppuie((float)x, (float)y); } [JSExport] internal static void Lache() { j.PtrLache(); } [JSExport] internal static void Droit() { j.PtrDroit(); } [JSExport] internal static void Molette(int s) { j.PtrMolette(s); }
    [JSExport] internal static void Pad([JSMarshalAs<JSType.Array<JSType.Number>>] int[] v) { Manette.Page = v == null || v.Length == 0 ? null : v; }
}
