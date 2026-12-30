// Les écrans : titre, affichage en jeu, dialogues, boutique, menu et ses pages.
using System; using System.Collections.Generic; using System.Drawing; using System.Drawing.Drawing2D; using System.Drawing.Imaging;
public partial class Jeu {
    /// Page qui couvre tout l'écran : inutile de dessiner le monde derrière.
    bool Couvert { get { return E == Et.Menu && Mp >= 0 || E == Et.Surnom || E == Et.Boutique || E == Et.Depart || E == Et.Evolue || E == Et.Carton || E == Et.Berceau || E == Et.Eclot; } }
    public void Interface(Graphics g, List<Vig> v) {
        g.CompositingMode = CompositingMode.SourceOver; g.SmoothingMode = SmoothingMode.AntiAlias; g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit; U.Temps = Temps;
        switch (E) {
            case Et.Titre: UiTitre(g); break; case Et.Nom: UiNom(g); break; case Et.Combat: if (Cb != null) Cb.Ui(g); break; case Et.Monde: if (Fondu < .98f) Hud(g); break;
            case Et.Dialogue: case Et.Choix: UiDialogue(g, v); break; case Et.Menu: UiMenu(g, v); break; case Et.Evolue: UiEvolution(g, v); break; case Et.Boutique: UiBoutique(g, v); break;
            case Et.Surnom: UiMenu(g, v); UiSurnom(g); break; case Et.Carton: UiCarton(g); break; case Et.Depart: UiDepart(g, v); break; case Et.Voyage: UiVoyage(g); break; case Et.Berceau: UiBerceau(g, v); break; case Et.Eclot: UiEclot(g, v); break; case Et.Diapason: UiDiapason(g); break; case Et.Concert: UiConcert(g); break;
        }
        if (AttenteT > .1f) U.Vibre(g, 520, 760, 360, U.Papier, 3, Fr(Temps * 1.2) / 1.2);
        if (Toasts.Count > 0 && E != Et.Titre) { float a = Math.Min(1, Math.Min(ToastT * 5, (2.6f - ToastT) * 4)); Font f = U.F(21); float w = U.Lg(g, Toasts[0], f) + 56, y = -46 + 46 * a; U.Aplat(g, U.Encre, 640 - w / 2, y, w, 46); U.Ce(g, Toasts[0], f, U.Papier, 640, y + 10); }
    }
    static void Ombre(Graphics g, string s, Font f, Color c, float x, float y) {
        int w = (int)U.Lg(g, s, f) / 2 + 6, h = (int)(f.Size * 1.5f) + 8;
        U.Garde(g, s + "|" + f.Name + f.Size + "|" + c.ToArgb(), (int)Math.Round(x) - w, (int)Math.Round(y) - 4, w * 2, h, delegate(Graphics k) { for (int i = 0; i < 9; i++) if (i != 4) U.Ce(k, s, f, U.Encre, w + (i % 3 - 1) * 2, 4 + (i / 3 - 1) * 2); U.Ce(k, s, f, c, w, 4); });
    }
    /// Portrait d'une créature, réduit une fois pour toutes à la taille demandée.
    public void Photo(Graphics g, int forme, float x, float y, float t, bool silhouette) { Bitmap b = Icone(forme); if (b != null) U.Mot(g, "photo" + forme + "," + t + silhouette, (int)x, (int)y, (int)t, (int)t, delegate(Graphics k) { k.InterpolationMode = InterpolationMode.HighQualityBicubic; Reduire(k, b, 0, 0, t, silhouette); }); }
    static void Reduire(Graphics g, Bitmap b, float x, float y, float t, bool silhouette) {
        if (!silhouette) { g.DrawImage(b, x, y, t, t); return; }
        using (ImageAttributes ia = new ImageAttributes()) { ColorMatrix m = new ColorMatrix(new float[][] { new float[] { 0, 0, 0, 0, 0 }, new float[] { 0, 0, 0, 0, 0 }, new float[] { 0, 0, 0, 0, 0 }, new float[] { 0, 0, 0, 1, 0 }, new float[] { .70f, .74f, .80f, 0, 1 } }); ia.SetColorMatrix(m); g.DrawImage(b, new Rectangle((int)x, (int)y, (int)t, (int)t), 0, 0, b.Width, b.Height, GraphicsUnit.Pixel, ia); }
    }
    static Color Vie(Sonelle s) { return U.Souffle(s.Pv / (float)s.Max, U.Encre); }
    Vig Vitrine(Graphics g, int forme, float x, float y, float w, float h) { U.Trou(g, x, y, w, h); return VCreature(forme, new RectangleF(x, y, w, h), U.Vitrine(Bestiaire.L[forme % 1000].T1)); }
    void Champ(Graphics g, float x, float y, float w, Color c) { U.Tx(g, Saisie + (Fr(Temps * 1.6) < .5 ? "|" : ""), U.T(48), c, x, y); U.Corde(g, "champ", Saisie.Length, x, x + w, y + 64, c, 2); }

