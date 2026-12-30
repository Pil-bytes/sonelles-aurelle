// Ce qui rend le monde vivant : heure du jour, particules d'ambiance, trouvailles, évolutions, revanches, scène ouverte, manette.
using System; using System.Collections.Generic; using System.Drawing; using System.Runtime.InteropServices;
public partial class Jeu {
    /// Réglage du joueur, gardé dans la sauvegarde.
    public int Opt(string k, int def) { int v; return P.Obj.TryGetValue(k, out v) ? v : def; }
    public bool NotesAuto { get { return !Visuel || Opt("_na", 0) == 1; } }
    // ---- tenues
    public string MonLook { get { return LookAvec(""); } }
    /// Apparence du héros, avec éventuellement une tenue essayée en boutique.
    public string LookAvec(string essai) {
        string b = Looks[Math.Max(0, Math.Min(5, P.Ob("_look")))], s = b; string[] t = { "chapeau", "bonnet", "lunettes", "cape", "nuit", "aube" }; bool tete = essai == "t_chapeau" || essai == "t_bonnet", corps = essai == "t_nuit" || essai == "t_aube";
        foreach (string k in t) { bool mis = essai == "t_" + k || P.Ob("_p_" + k) > 0 && !(tete && (k == "chapeau" || k == "bonnet")) && !(corps && (k == "nuit" || k == "aube")); if (!mis) continue; if (k == "nuit") s += " habit=26305C bas=1C2038 acc=E8C050"; else if (k == "aube") s += " habit=E08C94 bas=7C4C6C acc=F6D27C"; else { if (k == "cape") s = s.Replace(" sac", ""); s += " " + k; } }
        if (s == b) return b; int gr = 0; foreach (char c in b) gr = (gr * 31 + c) & 0xffffff; return s + " iris=" + gr % 6;
    }
    void Porter(string id) { string k = id.Substring(2); int v = 1 - P.Ob("_p_" + k); if (v == 1) { if (k == "chapeau") P.Obj["_p_bonnet"] = 0; if (k == "bonnet") P.Obj["_p_chapeau"] = 0; if (k == "nuit") P.Obj["_p_aube"] = 0; if (k == "aube") P.Obj["_p_nuit"] = 0; } P.Obj["_p_" + k] = v; Bip(v == 1 ? 700 : 480); }
    // ---- heure du jour : une journée dure 24 minutes, la partie commence le matin
    public float Heure { get { return (float)((P.Temps / 60 + 8 + P.Ob("_dh") / 100.0) % 24); } }
    static float Pas3(float a, float b, float x) { float t = Math.Max(0, Math.Min(1, (x - a) / (b - a))); return t * t * (3 - 2 * t); }
    /// 0 en plein jour, 1 en pleine nuit.
    public float Nuit { get { if (Opt("_jn", 1) == 0) return 0; float h = Heure; return h < 12 ? 1 - Pas3(5, 7.5f, h) : Pas3(19.5f, 22, h); } }
    static Color Teint(Color c, float r, float v, float b) { return Color.FromArgb(Math.Min(255, (int)(c.R * r)), Math.Min(255, (int)(c.G * v)), Math.Min(255, (int)(c.B * b))); }
    readonly Ambiance jour = new Ambiance();
    public Ambiance Lumiere(Ambiance a) {
        if (a.Interieur || Opt("_jn", 1) == 0) return a; float h = Heure, n = Nuit, or = Math.Max(Pas3(16.5f, 19, h) * (1 - Pas3(19.8f, 21.5f, h)), Pas3(5, 6.5f, h) * (1 - Pas3(7, 9, h)) * .7f); Func<float, float, float, float> m = delegate(float d, float s, float nu) { return (1 + (s - 1) * or) * (1 - n) + nu * n; };
        jour.Soleil = Teint(a.Soleil, m(1, 1.05f, .40f), m(1, .80f, .50f), m(1, .56f, .82f)); jour.Ombre = Teint(a.Ombre, m(1, 1.02f, .58f), m(1, .86f, .62f), m(1, .92f, .92f)); jour.Haut = Teint(a.Haut, m(1, 1.05f, .20f), m(1, .82f, .24f), m(1, .86f, .44f)); jour.Brume = Teint(a.Brume, m(1, 1.05f, .30f), m(1, .82f, .36f), m(1, .68f, .56f)); jour.Bas = jour.Brume; jour.Dens = a.Dens; jour.Gris = a.Gris; jour.Dir = a.Dir; jour.Interieur = false; return jour;
    }
    // ---- particules d'ambiance : placées par le calcul autour de la caméra, rien à mémoriser
    Mesh MPetale;
    void Airs(List<Objet> l, V3 c, string bio, float nuit) {
        if (MPetale == null) { Mb m = new Mb(); uint o = Mb.Col(Color.White); m.Lame(o, new V3(-.5f, 0, 0), new V3(0, .12f, .3f), new V3(.5f, 0, 0), new V3(0, .12f, -.3f)); MPetale = new Mesh(m); }
        int n = 26; Color k = Color.White; float chute = 0, larg = 13, taille = .06f, ecl = 0, vent = .5f; bool feuille = false; switch (bio) {
            case "neige": case "hauteurs": n = 90; chute = 1.1f; taille = .06f; ecl = .25f; vent = .9f; break; case "foret": n = 34; chute = .7f; taille = .22f; k = Color.FromArgb(222, 142, 58); feuille = true; break; case "jardin": n = 44; chute = .5f; taille = .19f; k = Color.FromArgb(250, 176, 204); feuille = true; break; case "cite": n = 18; chute = .5f; taille = .17f; k = Color.FromArgb(214, 200, 120); feuille = true; break;
            case "volcan": n = 60; chute = -1.0f; taille = .05f; k = Color.FromArgb(255, 150, 60); ecl = 1.1f; break; case "marais": n = 40; chute = -.12f; taille = .055f; k = Color.FromArgb(214, 246, 140); ecl = .7f; break; case "grotte": n = 24; chute = -.15f; taille = .04f; k = Color.FromArgb(170, 190, 255); ecl = .9f; break; case "crypte": n = 22; chute = .12f; taille = .03f; k = Color.FromArgb(255, 226, 170); ecl = .5f; break;
            case "muet": n = 50; chute = .35f; taille = .05f; k = Color.FromArgb(120, 120, 126); vent = .2f; break; case "carriere": n = 16; chute = .1f; taille = .04f; k = Color.FromArgb(240, 214, 170); vent = 1.2f; break; case "cote": n = 12; chute = -.1f; taille = .035f; k = Color.FromArgb(255, 252, 240); ecl = .3f; vent = 1.1f; break; default: n = 20; chute = -.14f; taille = .042f; k = Color.FromArgb(255, 248, 196); ecl = .35f; break;
        }
        bool lucioles = nuit > .55f && (bio == "prairie" || bio == "riviere" || bio == "foret" || bio == "jardin" || bio == "cite"); if (lucioles) { n = 46; chute = 0; taille = .065f; k = Color.FromArgb(236, 255, 130); feuille = false; vent = .15f; }
        const float haut = 5.5f; for (int i = 0; i < n; i++) {
            float a = Fr(i * .6180f), b = Fr(i * .7549f + .3f), g = Fr(i * .5698f + .7f); double t = Temps * (.7 + .6 * g); float x = Fr((a * 2 * larg + t * vent - c.X) / (2 * larg)) * 2 * larg - larg, z = Fr((b * 2 * larg + t * vent * .35 - c.Z) / (2 * larg)) * 2 * larg - larg, y = Fr(g - t * chute / haut) * haut; if (lucioles) { x += (float)Math.Sin(t * 1.3 + i); z += (float)Math.Cos(t * 1.1 + i * 2); y = .5f + 1.6f * g + .3f * (float)Math.Sin(t * 1.7 + i); } else { x += .35f * (float)Math.Sin(t * 1.4 + i); }
            Objet o = new Objet(); o.M = feuille ? MPetale : MBoule; o.P = new V3(c.X + x, 0, c.Z + z); o.P.Y = (Ter != null && E != Et.Combat ? Math.Max(-.5f, Ter.Haut(o.P.X, o.P.Z)) : c.Y) + y; float bord = Math.Min(1, Math.Min(haut - y, y + .2f) * 1.6f); o.Ech = taille * (.7f + .6f * a) * bord; if (lucioles) { float q = (float)Math.Sin(t * 2.2 + i * 1.7); o.Ech *= Math.Max(.05f, q); o.Eclat = 1.2f; } else o.Eclat = ecl; if (o.Ech < .004f) continue; o.Ry = (float)(t * 1.6 + i); o.Teinte = k; if (feuille) o.Etire = new V3(1, 1 + 2 * (float)Math.Sin(t * 3 + i), 1); l.Add(o);
        }
    }
    // ---- notes perdues : quatre trouvailles par route, renouvelées toutes les vingt minutes
    public readonly List<V3> Perdues = new List<V3>(); int lot;
    void Semer() {
        Perdues.Clear(); if (L.Ville || L.Cache) return; lot = (int)(P.Temps / 1200) + 1; int v = P.Ob("_n_" + L.Id), pris = v / 16 == lot ? v % 16 : 0; Random q = new Random(Terrain.Hash(L.Id) + lot * 7919); for (int i = 0; i < 4; i++) { V3 p = new V3(0, -99, 0); for (int e = 0; e < 200; e++) { int x = q.Next(5, Ter.W - 5), y = q.Next(5, Ter.H - 5); if (!Ter.Joignable[x, y] || !L.Donjon && e < 150 && Ter.Ch[x, y] < 3) continue; p = new V3((x + .5f) * Terrain.T, 0, (y + .5f) * Terrain.T); break; } if ((pris >> i & 1) == 1) p.Y = -99; Perdues.Add(p); }
    }
    void Ramasser() {
        for (int i = 0; i < Perdues.Count; i++) { V3 p = Perdues[i]; if (p.Y < -50 || Dist(p.X, p.Z, H.X, H.Z) > 1.3f) continue; Perdues[i] = new V3(p.X, -99, p.Z); int v = P.Ob("_n_" + L.Id), pris = v / 16 == lot ? v % 16 : 0; P.Obj["_n_" + L.Id] = lot * 16 + (pris | 1 << i); Au.Note(880, 2, .13, .5, 0); Au.Note(1319, 2, .13, .7, .08); double k = R.NextDouble(); string o = k < .16 ? "grelot" : k < .32 ? L.Nmin > 24 ? "grandmiel" : "miel" : k < .42 ? "partition" : k < .47 ? "grelot2" : ""; if (o == "") { int e = 12 + L.Nmin * 3; P.Eclats += e; Toast("Une note perdue : + " + e + " éclats"); } else { P.Donner(o, 1); Toast("Une note perdue : " + Histoire.Objets[o][0]); } }
    }
    // ---- la Sonelle qui t'accompagne
    public float Calin; float arret; static readonly string[] calins = { " se frotte contre ta jambe.", " te répond sur trois notes.", " fait un tour sur place, ravi de la compagnie.", " ferme les yeux et fredonne.", " te regarde comme si tu avais dit quelque chose de drôle.", " pose la tête sur ton pied.", " cherche ta main, la trouve, ne la lâche plus." };
    void Caresser() { Sonelle s = P.Equipe[0]; Calin = 1.6f; CompRy = (float)Math.Atan2(H.X - Comp.X, H.Z - Comp.Z); HRy = CompRy + (float)Math.PI; Au.Cri(s); Toast(s.Nom + calins[R.Next(calins.Length)]); }
    // ---- évolution
    public Sonelle Ev; int evAv; public float EvT; string evNom = ""; bool evFait; int evBip;
    bool DebutEvolution() { Ev = P.Equipe.Find(delegate(Sonelle s) { return s.Mue && !s.Ko; }); if (Ev == null) return false; evAv = Ev.Forme; evNom = Ev.Nom; EvT = 0; evFait = false; evBip = 0; if (Visuel) { Prevoir("#" + evAv); Prevoir("#" + (evAv + 1)); } E = Et.Evolue; return true; }
    void MajEvolution(float dt) {
        EvT += dt; int b = (int)(EvT * 3); if (!evFait && b > evBip && EvT > 1) { evBip = b; Au.Note(262 * Math.Pow(2, Math.Min(24, b * 2) / 12.0), 2, .10, .5, 0); } if (!evFait && Ap("retour")) { Ev.Mue = false; Toast(evNom + " préfère attendre un peu"); E = Et.Monde; return; }
        if (!evFait && EvT > 4.4f) { evFait = true; Ev.Muer(); P.Vus.Add(Ev.Sp); P.Pris.Add(Ev.Sp); if (Ev.Rare) P.Drap.Add("_r" + Ev.Sp); Jingle(); Au.Cri(Ev); } if (evFait && EvT > 5.2f && Ap("ok")) { Ev = null; E = Et.Monde; Immunite = Math.Max(Immunite, 1.2f); }
    }
    // ---- revanches et scène ouverte
    public float NivEquipe { get { float n = 0; foreach (Sonelle s in P.Equipe) n += s.Niv; return P.Equipe.Count == 0 ? 1 : n / P.Equipe.Count; } }
    /// Un duelliste déjà battu a continué à s'entraîner : son équipe suit le niveau du joueur, son gain est plus petit.
    void Revanche(Pnj p) { Dresseur c = new Dresseur(); c.Cle = p.D.Cle; int niv = 0; foreach (Sonelle s in p.D.Eq) { int n = Math.Min(70, Math.Max(s.Niv, (int)NivEquipe - 1)); niv = Math.Max(niv, n); c.Eq.Add(new Sonelle(Adapter(s.Sp, n), n)); } c.Gain = 15 + niv * 4; defi = c; defiLook = p.Look; defiNom = p.Nom; Lancer(new List<string> { p.D.Apres, "> choix On remet ça ?=_rvo|Une autre fois=_rvn", "?_rvo > defi" }, p.Nom, p.Look); }
    public int Serie { get { return P.Ob("_serie"); } }
    void Tournoi() {
        int s = Serie, n = Math.Min(70, Math.Max(5, (int)NivEquipe - 1 + s / 3)); Dresseur d = new Dresseur(); d.Cle = "_scene"; d.Voix = s % 5 == 4; int nb = d.Voix ? 4 : 3; for (int i = 0; i < nb; i++) { int sp = R.Next(Bestiaire.N - 4); if (Bestiaire.L[sp].Stade > 0) sp = Bestiaire.L[sp].Origine; int q = Math.Max(3, n - R.Next(3)); d.Eq.Add(new Sonelle(Adapter(sp, q), q)); } string[] rp = Histoire.Repliques[R.Next(Histoire.Repliques.Count)]; string look = LookDe(R); if (Visuel) Prevoir(look);
        Combattre(d.Eq, d, d.Voix ? rp[0] + ", tête d'affiche" : rp[0], look, delegate(bool g) {
            List<string> l = new List<string>(); if (!g) { l.Add("Le public applaudit quand même. C'est ça, une scène ouverte. Série terminée : " + s + "."); P.Obj["_serie"] = 0; } else {
                s++; P.Obj["_serie"] = s; if (s > P.Ob("_record")) P.Obj["_record"] = s; int ga = Gain(60 + n * 6 + s * 25); P.Eclats += ga; Toast("+ " + ga + " éclats"); if (s % 5 == 0) l.Add("> objet " + (s % 15 == 0 ? "grelot5 1" : s % 10 == 0 ? "etude 1" : "grelot4 1")); l.Add("Série de " + s + " ! Souffle un peu, le rideau se rouvre dans une minute.");
                l.Add("> choix Encore un morceau !=_sco|Je salue et je sors=_scn"); l.Add("?_sco > tournoi"); l.Add("?_scn > serie0"); }
            P.Soigner(); MajGens(); Lancer(l, "Blanche", LookNom2("scene")); });
    }
    static string LookNom2(string id) { DefPnj d = Histoire.Pnj(id); return d == null ? "" : d.Look; }
    // ---- chargement sans blocage : le fondu attend que les modèles soient prêts, l'image continue de tourner
    readonly List<string> attendus = new List<string>(); public float AttenteT; /* essais : attendre vraiment */ public bool Bloquant; void Attendre(string k) { if (!Visuel) return; Prevoir(k); if (!attendus.Contains(k)) attendus.Add(k); }
    bool Pret(float dt) {
#if WEB
        if (Ter != null && Ter.Manque > 0 || Arene != null && Arene.Manque > 0) { AttenteT += dt; return false; }
#endif
        while (attendus.Count > 0) { string k = attendus[0]; System.Threading.Tasks.Task<Mb> t; if (prep.TryGetValue(k, out t)) { if (Bloquant) t.Wait(); if (!t.IsCompleted) { AttenteT += dt; return false; } attendus.RemoveAt(0); if (k[0] == '#') Forme(int.Parse(k.Substring(1))); else Gens3(k); return attendus.Count == 0; } attendus.RemoveAt(0); } AttenteT = 0; return true;
    }
    void Precharger(Partie p) { if (p == null || !Visuel) return; P = p; Prevoir(MonLook); foreach (Sonelle s in p.Equipe) Prevoir("#" + s.Forme); P = new Partie(); Lieu l = Atlas.Par(p.Lieu); foreach (int f in l.Faune) Prevoir("#" + f); foreach (DefPnj d in Histoire.Pnjs) if (d.Lieu == l.Id && p.Vrai(d.Cond)) Prevoir(d.Look); }
    // ---- petite carte
    Bitmap carteB; const int CP = 3; void Plan() {
        if (carteB != null) carteB.Dispose(); carteB = new Bitmap(Ter.W * CP, Ter.H * CP, System.Drawing.Imaging.PixelFormat.Format32bppPArgb); Biome b = Ter.B; using (Graphics g = Graphics.FromImage(carteB)) for (int x = 0; x < Ter.W; x++) for (int y = 0; y < Ter.H; y++) { float h = Ter.Haut((x + .5f) * Terrain.T, (y + .5f) * Terrain.T); Color c = !L.Donjon && h < Ter.MerY ? b.Eau : L.Donjon && Ter.Bloc[x, y] ? U.Encre : Ter.Ch[x, y] < .8f ? Teint(b.Chemin, 1.08f, 1.08f, 1.08f) : Ter.Bloc[x, y] ? Teint(b.Sol, .62f, .66f, .66f) : b.Sol; using (SolidBrush k = new SolidBrush(c)) g.FillRectangle(k, x * CP, y * CP, CP, CP); }
    }
    void UiPlan(Graphics g) {
        if (Opt("_mc", 1) == 0 || carteB == null) return; const float w = 210, h = 150, X = 1050, Y = 56; float ox = carteB.Width < w ? (carteB.Width - w) / 2 : Math.Max(0, Math.Min(carteB.Width - w, H.X / Terrain.T * CP - w / 2)), oy = carteB.Height < h ? (carteB.Height - h) / 2 : Math.Max(0, Math.Min(carteB.Height - h, H.Z / Terrain.T * CP - h / 2)); U.Aplat(g, U.Papier, X - 4, Y - 4, w + 8, h + 8); System.Drawing.Drawing2D.GraphicsState s = g.Save(); g.SetClip(new RectangleF(X, Y, w, h)); using (SolidBrush fd = new SolidBrush(L.Donjon ? U.Encre : Teint(Ter.B.Sol, .62f, .66f, .66f))) g.FillRectangle(fd, X, Y, w, h); g.DrawImageUnscaled(carteB, (int)(X - ox), (int)(Y - oy));
        Action<float, float, float, Color> pt = delegate(float x, float z, float r, Color c) { float px = X + x / Terrain.T * CP - ox, py = Y + z / Terrain.T * CP - oy; using (SolidBrush b = new SolidBrush(U.Encre)) g.FillEllipse(b, px - r - 1.5f, py - r - 1.5f, r * 2 + 3, r * 2 + 3); using (SolidBrush b = new SolidBrush(c)) g.FillEllipse(b, px - r, py - r, r * 2, r * 2); };
        foreach (Sortie q in L.Sorties) pt(q.X, q.Z, 4, U.Papier); if (L.Ville) { pt(Ter.Marchand.X, Ter.Marchand.Z, 3.5f, U.Corail); pt(Ter.Centre.X, Ter.Centre.Z, 3.5f, Color.FromArgb(90, 190, 230)); } foreach (Pnj n in Gens) if (n.D != null ? !P.Drap.Contains(n.D.Cle) : Propose(n)) pt(n.X, n.Z, 3, n.D != null ? U.Rouge : U.Corail); else if (n.D == null) pt(n.X, n.Z, 2, Color.White);
        V3 c2; if (CibleMonde(out c2)) { float px = Math.Max(X + 7, Math.Min(X + w - 7, X + c2.X / Terrain.T * CP - ox)), py = Math.Max(Y + 7, Math.Min(Y + h - 7, Y + c2.Z / Terrain.T * CP - oy)), r = 6 + (float)Math.Sin(Temps * 4); PointF[] f = { new PointF(px, py - r), new PointF(px + r, py), new PointF(px, py + r), new PointF(px - r, py) }; using (SolidBrush b = new SolidBrush(U.Corail)) g.FillPolygon(b, f); using (Pen p = new Pen(U.Encre, 2)) g.DrawPolygon(p, f); }
        { float px = X + H.X / Terrain.T * CP - ox, py = Y + H.Z / Terrain.T * CP - oy; double a = HRy; PointF[] f = new PointF[3]; for (int i = 0; i < 3; i++) { double q = a + (i == 0 ? 0 : i == 1 ? 2.5 : -2.5); float r = i == 0 ? 9 : 7; f[i] = new PointF(px + (float)Math.Sin(q) * r, py + (float)Math.Cos(q) * r); } using (SolidBrush b = new SolidBrush(U.Rouge)) g.FillPolygon(b, f); using (Pen p = new Pen(U.Papier, 2)) g.DrawPolygon(p, f); }
        g.Restore(s); if (!L.Donjon) { string t = (int)Heure + " h"; Ombre(g, t + (Nuit > .5f ? ", nuit" : Heure > 16.5f ? ", soir" : Heure < 11 && Heure > 4 ? ", matin" : ""), U.F(18), U.Papier, X + w - 44, Y + h + 9); }
    }
}
/// Manette compatible Xbox, sans rien installer ; absente, elle ne coûte rien.
public class Manette {
    [StructLayout(LayoutKind.Sequential)] struct Etat { public uint Num; public ushort B; public byte Lt, Rt; public short Lx, Ly, Rx, Ry; } 
#if WEB
    /* remplie par la page */ public static int[] Page; static int Lire(int i, out Etat e) { e = new Etat(); if (Page == null) return 1; e.B = (ushort)Page[0]; e.Rt = (byte)Page[1]; e.Lx = (short)Page[2]; e.Ly = (short)Page[3]; return 0; }
#else
    [DllImport("xinput1_4.dll", EntryPoint = "XInputGetState")] static extern int Lire(int i, out Etat e);
#endif
   
