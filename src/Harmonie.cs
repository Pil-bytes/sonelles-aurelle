// Ce que les Sonelles font ensemble : accords d'équipe, mode Requiem, berceuses et œufs.
using System; using System.Collections.Generic; using System.Drawing;
/// Chaque type tient une note ; les trois premières Sonelles de l'équipe peuvent former un accord.
public static class Harmonie {
    static readonly int[] Ton = { 0, 2, 4, 5, 7, 9, 10, 11, -1 };
    public static readonly string[] NomTon = { "do", "ré", "mi", "fa", "sol", "la", "si bémol", "si", "aucune" }, Noms = { "", "majeur", "mineur", "dissonant", "suspendu", "diminué" };
    public static readonly string[] Effets = { "", "ta Sonelle reprend un peu de souffle à chaque tour", "tes notes frappent 12 % plus fort", "tu frappes 30 % plus fort, mais tu encaisses 20 % de plus", "tu encaisses 12 % de moins", "tes Sonelles sont 20 % plus rapides" };
    /// Accord de trois types : 0 aucun, puis l'ordre de Noms.
    public static int Accord(int a, int b, int c) {
        if (a < 0 || b < 0 || c < 0 || Ton[a] < 0 || Ton[b] < 0 || Ton[c] < 0 || a == b || b == c || a == c) return 0; int[] n = { Ton[a], Ton[b], Ton[c] };
        for (int r = 0; r < 3; r++) { int x = (n[(r + 1) % 3] - n[r] + 12) % 12, y = (n[(r + 2) % 3] - n[r] + 12) % 12; if (x > y) { int t = x; x = y; y = t; } if (x == 4 && y == 7) return 1; if (x == 3 && y == 7) return 2; if (y == 7 && (x == 5 || x == 2)) return 4; if (x == 3 && y == 6) return 5; }
        int f = 0; for (int i = 0; i < 3; i++) { int d = Math.Abs(n[i] - n[(i + 1) % 3]); d = Math.Min(d, 12 - d); if (d == 1 || d == 6) f++; } return f >= 2 ? 3 : 0;
    }
    /// Une Sonelle à deux types peut tenir l'une ou l'autre note : on garde le meilleur accord.
    public static int De(Partie p) {
        if (p.Equipe.Count < 3) return 0; for (int i = 0; i < 3; i++) if (p.Equipe[i].Ko) return 0; int m = 0;
        for (int k = 0; k < 8; k++) { int[] t = new int[3]; for (int i = 0; i < 3; i++) t[i] = (k >> i & 1) == 0 ? p.Equipe[i].E.T1 : p.Equipe[i].E.T2; int a = Accord(t[0], t[1], t[2]); if (a > 0 && (m == 0 || a < m)) m = a; } return m;
    }
}
public partial class Jeu {
    // ---- mode Requiem : une Sonelle à bout de souffle ne chantera plus, mais elle laisse sa plus belle note
    public bool Requiem { get { return P.Ob("_rq") > 0; } }
    void Deuil() {
        if (!Requiem) return; foreach (Sonelle s in P.Equipe.FindAll(delegate(Sonelle q) { return q.Ko; })) { P.Equipe.Remove(s); int b = -1; float f = -1; foreach (int n in s.Notes) { Note o = Bestiaire.Notes[n]; float v = o.Force + (o.Effet != "" ? 14 : 0); if (v > f) { f = v; b = n; } } s.Legs = b; P.Muettes.Add(s); P.Donner("derniere", 1); Toast(s.Nom + " a perdu sa voix. Il reste une note."); }
        while (P.Equipe.Count < 6 && P.Reserve.Count > 0 && (P.Equipe.Count == 0 || P.Premiere() == null)) { P.Equipe.Add(P.Reserve[0]); P.Reserve.RemoveAt(0); }
        if (P.Equipe.Count == 0) { int n = 5; foreach (Sonelle s in P.Muettes) n = Math.Max(n, s.Niv - 6); Sonelle o = new Sonelle(Adapter(Starters[R.Next(3)], n), n); P.Ajouter(o); Toast(o.Nom + " a entendu le silence. Elle reste avec toi."); }
    }
    // ---- le berceau de Nanette : deux Sonelles composent, un œuf écoute
    public const int TempsBerceau = 600, PasOeuf = 500; public int BerA = -1; float marche;
    public static bool Entente(Sonelle a, Sonelle b) { if (a == null || b == null || a == b || a.E.Rarete >= 1 || b.E.Rarete >= 1 || a.E.Cache || b.E.Cache) return false; foreach (int t in new int[] { a.E.T1, a.E.T2 }) if (t >= 0 && (t == b.E.T1 || t == b.E.T2)) return true; return a.E.Origine == b.E.Origine; }
    public List<Sonelle> Toutes() { List<Sonelle> l = new List<Sonelle>(P.Equipe); l.AddRange(P.Reserve); return l; }
    /// Le petit : l'espèce d'un parent, la nature de l'un, une note de l'autre, une voix entre les deux.
    public Sonelle Pondre(Sonelle a, Sonelle b) {
        if (R.Next(2) == 0) { Sonelle t = a; a = b; b = t; } Sonelle o = new Sonelle(a.E.Origine, Math.Max(5, Math.Min(a.Niv, b.Niv) / 2)); o.Nature = R.Next(2) == 0 ? a.Nature : b.Nature; List<int> k = b.Notes.FindAll(delegate(int n) { return !o.Connues().Contains(n); });
        if (k.Count > 0) { int n = k[R.Next(k.Count)]; if (o.Notes.Count >= 4) { o.Notes.RemoveAt(3); o.Pp.RemoveAt(3); } o.Heriter(n); } int v = (a.Voix % 100 + b.Voix % 100) / 2, d = a.Don > 0 && R.Next(4) == 0 ? a.Don : b.Don > 0 && R.Next(4) == 0 ? b.Don : R.Next(60) == 0 ? 1 + R.Next(2) : 0; o.Voix = v + d * 100; o.Rare = R.Next(a.Rare || b.Rare ? 8 : 40) == 0; return o;
    }
    /// Commande « berceau » de Nanette. Vrai si l'écran de choix s'ouvre.
    bool OuvrirBerceau() {
        List<string> l = new List<string>(); string nm = scNom, lk = scLook; if (P.Berceau.Count == 2) {
            Sonelle a = P.Berceau[0], b = P.Berceau[1]; int reste = TempsBerceau - (int)(P.Temps - P.Ob("_bt")); if (reste > 0) { int m = (reste + 59) / 60; l.Add(a.Nom + " et " + b.Nom + " en sont au " + (reste > 300 ? "premier couplet" : "refrain") + ". Reviens dans " + m + (m > 1 ? " minutes." : " minute.")); l.Add("> choix Je les laisse écrire=_bra|Je les reprends=_brr"); l.Add("?_brr > reprendre"); }
            else { P.Oeuf = Pondre(a, b); P.Obj["_od"] = 0; Rendre(); Au.Berceuse(a, b); l.Add("* " + a.Nom + " chante une ligne. " + b.Nom + " répond. À la fin, elles gardent la dernière note ensemble."); l.Add("Voilà. Et regarde ce qui les écoutait, au fond du berceau."); l.Add("* Un œuf tiède. En le portant à l'oreille, on entend quelqu'un fredonner."); l.Add("Marche avec lui. C'est le bruit de tes pas qui le réveillera."); }
        } else if (P.Oeuf != null) l.Add("Tu portes déjà un œuf. Laisse-le entendre une seule chanson à la fois."); else if (Toutes().Count < 3) l.Add("Il m'en faut deux, et il faut bien qu'il t'en reste une. Reviens quand vous serez trois."); else { E = Et.Berceau; CurT = 0; BerA = -1; return true; }
        Lancer(l, nm, lk); return true;
    }
    void Rendre() { foreach (Sonelle s in P.Berceau) if (P.Equipe.Count < 6) P.Equipe.Add(s); else P.Reserve.Add(s); P.Berceau.Clear(); }
    void MajBerceau() {
        List<Sonelle> t = Toutes(); CurT = Curseur(CurT, t.Count, 8); if (Ap("retour")) { if (BerA >= 0) { BerA = -1; return; } Avancer(); return; } if (!Ap("ok")) return; if (BerA < 0) { BerA = CurT; Au.Cri(t[CurT]); return; }
        Sonelle a = t[BerA], b = t[CurT]; if (!Entente(a, b)) { Bip(190); return; } bool ok = false; foreach (Sonelle s in P.Equipe) if (s != a && s != b && !s.Ko) ok = true; if (!ok) { Bip(190); Toast("Il doit te rester une Sonelle en forme"); return; }
        P.Equipe.Remove(a); P.Reserve.Remove(a); P.Equipe.Remove(b); P.Reserve.Remove(b); P.Berceau.Add(a); P.Berceau.Add(b); P.Obj["_bt"] = (int)P.Temps; Au.Cri(a); Au.Cri(b); Comp = H; Lancer(new List<string> { a.Nom + " et " + b.Nom + ", donc. Laisse-leur dix minutes. On n'écrit pas une berceuse en courant." }, scNom, scLook);
    }
    void Couver(float m) { if (P.Oeuf == null) return; marche += m; if (marche < 1) return; P.Obj["_od"] = P.Ob("_od") + (int)marche; marche -= (int)marche; if (P.Ob("_od") < PasOeuf) return; EvT = 0; evFait = false; if (Visuel) Prevoir("#" + P.Oeuf.Forme); E = Et.Eclot; }
    void MajEclot(float dt) {
        float a = EvT; EvT += dt; for (int i = 0; i < 4; i++) if (a < .6f + i * .5f && EvT >= .6f + i * .5f) Au.Note(523 * Math.Pow(2, i * 3 / 12.0), 2, .12, .5, 0); if (EvT > 2.8f && !evFait) { evFait = true; Jingle(); Au.Cri(P.Oeuf); }
        if (EvT > 3.6f && Ap("ok")) { Sonelle o = P.Oeuf; P.Oeuf = null; bool plein = P.Equipe.Count >= 6; P.Ajouter(o); if (o.Rare) P.Drap.Add("_r" + o.Sp); Toast(plein ? o.Nom + " attend dans la réserve" : o.Nom + " rejoint l'équipe"); E = Et.Monde; }
    }
    // ---- écrans
    void UiBerceau(Graphics g, List<Vig> v) {
        List<Sonelle> t = Toutes(); U.Page(g, "Le berceau", BerA < 0 ? "qui commence la berceuse ?" : "et qui lui répond ?", 848); int lig = Math.Max(0, CurT / 8 - 3); Sonelle pa = BerA >= 0 && BerA < t.Count ? t[BerA] : null;
        for (int i = lig * 8; i < Math.Min(t.Count, lig * 8 + 40); i++) { float x = 56 + i % 8 * 94, y = 112 + (i / 8 - lig) * 112; bool o = i == CurT; U.Glisse = true; U.Zo(i, x, y, 94, 112); bool non = pa != null && i != BerA && !Entente(pa, t[i]); if (o) { U.Aplat(g, U.Corail, x, y, 88, 108); U.Corde(g, "ber", i, x, x + 88, y + 108, U.Encre, 2); } else if (i == BerA) U.Aplat(g, U.Filet, x, y, 88, 108); Photo(g, t[i].Forme, x + 6, y + 2, 76, non); U.Tx(g, "niv. " + t[i].Niv, U.F(16), non && !o ? U.Pale : U.Second(o), x + 8, y + 82); }
        Sonelle c = t[Math.Min(CurT, t.Count - 1)]; v.Add(Vitrine(g, c.Forme, 848, 0, 432, 340)); U.Tx(g, c.Nom, U.T(40), U.Encre, 880, 352); float tx = 880; tx += U.Type(g, c.E.T1, tx, 406); U.Type(g, c.E.T2, tx, 406); U.Tx(g, "Nature " + Bestiaire.Natures[c.Nature] + "\nVoix " + c.VoixNom, U.F(19), U.Encre, new RectangleF(880, 444, 360, 60));
        U.Tx(g, pa == null ? "Il faut deux Sonelles qui partagent un type. Le petit prendra l'espèce de l'une, une note de l'autre." : c == pa ? pa.Nom + " attend quelqu'un." : Entente(pa, c) ? pa.Nom + " et " + c.Nom + " s'entendent. Le petit sera un " + pa.E.Nom.Replace(pa.E.Nom, Bestiaire.L[pa.E.Origine].Nom) + (pa.E.Origine == c.E.Origine ? "." : " ou un " + Bestiaire.L[c.E.Origine].Nom + ".") : pa.Nom + " et " + c.Nom + " n'ont rien à se chanter.", U.F(20), pa != null && c != pa && !Entente(pa, c) ? U.Rouge : U.Encre, new RectangleF(880, 520, 360, 130)); U.Aide(g, "Entrée : choisir     Échap : retour", 56, 684);
    }
    void UiEclot(Graphics g, List<Vig> v) {
        U.Aplat(g, U.Encre, 0, 0, 1280, 720); RectangleF r = new RectangleF(320, 0, 640, 540); U.Trou(g, r.X, r.Y, r.Width, r.Height); bool ne = EvT > 2.8f; if (ne) { Vig w = VCreature(P.Oeuf.Forme, r, U.Vitrine(P.Oeuf.E.T1)); w.O.G = Geste.Joie; w.O.Phase = .3f; w.O.Eclat = Math.Max(0, 1.4f - (EvT - 2.8f) * 1.6f); v.Add(w); }
        else { Mesh m = Gens3("objet=oeuf"); V3 c = (m.Min + m.Max) * .5f; Vig w = new Vig(); w.O = new Objet(); w.O.M = m; w.O.Ry = .25f * (float)Math.Sin(EvT * (6 + EvT * 9)); w.O.Eclat = Pas3(1.6f, 2.8f, EvT) * 1.5f; w.R = new RectangleF(r.X / 1280, 0, r.Width / 1280, r.Height / 720); w.Cible = c; w.Oeil = c + new V3(0, .25f, 1).Norm() * 4.2f; w.Fov = .56f; w.Fond = U.Encre; v.Add(w); }
        U.Vibre(g, 0, 1280, 540, U.Corail, 3, ne ? EvT - 2.8f : Fr(EvT * 1.5) / 1.5); U.Ce(g, ne ? P.Oeuf.E.Nom + (P.Oeuf.Rare ? ", timbre rare !" : " vient au monde") : "L'œuf répond à tes pas", U.T(48), U.Papier, 640, 566); if (ne) { string h = P.Oeuf.Herit.Count > 0 ? "Note reçue : " + Bestiaire.Notes[P.Oeuf.Herit[0]].Nom + ".  " : ""; U.Ce(g, h + "Nature " + Bestiaire.Natures[P.Oeuf.Nature] + ", voix " + P.Oeuf.VoixNom, U.F(20), U.Pale, 640, 628); U.Aide(g, "Entrée : continuer", 560, 672, U.Pale); }
    }
    /// Deuxième page des accords : ce que tient chaque type, et les trios déjà trouvés.
    void UiTrios(Graphics g) {
        U.Page(g, "Accords d'équipe", "les trois premières Sonelles jouent ensemble", 1280); U.Tx(g, "Chaque type tient une note", U.T(28), U.Encre, 56, 116); for (int i = 0; i < 9; i++) { float y = 166 + i * 52; U.Aplat(g, U.Filet, 56, y - 8, 380, 1); U.Type(g, i, 56, y + 4); U.Dr(g, Harmonie.NomTon[i], U.T(26), i == 8 ? U.Pale : U.Encre, 436, y); }
        U.Tx(g, "Trois notes, cinq accords", U.T(28), U.Encre, 520, 116); int ici = Harmonie.De(P); for (int i = 1; i < 6; i++) { float y = 166 + (i - 1) * 84; bool su = P.Drap.Contains("_h" + i); U.Aplat(g, U.Filet, 520, y - 8, 704, 1); if (i == ici && su) U.Aplat(g, U.Corail, 500, y, 8, 60); U.Tx(g, su ? "Accord " + Harmonie.Noms[i] : "Accord inconnu", U.T(30), su ? U.Encre : U.Pale, 520, y); U.Tx(g, su ? char.ToUpper(Harmonie.Effets[i][0]) + Harmonie.Effets[i].Substring(1) + "." : "Change l'ordre de l'équipe et écoute au premier combat.", U.F(19), su ? U.Encre : U.Gris, 520, y + 40); }
        string t = ""; for (int i = 0; i < Math.Min(3, P.Equipe.Count); i++) { Espece e = P.Equipe[i].E; t += (i > 0 ? ",  " : "") + P.Equipe[i].Nom + " : " + Harmonie.NomTon[e.T1] + (e.T2 >= 0 && e.T2 < 8 ? " ou " + Harmonie.NomTon[e.T2] : ""); } U.Tx(g, t, U.F(19), U.Encre, 520, 604); U.Aide(g, "← → : tableau des types     Échap : retour", 56, 684);
    }
}