    // ---- avant la partie : une affiche à gauche, le pays à droite
    void UiTitre(Graphics g) {
        U.Aplat(g, U.Encre, 0, 0, 480, 720); U.Tx(g, "Les Sonelles", U.T(88), U.Papier, 52, 84); U.Tx(g, "d'Aurelle", U.T(88), U.Papier, 52, 168); U.Corde(g, "titre", CurT, 0, 480, 296, U.Corail, 3); U.Tx(g, "Ce qui reste d'une voix", U.F(26), U.Corail, 56, 318);
        List<string> o = new List<string>(); if (Sauvee != null) o.Add("Reprendre avec " + Sauvee.Nom); o.Add(Confirme ? "Effacer l'ancienne partie ?" : "Nouvelle partie"); o.Add("Quitter"); if (CodeOk) U.Tx(g, "On frappe, et quelqu'un ouvre au fond. Une clé tombe.", U.F(19), U.Papier, new RectangleF(56, 364, 370, 60));
        for (int i = 0; i < o.Count; i++) { float y = 624 - (o.Count - i) * 60; if (i == CurT) U.Aplat(g, U.Corail, 0, y, 480, 60); U.Tx(g, o[i], U.T(32), i == CurT ? U.Encre : U.Papier, 56, y + 10); }
    }
    void UiNom(Graphics g) {
        U.Aplat(g, U.Encre, 0, 0, 480, 720); U.Tx(g, "Comment", U.T(64), U.Papier, 52, 84); U.Tx(g, "t'appelle-t-on ?", U.T(64), U.Papier, 52, 148); Champ(g, 56, 268, 368, U.Corail);
        U.Tx(g, "Apparence " + (Look + 1) + " sur 6", U.F(24), U.Papier, 56, 400); U.Aide(g, "← → : changer d'apparence", 56, 440, U.Pale); U.Tx(g, ChoixRq ? "Mode Requiem" : "Mode normal", U.F(24), ChoixRq ? U.Corail : U.Papier, 56, 492); U.Tx(g, ChoixRq ? "Une Sonelle à bout de souffle perd sa voix pour toujours, et laisse une note." : "Une Sonelle à bout de souffle se repose, et revient.", U.F(18), U.Pale, new RectangleF(56, 526, 370, 56)); U.Aide(g, "↑ ↓ : changer de mode", 56, 590, U.Pale); U.Aide(g, "Entrée : partir     Échap : retour", 56, 640, U.Pale);
    }
    void UiSurnom(Graphics g) { Sonelle n = Gs(CurT); U.Aplat(g, U.Encre, 0, 228, 1280, 264); U.Tx(g, "Comment l'appeler ?", U.T(44), U.Papier, 56, 252); Champ(g, 56, 324, 420, U.Corail); U.Aide(g, "Entrée : valider     Échap : annuler     Laisser vide pour " + (n == null ? "" : n.E.Nom), 56, 440, U.Pale); }
    void UiCarton(Graphics g) {
        U.Aplat(g, U.Encre, 0, 0, 1280, 720); float h = U.Hauteur(g, CartonTxt, U.T(40), 860); int a = (int)(255 * Math.Min(1, CartonT * 1.4f));
        U.Vivant(g, CartonTxt, U.T(40), Color.FromArgb(a, U.Papier), new RectangleF(160, 340 - h / 2, 860, h + 40)); U.Vibre(g, 0, 128, 366, U.Corail, 3, CartonT); if (CartonT > 1.5f) U.Aide(g, "Entrée : continuer", 160, 640, U.Pale);
    }
    void UiDepart(Graphics g, List<Vig> v) {
        U.Aplat(g, U.Papier, 0, 0, 1280, 720); U.Tx(g, "Laquelle s'est endormie contre toi ?", U.T(44), U.Encre, 40, 14);
        for (int i = 0; i < 3; i++) { Espece e = Bestiaire.L[Starters[i]]; float x = i * 427, w = i == 2 ? 426 : 427; bool o = i == CurT; v.Add(Vitrine(g, Starters[i], x, 80, w, 360)); if (o) U.Aplat(g, U.Corail, x, 440, w, 280); if (o) U.Corde(g, "depart", i, x, x + w, 440, U.Encre, 3);
            U.Tx(g, e.Nom, U.T(44), U.Encre, x + 40, 456); float t = x + 40; t += U.Type(g, e.T1, t, 512); U.Type(g, e.T2, t, 512); U.Tx(g, e.Texte, U.F(19), U.Encre, new RectangleF(x + 40, 548, w - 72, 110)); }
        U.Aide(g, "← → : regarder     Entrée : choisir", 40, 684, U.Encre);
    }
    void UiVoyage(Graphics g) {
        List<Lieu> l = Villes(); U.Aplat(g, U.Encre, 0, 0, 480, 720); U.Tx(g, "Suivre l'eau", U.T(60), U.Papier, 52, 24); int n = Math.Min(9, l.Count), d = Math.Max(0, Math.Min(l.Count - n, CurT - 5)); { bool o = CurT == l.Count; float y = 120 + n * 52 + 12; if (o) { U.Aplat(g, U.Corail, 0, y, 480, 52); U.Corde(g, "voyage", 99, 0, 480, y + 52, U.Papier, 2); } U.Tx(g, "Jeter 100 éclats dans l'eau", U.F(22), o ? U.Encre : U.Papier, 56, y + 12); }
        for (int i = d; i < d + n; i++) { float y = 120 + (i - d) * 52; bool o = i == CurT; if (o) { U.Aplat(g, U.Corail, 0, y, 480, 52); U.Corde(g, "voyage", i, 0, 480, y + 52, U.Papier, 2); } U.Tx(g, l[i].Nom, U.T(28), o ? U.Encre : U.Papier, 56, y + 8); if (l[i].Id == L.Id) U.Dr(g, "tu es ici", U.F(18), o ? U.Encre : U.Pale, 448, y + 15); }
        U.Aide(g, "Entrée : partir     Échap : rester ici", 56, 676, U.Pale);
    }