    readonly Dictionary<string, double> tenus = new Dictionary<string, double>(); double prochain; bool la, morte; static readonly string[] noms = { "haut", "bas", "gauche", "droite", "ok", "retour", "menu", "courir", "diapason" };
    public void Maj(Jeu j, double t) {
        if (morte || !la && t < prochain) return; Etat e; try { la = Lire(0, out e) == 0; } catch (Exception) { morte = true; return; } if (!la) { prochain = t + 2; if (tenus.Count > 0) { tenus.Clear(); j.Relacher(); } return; }
        const int M = 11000; bool[] v = { (e.B & 1) != 0 || e.Ly > M, (e.B & 2) != 0 || e.Ly < -M, (e.B & 4) != 0 || e.Lx < -M, (e.B & 8) != 0 || e.Lx > M, (e.B & 0x1000) != 0, (e.B & 0x2000) != 0, (e.B & 0x10) != 0, (e.B & 0x4300) != 0 || e.Rt > 60, (e.B & 0x8000) != 0 };
        for (int i = 0; i < 9; i++) { string k = noms[i]; double q; bool a = tenus.TryGetValue(k, out q); if (!v[i]) { if (a) { tenus.Remove(k); if (k != "menu") j.Maintenir(k, false); } continue; } bool monde = j.E == Et.Monde || j.E == Et.Diapason || j.E == Et.Combat && j.Cb != null && j.Cb.Phase == Combat.Ph.Accord; if (!a) { tenus[k] = t + .38; Appui(j, k); if (k != "menu") j.Maintenir(k, true); } else if (i < 4 && !monde && t > q) { tenus[k] = t + .11; Appui(j, k); } }
    }
    static void Appui(Jeu j, string k) { bool nom = j.E == Et.Nom || j.E == Et.Surnom; j.Presser(nom && k == "ok" ? "valider" : nom && k == "retour" ? "annuler" : k); if (!nom && k == "retour" && j.E != Et.Monde) j.Presser("menu"); if (!nom && k == "menu" && j.E == Et.Menu) j.Presser("retour"); }
}
