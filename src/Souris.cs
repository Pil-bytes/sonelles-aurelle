// Souris et doigt : chaque élément dessiné déclare sa zone, le clic y fait ce que ferait le clavier.
using System; using System.Collections.Generic; using System.Drawing;
public static partial class U {
    /// Une zone cliquable. No : place du curseur (-1 : aucune). Glisse : la liste défile, survoler ne choisit pas et le premier clic ne fait que choisir.
    public class Zone { public RectangleF R; public int No = -1; public bool Glisse; public Action Clic; }
    public static readonly List<Zone> Zones = new List<Zone>(); public static bool Glisse;
    public static void Zo(int no, float x, float y, float w, float h) { Zone z = new Zone(); z.R = new RectangleF(x, y, w, h); z.No = no; z.Glisse = Glisse; Zones.Add(z); }
    public static void Zo(Action clic, float x, float y, float w, float h) { Zone z = new Zone(); z.R = new RectangleF(x, y, w, h); z.Clic = clic; Zones.Add(z); }
    /// Une page posée par-dessus une autre : ce qui est dessous ne répond plus.
    public static void Couvre(float x, float y, float w, float h) { Zones.RemoveAll(delegate(Zone z) { return new RectangleF(x, y, w, h).IntersectsWith(z.R); }); }
    public static Zone Sous(float x, float y) { for (int i = Zones.Count - 1; i >= 0; i--) if (Zones[i].R.Contains(x, y)) return Zones[i]; return null; }
    /// Ce que fait un clic sur une touche dessinée dans une ligne d'aide.
    public static Action<string> Appui;
    static void ZoneTouche(string t, float x, float y, float w, float fin) {
        if (Appui == null) return; Action<string> a = Appui; if (t == "Entrée") Zo(delegate { a("ok"); }, x - 8, y - 12, fin - x + 16, 46); else if (t == "Échap") Zo(delegate { a("retour"); }, x - 8, y - 12, fin - x + 16, 46);
        else if (t[0] == '←') { Zo(delegate { a("gauche"); }, x - 10, y - 12, w / 2 + 10, 46); Zo(delegate { a("droite"); }, x + w / 2, y - 12, w / 2 + 10, 46); } else if (t[0] == '↑') { Zo(delegate { a("haut"); }, x - 10, y - 12, w / 2 + 10, 46); Zo(delegate { a("bas"); }, x + w / 2, y - 12, w / 2 + 10, 46); }
    }
}
public partial class Jeu {
    public PointF Ptr = new PointF(-1, -1); public bool PtrBas, PtrMarche; PointF ptrDep; /* chemin parcouru depuis l'appui */ public PointF Tire { get { return new PointF(Ptr.X - ptrDep.X, Ptr.Y - ptrDep.Y); } } double ptrT, ptrVu = -99; /* direction donnée par le pointeur ou le stick, entre -1 et 1 */ public float Ax, Az; public Action Clavier;
    /// Doigt sur l'écran : les boutons restent affichés. À la souris, ils s'effacent quand elle ne bouge plus.
    public bool Tactile; public bool Pointeur { get { return Tactile || Temps - ptrVu < 4; } }
    bool Tape { get { return E == Et.Nom || E == Et.Surnom; } }
    void Appuyer(string a) { if (EnTransition) return; if (Tape) a = a == "ok" ? "valider" : a == "retour" ? "annuler" : a; Presser(a); }
    void PoserCurseur(int n) {
        if (E == Et.Combat) { if (Cb != null) Cb.Cur = n; return; } if (E == Et.Menu) { if (Mp < 0) Mc = n; else if (Mp == 0 && Nt >= 0) Nt = n; else if (Mp == 0 && Act >= 0) Act = n; else if (Mp == 2 && Cible >= 0) Cible = n; else CurT = n; return; } CurT = n;
    }
    int LireCurseur() { if (E == Et.Combat) return Cb == null ? -1 : Cb.Cur; if (E == Et.Menu) return Mp < 0 ? Mc : Mp == 0 && Nt >= 0 ? Nt : Mp == 0 && Act >= 0 ? Act : Mp == 2 && Cible >= 0 ? Cible : CurT; return CurT; }
    public bool SurZone { get { return !PtrMarche && U.Sous(Ptr.X, Ptr.Y) != null; } }
    public void PtrBouge(float x, float y) {
        if (Math.Abs(x - Ptr.X) + Math.Abs(y - Ptr.Y) < 1.5f) return; Ptr = new PointF(x, y); ptrVu = Temps; if (EnTransition || PtrBas) return;
        U.Zone z = U.Sous(x, y); if (z != null && z.No >= 0 && !z.Glisse && z.No != LireCurseur()) { PoserCurseur(z.No); Confirme = false; Bip(520); }
    }
    public void PtrAppuie(float x, float y) {
        Ptr = ptrDep = new PointF(x, y); ptrVu = ptrT = Temps; PtrBas = true; PtrMarche = false; if (EnTransition) return; U.Zone z = U.Sous(x, y);
        if (z != null) { if (z.Clic != null) z.Clic(); else { bool deja = z.No == LireCurseur(); PoserCurseur(z.No); if (deja || !z.Glisse) Presser("ok"); else { Confirme = false; Bip(520); } } PtrBas = false; return; }
        switch (E) {
            case Et.Monde: PtrMarche = true; break; case Et.Dialogue: case Et.Carton: case Et.Concert: case Et.Evolue: case Et.Eclot: Presser("ok"); break; case Et.Menu: if (Mp == 0 && Act >= 0) Presser("retour"); break; case Et.Voyage: if (x > 480) Presser("retour"); break;
            case Et.Diapason: { float dx = x - 640, dy = (y - 250) * 1.6f; if (y < 500) Presser(Math.Abs(dx) > Math.Abs(dy) ? dx > 0 ? "droite" : "gauche" : dy > 0 ? "bas" : "haut"); break; }
            case Et.Combat: if (Cb != null && Cb.Phase != Combat.Ph.Accord && Cb.Phase != Combat.Ph.Menu && Cb.Phase != Combat.Ph.Sac && Cb.Phase != Combat.Ph.Grelot && Cb.Phase != Combat.Ph.Note && Cb.Phase != Combat.Ph.Choix) Presser("ok"); break;
        }
    }
    public void PtrLache() {
        PtrBas = false; Ax = Az = 0; if (!PtrMarche) { return; } PtrMarche = false; if (E != Et.Monde || EnTransition || Temps - ptrT > .28 || Math.Abs(Ptr.X - ptrDep.X) + Math.Abs(Ptr.Y - ptrDep.Y) > 24) return;
        string t; object o = Proche(out t); if (o == null) return; V3 v = H; Pnj p = o as Pnj; if (p != null) v = new V3(p.X, 0, p.Z); Coffre c = o as Coffre; if (c != null) v = new V3(c.X, 0, c.Z); Merveille m = o as Merveille; if (m != null) v = m.P; v.Y = Ter.Haut(v.X, v.Z) + .9f; PointF q = EcranDe(v); if (Math.Abs(q.X - Ptr.X) < 95 && Math.Abs(q.Y - Ptr.Y) < 120) Presser("ok");
    }
    public void PtrDroit() { ptrVu = Temps; if (EnTransition) return; bool m = E == Et.Monde; Appuyer("retour"); if (m) Presser("menu"); }
    public void PtrMolette(int sens) { ptrVu = Temps; if (E == Et.Boutique && Qte > 0) Presser(sens > 0 ? "droite" : "gauche"); else if (E != Et.Monde && E != Et.Diapason && E != Et.Concert && !Tape) Presser(sens > 0 ? "haut" : "bas"); }
    /// Marche vers le pointeur tant que le bouton reste enfoncé ; loin du héros, on court.
    void Guider(ref float dx, ref float dz, ref bool court) {
        if (PtrMarche && (Temps - ptrT > .12 || Math.Abs(Ptr.X - ptrDep.X) + Math.Abs(Ptr.Y - ptrDep.Y) > 24)) { V3 v = H; v.Y = Ter.Haut(H.X, H.Z) + .8f; PointF q = EcranDe(v); float x = Ptr.X - q.X, y = (Ptr.Y - q.Y) * 1.45f, l = (float)Math.Sqrt(x * x + y * y); if (l > 26) { dx = x / l; dz = y / l; if (l > 230) court = true; } }
        else if (dx == 0 && dz == 0 && (Ax != 0 || Az != 0)) { dx = Ax; dz = Az; }
    }
    /// Raccourcis affichés quand on joue à la souris ou au doigt.
    void HudPointeur(Graphics g) {
        if (!Pointeur || !P.Drap.Contains("depart") && P.Equipe.Count == 0) { return; } string[] t = { "Diapason", "Menu" }; float x = 1280; for (int i = 1; i >= 0; i--) { float w = U.Lg(g, t[i], U.F(20)) + 44; x -= w; U.Aplat(g, U.Encre, x, 668, w - 2, 52); U.Tx(g, t[i], U.F(20), U.Papier, x + 21, 681); string a = i == 0 ? "diapason" : "menu"; U.Zo(delegate { Presser(a); }, x, 660, w, 60); }
        U.Zo(delegate { OuvrirMenu(); Mc = 0; Presser("ok"); }, 24, 632, P.Equipe.Count * 72, 68); if (Opt("_mc", 1) == 1) U.Zo(delegate { OuvrirMenu(); Mc = 5; Presser("ok"); }, 1046, 52, 218, 158);
    }
    void PadDiapason(Graphics g) { string[] f = { "↑", "↓", "←", "→" }, a = { "haut", "bas", "gauche", "droite" }; for (int i = 0; i < 4; i++) { float x = 1130 + (i == 2 ? -74 : i == 3 ? 74 : 0), y = 340 + (i == 0 ? -74 : i == 1 ? 74 : 0); if (Pointeur) { U.Aplat(g, U.Encre, x - 35, y - 35, 70, 70); U.Ce(g, f[i], U.F(34), U.Papier, x, y - 24); } string k = a[i]; U.Zo(delegate { Presser(k); }, x - 35, y - 35, 70, 70); } }
}