    // ---- dans le monde
    void Invite(Graphics g) { string t; if (Proche(out t) == null) return; float lt = U.Lg(g, "Entrée", U.F(15)) + 14, w = U.Lg(g, t, U.F(22)) + lt + 60, x = 640 - w / 2; U.Aplat(g, U.Encre, x, 664, w, 56); U.Touche(g, "Entrée", x + 24, 681, U.Papier); U.Tx(g, t, U.F(22), U.Papier, x + 36 + lt, 678); }
    void Hud(Graphics g) {
        HudVeillees(g); if (Sil > .6f) { Invite(g); return; } string[] o = Etage > 0 ? null : Objectif(); if (o != null) {
            float h = U.Hauteur(g, o[1], U.F(19), 336); U.Aplat(g, U.Encre, 0, 24, 384, 52 + h); U.Tx(g, o[0], U.T(23), U.Corail, 24, 32); U.Tx(g, o[1], U.F(19), U.Papier, new RectangleF(24, 63, 344, h + 6)); V3 c;
            if (CibleMonde(out c)) { c.Y = Ter.Haut(c.X, c.Z) + 2.7f; PointF p = EcranDe(c); if (c.Z > H.Z + 9 || p.X < 30 || p.X > 1250 || p.Y < 40 || p.Y > 690) {
                double a = Math.Atan2(c.Z - H.Z, c.X - H.X); float x = 640 + (float)Math.Cos(a) * 270, y = 370 + (float)Math.Sin(a) * 215; GraphicsState s = g.Save(); g.TranslateTransform(x, y); g.RotateTransform((float)(a * 180 / Math.PI)); PointF[] f = { new PointF(20, 0), new PointF(-10, -14), new PointF(-10, 14) };
                using (Pen q = new Pen(U.Encre, 6)) g.DrawPolygon(q, f); using (SolidBrush b = new SolidBrush(U.Corail)) g.FillPolygon(b, f); g.Restore(s); Ombre(g, (int)Dist(c.X, c.Z, H.X, H.Z) + " m", U.F(19), U.Papier, x, y + 20); } } }
        foreach (Pnj n in Gens) { float d = Dist(n.X, n.Z, H.X, H.Z); if (d > 22) continue; if (n.D != null ? !P.Drap.Contains(n.D.Cle) && d < 12 : Propose(n)) { PointF p = EcranDe(new V3(n.X, Ter.Haut(n.X, n.Z) + 2.25f, n.Z)); Ombre(g, "!", U.T(44), n.D != null ? U.Corail : U.Papier, p.X, p.Y - 32); } }
        if (L.Ville && Dist(Ter.Boutique.X, Ter.Boutique.Z, H.X, H.Z) < 26) { PointF p = EcranDe(new V3(Ter.Boutique.X, Ter.Haut(Ter.Boutique.X, Ter.Boutique.Z) + 6.4f, Ter.Boutique.Z)); if (p.X > -60 && p.X < 1340 && p.Y > -80) Ombre(g, "Boutique", U.T(28), U.Papier, Math.Max(80, Math.Min(1200, p.X)), Math.Max(110, p.Y)); }
        foreach (Sortie s in L.Sorties) if (Dist(s.X, s.Z, H.X, H.Z) < 14) { PointF p = EcranDe(new V3(s.X, Ter.Haut(s.X, s.Z) + 1.2f, s.Z)); Ombre(g, "vers " + Atlas.Par(s.Vers).Nom, U.T(24), U.Papier, Math.Max(120, Math.Min(1160, p.X)), Math.Max(120, Math.Min(640, p.Y))); }
        for (int i = 0; i < P.Equipe.Count; i++) { Sonelle s = P.Equipe[i]; float x = 24 + i * 72; Photo(g, s.Forme, x, 632, 60, false); U.Aplat(g, U.Encre, x, 692, 60, 8); float r = s.Pv / (float)s.Max; U.Aplat(g, r > .22f ? U.Papier : U.Corail, x + 2, 694, Math.Max(1, 56 * r), 4); }
        UiPlan(g); Ombre(g, P.Eclats + " éclats", U.F(20), U.Papier, 1256 - U.Lg(g, P.Eclats + " éclats", U.F(20)) / 2, 18); if (Voile > 0) Ombre(g, "Voile feutré : " + (int)Voile + " s", U.F(19), U.Papier, 1155, Opt("_mc", 1) == 1 ? 236 : 48);
        Invite(g);
        if (BandeauT > 0) { float a = Math.Min(1, Math.Min((3.2f - BandeauT) * 3.2f, BandeauT * 3)), l = U.Lg(g, Bandeau, U.T(72)) + 104; a = 1 - (1 - a) * (1 - a) * (1 - a); float x = (a - 1) * l; U.Aplat(g, U.Encre, x, 452, l, 104); U.Tx(g, Bandeau, U.T(72), U.Papier, x + 52, 458); U.Corde(g, "lieu", Visites, x, x + l, 556, U.Corail, 3); }
    }
    bool Propose(Pnj n) { if (n.Id == "") return false; foreach (Bloc b in Histoire.Pnj(n.Id).B) if (P.Vrai(b.Cond)) { foreach (string s in b.L) if (s.StartsWith("> quete ") && s.EndsWith(" 1") && P.Qv(s.Split(' ')[2]) == 0) return true; return false; } return false; }
    void UiDialogue(Graphics g, List<Vig> v) {
        bool recit = Parle == "", por = ParleLook != "" && !ParleLook.StartsWith("objet=") && !ParleLook.StartsWith("espece="); Color fond = recit ? U.Encre : U.Papier; float x = por ? 296 : 120;
        U.Aplat(g, fond, 0, 536, 1280, 184); if (por) { U.Trou(g, 0, 472, 256, 248); v.Add(VPortrait(ParleLook, new RectangleF(0, 472, 256, 248), Color.FromArgb(150, 178, 206))); }
        if (!recit) U.Tx(g, Parle, U.T(30), U.Vif, x, 548); int t = Texte.Length > 270 ? 21 : 24; RectangleF r = new RectangleF(x, recit ? 568 : 588, por ? 912 : 1040, recit ? 140 : 126);
        U.Vivant(g, Texte.Substring(0, Math.Min(Texte.Length, (int)TxtT)), U.F(t), recit ? U.Papier : U.Encre, r); if (TxtT >= Texte.Length && E == Et.Dialogue) U.Touche(g, "Entrée", 1212, 688, recit ? U.Pale : U.Gris);
        if (E == Et.Choix) for (int i = 0; i < Opts.Length; i++) { string q = Opts[i].Split('=')[0]; float y = 520 - (Opts.Length - i) * 60; bool c = i == CurT; U.Aplat(g, c ? U.Corail : U.Papier, 580, y, 700, 60); if (c) U.Corde(g, "choix", i, 580, 1280, y + 60, U.Encre, 2); else U.Aplat(g, U.Filet, 580, y + 59, 700, 1); U.Tx(g, q, U.F(23), U.Encre, 612, y + 15); }
    }
    void UiBoutique(Graphics g, List<Vig> v) {
        U.Page(g, "La boutique", "", 848); U.Dr(g, P.Eclats + " éclats", U.T(30), U.Encre, 816, 48); float tx = 56;
        for (int i = 0; i < 5; i++) { float w = U.Lg(g, Objets.Rayons[i], U.F(22)); U.Tx(g, Objets.Rayons[i], U.F(22), i == Ray ? U.Encre : U.Gris, tx, 116); if (i == Ray) U.Aplat(g, U.Corail, tx, 146, w, 4); tx += w + 36; }
        List<Article> l = Rayon(); for (int i = 0; i < l.Count; i++) { Article a = l[i]; float y = 164 + i * 60; bool ok = Voix() >= a.Voix, eu = a.Unique && P.Ob(a.Id) > 0, o = i == CurT; U.Rang(g, "shop" + Ray, i, o, 0, y, 848, 60); IcoObjet(g, a.Id, 56, y + 4, 52); U.Tx(g, a.Nom, U.F(23), ok && !eu ? U.Encre : o ? U.Encre : U.Pale, 124, y + 16);
            string n = eu ? "déjà à toi" : a.Unique ? "" : P.Ob(a.Id) == 0 ? "" : "tu en as " + P.Ob(a.Id); U.Dr(g, n, U.F(18), U.Second(o), 664, y + 20); U.Dr(g, ok ? a.Prix + "" : "dès " + a.Voix + " Voix", U.F(23), o ? U.Encre : !ok ? U.Pale : P.Eclats >= a.Prix ? U.Encre : U.Rouge, 816, y + 16); }
        Article c = l[Math.Min(CurT, l.Count - 1)]; RectangleF r = new RectangleF(848, 0, 432, 340); U.Trou(g, r.X, r.Y, r.Width, r.Height); Mesh m = Gens3(c.Rayon == 4 ? LookAvec(c.Id) : "objet=" + c.Id); V3 ce = (m.Min + m.Max) * .5f; float ra = (m.Max - m.Min).Lg * .5f;
        Vig q = new Vig(); q.O = new Objet(); q.O.M = m; q.O.Ry = c.Rayon == 4 ? (float)Temps * .9f : .5f + .7f * (float)Math.Sin(Temps * .9); q.R = new RectangleF(r.X / 1280, 0, r.Width / 1280, r.Height / 720); q.Cible = ce; q.Oeil = ce + new V3(0, .36f, 1).Norm() * ra * 3.5f; q.Fov = .56f; q.Fond = Color.FromArgb(150, 178, 206); v.Add(q);
        U.Tx(g, c.Nom, U.T(38), U.Encre, 880, 356); U.Tx(g, c.Desc, U.F(20), U.Encre, new RectangleF(880, 408, 360, 100));
        if (Qte > 0) { U.Aplat(g, U.Encre, 848, 520, 432, 120); U.Tx(g, Qte + "", U.T(72), U.Corail, 880, 532); U.Dr(g, "à payer", U.F(18), U.Pale, 1240, 544); U.Dr(g, Qte * c.Prix + " éclats", U.T(32), U.Papier, 1240, 570); } else if (Merci != "") U.Tx(g, "« " + Merci + " »", U.F(21), U.Vif, new RectangleF(880, 528, 360, 100));
        U.Aide(g, Qte > 0 ? "← → : un de plus ou de moins     ↑ ↓ : dix     Entrée : acheter     Échap : annuler" : "← → : rayon     ↑ ↓ : article     Entrée : acheter     Échap : sortir", 56, 684);
    }

    // ---- menu
    static string Duree(double t) { return (int)(t / 3600) + " h " + ((int)(t / 60) % 60).ToString("00"); }
    void UiAccueil(Graphics g) {
        U.Aplat(g, U.Encre, 0, 0, 400, 720); U.Tx(g, P.Nom, U.T(48), U.Papier, 54, 24); U.Tx(g, L.Nom, U.F(20), U.Pale, 56, 80);
        for (int i = 0; i < 9; i++) { bool o = i == Mc; float y = 124 + i * 60; if (o) { U.Aplat(g, U.Corail, 0, y, 400, 60); U.Corde(g, "menu", i, 0, 400, y + 60, U.Papier, 2); } U.Tx(g, Pages[Ordre[i]], U.T(32), o ? U.Encre : U.Papier, 56, y + 10); }
        U.Aplat(g, U.Papier, 400, 508, 880, 212); for (int i = 0; i < P.Equipe.Count; i++) { Sonelle s = P.Equipe[i]; float x = 432 + i * 88; Photo(g, s.Forme, x, 516, 76, false); U.Jauge(g, x, 596, 76, 6, s.Pv / (float)s.Max, Vie(s)); }
        string[] ob = Objectif(); if (ob != null) { U.Tx(g, ob[0], U.T(24), U.Vif, 432, 620); U.Tx(g, ob[1], U.F(19), U.Encre, new RectangleF(432, 652, 520, 60)); } else U.Tx(g, "Aucune quête suivie", U.F(19), U.Gris, 432, 624);
        int fin = Histoire.Quetes.FindAll(delegate(Quete q) { return P.Qv(q.Id) == 99; }).Count; string[] no = { "Voix", "Carnet", "Quêtes", "Éclats", "Temps de jeu" }, va = { Voix() + " sur 8", P.NbPris + " sur " + Bestiaire.N, fin + " sur " + Histoire.Quetes.Count, P.Eclats + "", Duree(P.Temps) };
        for (int i = 0; i < 5; i++) { float y = 526 + i * 36; U.Tx(g, no[i], U.F(20), U.Gris, 996, y); U.Dr(g, va[i], U.F(20), U.Encre, 1240, y); }
    }
    /// Objet du sac : photo de son modèle quand il en a un.
    void IcoObjet(Graphics g, string id, float x, float y, float t) { int k = Array.IndexOf(Objets.Grelots, id); Bitmap b = Objets.Par(id) != null && Objets.Par(id).Rayon < 4 ? IconeObjet(id) : null; if (b != null) U.Mot(g, "objet" + id + "," + t, (int)x, (int)y, (int)t, (int)t, delegate(Graphics q) { q.InterpolationMode = InterpolationMode.HighQualityBicubic; q.DrawImage(b, 0, 0, t, t); }); else if (k >= 0) Objets.Dessin(g, k, x + t / 2, y + t * .56f, t * .26f, true); }
    void UiMenu(Graphics g, List<Vig> v) {
        switch (Mp) { case 0: UiEquipe(g, v); break; case 1: UiCarnet(g, v); break; case 2: UiSac(g); break; case 3: UiQuetes(g); break; case 4: UiCarte(g); break; case 5: UiReglages(g); break; case 8: UiAccords(g); break; default: UiAccueil(g); break; }
    }
    void UiEquipe(Graphics g, List<Vig> v) {
        U.Page(g, "Équipe", Sel >= 0 ? "choisis la place à échanger" : "la première t'accompagne", 848); int lig = Math.Max(0, (CurT - 8) / 8 - 2); U.Tx(g, P.Reserve.Count == 0 ? "Réserve vide" : "Réserve : " + P.Reserve.Count, U.F(20), U.Gris, 56, 244);
        for (int i = 0; i < 9 + P.Reserve.Count; i++) { if (i == 6 || i == 7) continue; int rg = i / 8 - 1; if (i >= 8 && (rg < lig || rg > lig + 2)) continue; float x = 56 + i % 8 * 94, y = i < 8 ? 120 : 280 + (rg - lig) * 116; bool o = i == CurT; Sonelle s = Gs(i);
            if (o) { U.Aplat(g, U.Corail, x, y, 88, 108); U.Corde(g, "eq", i, x, x + 88, y + 108, U.Encre, 2); } else if (i == Sel) U.Aplat(g, U.Filet, x, y, 88, 108); else if (s == null) U.Aplat(g, U.Filet, x, y + 107, 88, 1); if (s == null) continue;
            Photo(g, s.Forme, x + 6, y + 2, 76, false); U.Tx(g, "niv. " + s.Niv, U.F(16), s.Ko && !o ? U.Rouge : U.Second(o), x + 8, y + 82); if (s.Rare) U.Tx(g, "★", U.F(15), U.Encre, x + 68, y + 4); }
        Sonelle c = Gs(CurT); if (Nt < 0) { if (c != null) U.Tx(g, "Voix " + c.VoixNom, U.F(18), U.Encre, 56, 646); string ac = ""; for (int i = 0; i < Math.Min(3, P.Equipe.Count); i++) ac += (i > 0 ? ", " : "Les trois premières tiennent ") + Harmonie.NomTon[P.Equipe[i].E.T1]; int ha = Harmonie.De(P); if (ha > 0 && P.Drap.Contains("_h" + ha)) ac = "Accord " + Harmonie.Noms[ha]; if (P.Equipe.Count > 2) U.Dr(g, ac, U.F(18), U.Encre, 816, 646); }
        if (c != null) {
            v.Add(Vitrine(g, c.Forme, 848, 0, 432, 268)); U.Tx(g, c.Nom, U.T(40), U.Encre, 880, 276); U.Dr(g, "niveau " + c.Niv, U.F(20), U.Gris, 1240, 294); float t = 880; t += U.Type(g, c.E.T1, t, 326); U.Type(g, c.E.T2, t, 326); U.Dr(g, "nature " + Bestiaire.Natures[c.Nature], U.F(17), U.Encre, 1240, 327);
            U.Tx(g, "Souffle", U.F(17), U.Gris, 880, 360); U.Dr(g, c.Pv + " sur " + c.Max, U.F(17), U.Encre, 1240, 360); U.Jauge(g, 880, 384, 360, 8, c.Pv / (float)c.Max, Vie(c)); int[] vq = { c.Att, c.Def, c.AttS, c.DefS, c.Vit }; for (int i = 0; i < 5; i++) { float sx = 880 + i * 74; bool haut = c.Nature / 5 == i && c.Nature % 5 != i, bas = c.Nature % 5 == i && c.Nature / 5 != i; string vs = vq[i] + ""; U.Tx(g, vs, U.T(32), haut ? U.Vert : bas ? U.Rouge : U.Encre, sx, 400); if (haut || bas) { float fx = sx + U.Lg(g, vs, U.T(32)) + 9, fy = 420, s = haut ? -1 : 1; using (SolidBrush fb = new SolidBrush(haut ? U.Vert : U.Rouge)) g.FillPolygon(fb, new PointF[] { new PointF(fx - 5, fy - 4 * s), new PointF(fx + 5, fy - 4 * s), new PointF(fx, fy + 5 * s) }); } U.Tx(g, Bestiaire.StatNom[i], U.F(15), U.Gris, sx, 438); }
            U.Tx(g, "Prochain niveau", U.F(16), U.Gris, 880, 470); U.Jauge(g, 1000, 478, 240, 4, c.Xp / (float)c.Besoin, U.Encre);
            for (int i = 0; i < c.Notes.Count; i++) { Note n = Bestiaire.Notes[c.Notes[i]]; float y = 500 + i * 52; U.Aplat(g, U.Filet, 880, y, 360, 1); U.Glyphe(g, n.Type, 889, y + 18, 7, Bestiaire.CT[n.Type]); U.Tx(g, n.Nom, U.F(19), U.Encre, 906, y + 6); U.Dr(g, "PP " + c.Pp[i] + "/" + n.PP, U.F(17), c.Pp[i] == 0 ? U.Rouge : U.Encre, 1240, y + 7); U.Genre(g, n, 889, y + 39, 6, U.Encre); U.Tx(g, (n.Puiss > 0 ? n.ForceT + (n.PrecT == "sûr" ? "" : ", précision " + n.PrecT) + (n.Effet != "" ? ", " : "") : "") + Bestiaire.DescEffet(n.Effet), U.F(15), U.Gris, 906, y + 29); }
        } else U.Aplat(g, U.Filet, 848, 0, 432, 268);
        if (c != null && Act >= 0) { float ax = Math.Min(528, 56 + CurT % 8 * 94 + 60), ay = 196; U.Aplat(g, U.Encre, ax, ay, 280, 168); for (int i = 0; i < 3; i++) { if (i == Act) U.Aplat(g, U.Corail, ax, ay + i * 56, 280, 56); U.Tx(g, Actions[i], U.F(22), i == Act ? U.Encre : U.Papier, ax + 24, ay + 14 + i * 56); } }
        if (c != null && Nt >= 0) { List<int> k = c.Connues(); U.Aplat(g, U.Papier, 0, 0, 848, 720); U.Tx(g, "Ses notes", U.T(60), U.Encre, 54, 20); U.Tx(g, c.Notes.Count + " choisies sur 4", U.F(19), c.Notes.Count < 4 ? U.Vif : U.Gris, 300, 56); U.Corde(g, "page", -7, 0, 848, 98, U.Encre, 2); int d = Math.Max(0, Math.Min(k.Count - 9, Nt - 4));
            for (int i = d; i < Math.Min(k.Count, d + 9); i++) { Note n = Bestiaire.Notes[k[i]]; float y = 108 + (i - d) * 62; bool p = c.Notes.Contains(n.Id), o = i == Nt; U.Rang(g, "notes", i, o, 0, y, 848, 62); if (p) U.Aplat(g, U.Encre, 0, y, 12, 62); U.Tx(g, n.Nom, U.F(22), p || o ? U.Encre : U.Gris, 56, y + 17); U.Type(g, n.Type, 300, y + 19); U.Genre(g, n, 428, y + 20, 7, U.Encre); U.Tx(g, n.ForceT + (n.Puiss > 0 ? ", " + n.PrecT : "") + ", PP " + n.PP, U.F(18), U.Encre, 444, y + 8); U.Tx(g, Bestiaire.DescEffet(n.Effet), U.F(16), U.Second(o), 444, y + 33); if (p) U.Dr(g, "choisie", U.F(18), U.Second(o), 816, y + 20); } }
        U.Aide(g, Nt >= 0 ? "Entrée : prendre ou laisser     Échap : retour" : Sel >= 0 ? "Entrée : échanger     Échap : annuler" : "Entrée : agir sur elle     Échap : retour", 56, 684);
    }
    void UiCarnet(Graphics g, List<Vig> v) {
        int vus = 0; foreach (int i in P.Vus) if (i < Bestiaire.N) vus++; U.Page(g, "Carnet", P.NbPris + (P.NbPris > 1 ? " accordées, " : " accordée, ") + vus + (vus > 1 ? " entendues sur " : " entendue sur ") + Bestiaire.N, 848); int lig = Math.Max(0, Math.Min(14, CurT / 8 - 2));
        for (int i = lig * 8; i < Math.Min(Bestiaire.N, lig * 8 + 40); i++) { float x = 56 + i % 8 * 94, y = 112 + (i / 8 - lig) * 112; bool pr = P.Pris.Contains(i), vu = P.Vus.Contains(i), o = i == CurT; if (o) { U.Aplat(g, U.Corail, x, y, 88, 108); U.Corde(g, "carnet", i, x, x + 88, y + 108, U.Encre, 2); } else if (!pr && !vu) U.Aplat(g, U.Filet, x + 28, y + 40, 32, 2);
            if (pr || vu) Photo(g, i, x + 6, y + 2, 76, !pr); U.Ce(g, i + 1 + "", U.F(16), o ? U.Encre : pr ? U.Encre : U.Pale, x + 44, y + 82); if (P.Drap.Contains("_r" + i)) U.Tx(g, "★", U.F(15), U.Encre, x + 68, y + 4); }
        Espece e = Bestiaire.L[CurT]; bool p = P.Pris.Contains(CurT), w = P.Vus.Contains(CurT); if (p) v.Add(Vitrine(g, CurT, 848, 0, 432, 360)); else { U.Aplat(g, U.Filet, 848, 0, 432, 360); if (w) { U.Aplat(g, Color.FromArgb(226, 230, 236), 848, 0, 432, 360); Photo(g, CurT, 934, 50, 260, true); } else U.Ce(g, CurT + 1 + "", U.T(200), U.Papier, 1064, 56); }
        U.Tx(g, w || p ? e.Nom : "Pas encore entendue", U.T(40), U.Encre, 880, 372); if (p) { float t = 880; t += U.Type(g, e.T1, t, 426); U.Type(g, e.T2, t, 426); U.Dr(g, e.Penchant < -.2f ? "joue au contact" : e.Penchant > .2f ? "joue à distance" : "joue des deux façons", U.F(17), U.Gris, 1240, 427); U.Tx(g, e.Texte, U.F(20), U.Encre, new RectangleF(880, 466, 360, 130)); } else if (w) U.Tx(g, "Entendue, jamais accordée", U.F(20), U.Gris, 880, 428);
        U.Tx(g, Trouver(CurT), U.F(18), U.Gris, new RectangleF(880, 604, 360, 70)); U.Aide(g, "Entrée : écouter son cri     Échap : retour", 56, 684);
    }
    void UiSac(Graphics g) {
        List<string> s = Sacs(); U.Page(g, "Sac", s.Count == 0 ? "rien, à part des miettes" : "", 1280); int d = Math.Max(0, CurT / 2 - 4) * 2;
        for (int i = d; i < Math.Min(s.Count, d + 12); i++) { float x = i % 2 * 640, y = 104 + (i - d) / 2 * 94; bool o = i == CurT; U.Rang(g, "sac", i, o, x, y, 640, 94); IcoObjet(g, s[i], x + 48, y + 11, 72); U.Tx(g, Histoire.Objets[s[i]][0], U.F(23), U.Encre, x + 140, y + 10); if (s[i].StartsWith("t_") && P.Ob("_p_" + s[i].Substring(2)) > 0) U.Dr(g, "sur toi", U.F(19), U.Second(o), x + 600, y + 13); else if (P.Ob(s[i]) > 1) U.Dr(g, P.Ob(s[i]) + "", U.T(28), U.Encre, x + 600, y + 6); U.Tx(g, Histoire.Objets[s[i]][1], U.F(17), U.Second(o), new RectangleF(x + 140, y + 42, 460, 46)); }
        if (Cible >= 0 && CurT < s.Count) { U.Aplat(g, U.Papier, 640, 0, 640, 720); U.Aplat(g, U.Encre, 640, 0, 640, 98); U.Tx(g, Histoire.Objets[s[CurT]][0] + ", pour qui ?", U.T(36), U.Papier, 680, 28); U.Dr(g, "reste " + P.Ob(s[CurT]), U.F(20), U.Pale, 1240, 42);
            for (int i = 0; i < P.Equipe.Count; i++) { Sonelle c = P.Equipe[i]; float y = 104 + i * 92; bool o = i == Cible; U.Rang(g, "cible", i, o, 640, y, 640, 92); Photo(g, c.Forme, 672, y + 8, 76, false); U.Tx(g, c.Nom, U.F(23), c.Ko && !o ? U.Rouge : U.Encre, 768, y + 18); U.Tx(g, "niv. " + c.Niv, U.F(18), U.Second(o), 768, y + 50); U.Tx(g, "Souffle", U.F(17), U.Second(o), 968, y + 14); U.Dr(g, c.Pv + " sur " + c.Max, U.F(17), U.Encre, 1240, y + 14); U.Jauge(g, 968, y + 37, 272, 6, c.Pv / (float)c.Max, o ? U.Encre : Vie(c)); U.Tx(g, "PP", U.F(17), U.Second(o), 968, y + 52); U.Jauge(g, 1000, y + 61, 240, 4, c.PartPp, U.Encre); } }
        U.Aide(g, Cible >= 0 ? "Entrée : donner     Échap : retour" : "Entrée : utiliser     Échap : retour", 56, 684);
    }
    void UiQuetes(Graphics g) {
        List<Quete> q = Qs(); int ft = Histoire.Quetes.FindAll(delegate(Quete z) { return P.Qv(z.Id) == 99; }).Count, d = Math.Max(0, CurT - 6); U.Page(g, "Quêtes", ft + (ft > 1 ? " terminées sur " : " terminée sur ") + Histoire.Quetes.Count, 1280);
        for (int i = d; i < Math.Min(q.Count, d + 7); i++) { float y = 104 + (i - d) * 80; int n = P.Qv(q[i].Id); bool o = i == CurT, fini = n == 99, su = P.Suivie == q[i].Id && !fini; U.Rang(g, "quetes", i, o, 0, y, 1280, 80); if (su) U.Aplat(g, U.Encre, 0, y, 12, 80); U.Tx(g, q[i].Titre, U.T(28), fini && !o ? U.Gris : U.Encre, 56, y + 8); if (!fini) U.Tx(g, q[i].E.ContainsKey(n) ? q[i].E[n][0] : "", U.F(19), U.Encre, 56, y + 44); else U.Tx(g, "Terminée", U.F(19), o ? U.Encre : U.Pale, 56, y + 44); U.Dr(g, su ? "suivie" : q[i].Principale ? "histoire" : "", U.F(19), o ? U.Encre : su ? U.Vif : U.Gris, 1224, y + 14); }
        if (q.Count < 3) U.Tx(g, "Les habitants marqués d'un ! ont une histoire à te confier.", U.F(20), U.Gris, 56, 128 + q.Count * 80); U.Aide(g, "Entrée : suivre cette quête     Échap : retour", 56, 684);
    }
    void UiReglages(Graphics g) {
        U.Page(g, "Réglages", "", 1280); for (int i = 0; i < Regl.Length; i++) { float y = 104 + i * 47; string[] r = Regl[i]; int w = Opt(r[1], RegDef[i]); bool o = i == CurT; U.Rang(g, "regl", i, o, 0, y, 784, 47); U.Tx(g, r[0], U.F(22), U.Encre, 56, y + 11); if (i < 2) for (int k = 0; k < 10; k++) U.Aplat(g, k < w ? U.Encre : o ? Color.FromArgb(232, 100, 80) : U.Filet, 520 + k * 24, y + 14, 20, 20); else U.Dr(g, r[2 + w % (r.Length - 2)], U.F(22), U.Encre, 756, y + 11); }
        string[] a = { "Clavier", "Flèches ou ZQSD", "Maj", "Entrée ou Espace", "R", "Échap", "F11", "Manette Xbox", "Stick ou croix", "X ou gâchette", "A", "Y", "B", "Menu" }, b = { "", "marcher", "courir", "parler, valider", "sortir le diapason", "menu, retour", "plein écran", "", "marcher", "courir", "parler, valider", "sortir le diapason", "retour", "menu" };
        float z = 116; for (int i = 0; i < a.Length; i++) { if (b[i] == "") { if (i > 0) z += 16; U.Tx(g, a[i], U.T(28), U.Encre, 840, z); z += 40; continue; } U.Tx(g, a[i], U.F(19), U.Gris, 840, z); U.Tx(g, b[i], U.F(19), U.Encre, 1040, z); z += 30; } U.Aide(g, "← → : changer     Échap : retour", 56, 684);
    }
    void UiAccords(Graphics g) {
        if (CurT == 1) { UiTrios(g); return; }
        U.Page(g, "Accords", "ta note à gauche, la Sonelle en face en haut", 1280); for (int i = 0; i < 8; i++) { U.Type(g, i, 180 + i * 88, 120); U.Aplat(g, U.Filet, 56, 156 + i * 62, 828, 1); U.Type(g, i, 56, 176 + i * 62); }
        for (int a = 0; a < 8; a++) for (int d = 0; d < 8; d++) { float e = Bestiaire.Effet1(a, d), x = 172 + d * 88, y = 157 + a * 62; if (e > 1.1f) { U.Aplat(g, U.Encre, x, y, 88, 61); U.Ce(g, "×1,5", U.T(24), U.Papier, x + 44, y + 16); } else if (e < .9f) U.Ce(g, "×0,7", U.F(20), U.Vif, x + 44, y + 19); }
        string[] t = { "Chaque son en domine deux et en craint deux. À deux types, les effets se cumulent.", "Une note du même type que celle qui la joue gagne un cinquième de force. Le Silence n'est ni fort ni faible.", "Note physique : la Sonelle va au contact. Son Attaque joue contre la Défense d'en face.", "Note spéciale : elle joue de loin. Son Attaque spéciale joue contre la Défense spéciale.", "Une nature monte une stat d'un dixième et en baisse une autre d'autant." }; float z = 152; foreach (string s in t) { U.Tx(g, s, U.F(19), U.Encre, new RectangleF(936, z, 300, 170)); z += U.Hauteur(g, s, U.F(19), 300) + 18; } U.Aide(g, "← → : accords d'équipe     Échap : retour", 56, 684);
    }
    public int Voix() { int n = 0; for (int i = 1; i < 9; i++) if (P.Drap.Contains("voix" + i)) n++; return n; }
    public static string Trouver(int i) { Espece e = Bestiaire.L[i]; List<string> l = new List<string>(); foreach (Lieu q in Atlas.L) if (q.Faune.Contains(i)) l.Add(q.Nom); if (l.Count > 0) return "Vit ici : " + string.Join(", ", l.ToArray()); if (e.Cache) return ""; if (e.Origine != i) return "Évolution de " + Bestiaire.L[i - 1].Nom + ", niveau " + Bestiaire.L[i - 1].Evo; return "On n'en parle que dans les vieux chants."; }
    void PreparerCarte() { U.Preparer(Connus(), 0, 0, 1280, 556); }
    void UiCarte(Graphics g) {
        Func<Lieu, PointF> po = U.Lieu; string cible = ""; string[] o = Objectif(); if (o != null) { string[] c = o[2].Split(':'); cible = c[0] == "pnj" ? Histoire.Pnj(c[1]).Lieu : c[1]; } List<Lieu> connus = Connus(); Lieu vu = connus[Math.Max(0, Math.Min(connus.Count - 1, CurT))];
        U.Aplat(g, U.Papier, 0, 0, 1280, 720); U.Monde(g, connus, 0, 0, 1280, 556); U.Tx(g, "Carte", U.T(60), U.Papier, 54, 20);
        foreach (Lieu l in connus) foreach (Sortie s in l.Sorties) { Lieu z = Atlas.Par(s.Vers); if (!connus.Contains(z) || string.CompareOrdinal(l.Id, z.Id) > 0) continue; using (Pen p = new Pen(U.Papier, 3)) { p.LineJoin = LineJoin.Round; g.DrawLines(p, U.Route(po(l), po(z))); } }
        foreach (Lieu l in connus) { PointF p = po(l); bool ici = l.Id == L.Id, ch = l == vu; if (l.Ville) U.Village(g, p.X, p.Y, Atlas.Bio(l.Biome).Toit); else { using (SolidBrush b = new SolidBrush(l.Donjon ? U.Encre : U.Papier)) g.FillEllipse(b, p.X - 8, p.Y - 8, 16, 16); using (Pen q = new Pen(l.Donjon ? U.Papier : U.Encre, 2)) g.DrawEllipse(q, p.X - 8, p.Y - 8, 16, 16); }
            float ly = p.Y + (l.Ville ? 15 : 11); if (ch) { float ln = U.Lg(g, l.Nom, U.F(18)) + 16; U.Aplat(g, U.Corail, p.X - ln / 2, ly, ln, 26); U.Corde(g, "carte", CurT, p.X - ln / 2, p.X + ln / 2, ly + 26, U.Encre, 2); U.Ce(g, l.Nom, U.F(18), U.Encre, p.X, ly + 2); } else Ombre(g, l.Nom, U.F(17), U.Papier, p.X, ly);
            if (ici) Ombre(g, "toi", U.T(22), U.Corail, p.X + 40, p.Y - 26); else if (l.Id == cible) Ombre(g, "quête", U.T(22), U.Corail, p.X + 50, p.Y - 26); else foreach (DefPnj d in Histoire.Pnjs) if (d.Lieu == l.Id && P.Visites.Contains(l.Id) && P.Vrai(d.Cond)) { Pnj n = new Pnj(); n.Id = d.Id; if (Propose(n)) { Ombre(g, "!", U.T(26), U.Papier, p.X + 26, p.Y - 28); break; } } }
        int nb = 0; foreach (int f in vu.Faune) if (P.Pris.Contains(f)) nb++; U.Tx(g, vu.Nom, U.T(40), U.Encre, 54, 566); U.Tx(g, vu.Faune.Count == 0 ? "Fontaine, boutique et habitants" : "Niveaux " + vu.Nmin + " à " + vu.Nmax + ", " + nb + " accordées sur " + vu.Faune.Count, U.F(19), U.Gris, 56, 618);
        for (int i = 0; i < vu.Faune.Count; i++) { int f = vu.Faune[i]; float x = 1232 - (vu.Faune.Count - i) * 72; bool pr = P.Pris.Contains(f); Bitmap b = P.Vus.Contains(f) || pr ? Icone(f) : null; if (b == null) U.Aplat(g, U.Filet, x + 22, 608, 24, 2); else Photo(g, f, x, 574, 68, !pr); }
        U.Aide(g, "← → : changer de lieu     Échap : retour" + (cible != "" && !connus.Contains(Atlas.Par(cible)) ? "     Ta quête mène plus loin que ce que tu connais" : ""), 56, 684);
    }
    void UiEvolution(Graphics g, List<Vig> v) {
        U.Aplat(g, U.Encre, 0, 0, 1280, 720); RectangleF r = new RectangleF(320, 0, 640, 540); U.Trou(g, r.X, r.Y, r.Width, r.Height); bool neuf = evFait || EvT > 1.2f && Math.Sin(EvT * EvT * 3.2) > 0; Color fv = U.Vitrine(Bestiaire.L[evAv % 1000].T1); Vig w = VCreature(neuf ? evAv + 1 : evAv, r, evFait ? fv : U.Encre); float f = evFait ? Math.Max(0, 1 - (EvT - 4.4f) * 1.6f) : Pas3(.6f, 2.2f, EvT); w.O.Eclat = f * 1.6f; w.O.G = evFait ? Geste.Joie : Geste.Aucun; w.O.Phase = .3f; v.Add(w);
        U.Vibre(g, 0, 1280, 540, U.Corail, 3, evFait ? EvT - 4.4f : Fr(EvT * 1.5) / 1.5); U.Ce(g, evFait ? evNom + " est maintenant " + Bestiaire.L[(evAv + 1) % 1000].Nom : evNom + " change de tonalité", U.T(48), U.Papier, 640, 566); string a = evFait ? "Entrée : continuer" : "Échap : pas maintenant"; U.Aide(g, a, 560, 650, U.Pale);
    }
}
