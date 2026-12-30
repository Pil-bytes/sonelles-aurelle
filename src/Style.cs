// Habillage de l'interface : aplats, cordes, signes des types, touches de clavier, carte du monde.
using System; using System.Collections.Generic; using System.Drawing; using System.Drawing.Drawing2D;
public static partial class U {
    static Color Me(Color a, Color b, float u) { u = Math.Max(0, Math.Min(1, u)); return Color.FromArgb((int)(a.A + (b.A - a.A) * u), (int)(a.R + (b.R - a.R) * u), (int)(a.G + (b.G - a.G) * u), (int)(a.B + (b.B - a.B) * u)); }
    static Color Cl(Color c, float u) { return Me(c, Color.FromArgb(c.A, 255, 255, 255), u); } static Color So(Color c, float u) { return Me(c, Color.FromArgb(c.A, 30, 20, 40), u); }
    static void Degr(Graphics g, GraphicsPath p, float y, float h, Color a, Color b) { using (LinearGradientBrush l = new LinearGradientBrush(new RectangleF(0, y - 1, 10, h + 2), a, b, 90f)) g.FillPath(l, p); }
    static string Cle(string n, float w, float h, Color c) { return n + (int)w + "x" + (int)h + "," + c.ToArgb(); }
    // Deux encres sur papier blanc : bleu nuit pour tout, corail pour ce qui est choisi. Aplats, angles droits, ni ombre ni dégradé.
    public static double Temps;
    public static void Aplat(Graphics g, Color c, float x, float y, float w, float h) { using (SolidBrush b = new SolidBrush(c)) g.FillRectangle(b, x, y, w, h); }
    static readonly Dictionary<string, KeyValuePair<int, double>> pincees = new Dictionary<string, KeyValuePair<int, double>>();
    /// Corde tendue de x1 à x2 : elle vibre un instant quand son numéro change, puis se repose.
    public static void Corde(Graphics g, string nom, int no, float x1, float x2, float y, Color c, float ep) {
        KeyValuePair<int, double> p; if (!pincees.TryGetValue(nom, out p) || p.Key != no || p.Value > Temps) pincees[nom] = p = new KeyValuePair<int, double>(no, Temps);
        Vibre(g, x1, x2, y, c, ep, Temps - p.Value);
    }
    public static void Vibre(Graphics g, float x1, float x2, float y, Color c, float ep, double t) {
        double a = 7 * Math.Exp(-5.5 * t); if (a < .35) { Aplat(g, c, x1, (float)Math.Round(y - ep / 2), x2 - x1, ep); return; }
        PointF[] f = new PointF[41]; for (int i = 0; i <= 40; i++) { double u = i / 40.0; f[i] = new PointF(x1 + (x2 - x1) * (float)u, y + (float)(a * (Math.Sin(u * Math.PI) * Math.Cos(t * 58) + .45 * Math.Sin(u * 3 * Math.PI) * Math.Cos(t * 121)))); } using (Pen q = new Pen(c, ep)) g.DrawLines(q, f);
    }
    /// Une ligne de liste : filet fin, ou aplat corail et corde pincée si elle est choisie.
    public static void Rang(Graphics g, string liste, int no, bool choisi, float x, float y, float w, float h) { Zo(no, x, y, w, h); if (choisi) { Aplat(g, Corail, x, y, w, h); Corde(g, liste, no, x, x + w, y + h, Encre, 2); } else Aplat(g, Filet, x, y + h - 1, w, 1); }
    public static Color Second(bool choisi) { return choisi ? Encre : Gris; }
    /// Barre plate ; c'est la longueur qui parle, la couleur ne change que lorsqu'il faut s'inquiéter.
    public static void Jauge(Graphics g, float x, float y, float w, float h, float v, Color c) { v = Math.Max(0, Math.Min(1, v)); Aplat(g, Filet, x, y, w, h); if (v > 0) Aplat(g, c, x, y, Math.Max(2, (float)Math.Round(w * v)), h); }
    public static Color Souffle(float v, Color plein) { return v > .5f ? plein : v > .22f ? Vif : Rouge; }
    /// Type d'un son : son signe en couleur, son nom en toutes lettres. Rend la largeur prise.
    public static float Type(Graphics g, int t, float x, float y) { if (t < 0) return 0; Glyphe(g, t, x + 8, y + 11, 7, Bestiaire.CT[t]); Tx(g, Bestiaire.Types[t], F(17), Encre, x + 22, y + 1); return 22 + Lg(g, Bestiaire.Types[t], F(17)) + 18; }
    /// Fond uni d'une vitrine, tiré du type de la créature.
    public static Color Vitrine(int t) { return Me(Bestiaire.CT[Math.Max(0, t)], Color.FromArgb(236, 240, 244), .56f); }
    /// Signe de chaque type, dessiné dans un carré de demi-côté r.
    /// Marque du genre d'une note : éclat plein au contact, ondes à distance, chevrons en soutien.
    public static void Genre(Graphics g, Note n, float x, float y, float r, Color c) {
        using (SolidBrush b = new SolidBrush(c)) using (Pen p = new Pen(c, r * .28f)) {
            if (n.Puiss == 0) { for (int i = 0; i < 2; i++) { float h = y - r * .75f + i * r * .85f; g.DrawLines(p, new PointF[] { new PointF(x - r * .8f, h + r * .7f), new PointF(x, h), new PointF(x + r * .8f, h + r * .7f) }); } return; }
            if (n.Physique) { PointF[] q = new PointF[12]; for (int i = 0; i < 12; i++) { double a = i * Math.PI / 6 - Math.PI / 2; float d = i % 2 == 0 ? r * 1.1f : r * .5f; q[i] = new PointF(x + (float)Math.Cos(a) * d, y + (float)Math.Sin(a) * d); } g.FillPolygon(b, q); return; }
            g.FillEllipse(b, x - r * .3f, y - r * .3f, r * .6f, r * .6f); g.DrawEllipse(p, x - r * .9f, y - r * .9f, r * 1.8f, r * 1.8f);
        }
    }
    public static void Glyphe(Graphics g, int t, float x, float y, float r, Color c) {
        GraphicsState s = g.Save(); g.TranslateTransform(x, y); g.ScaleTransform(r, r); using (Pen p = new Pen(c, .26f)) using (SolidBrush b = new SolidBrush(c)) { p.StartCap = p.EndCap = LineCap.Round; p.LineJoin = LineJoin.Round; switch (t) {
            case 0: for (int i = -1; i < 2; i++) g.DrawBezier(p, -.95f, i * .55f + .1f, -.35f, i * .55f - .55f, .35f, i * .55f + .65f, .95f, i * .55f); break;
            case 1: using (GraphicsPath q = new GraphicsPath()) { q.AddBezier(0, -1.1f, .15f, -.45f, .8f, -.15f, .72f, .4f); q.AddBezier(.72f, .4f, .62f, 1.15f, -.62f, 1.15f, -.72f, .4f); q.AddBezier(-.72f, .4f, -.76f, 0, -.4f, -.15f, -.32f, -.5f); q.AddBezier(-.32f, -.5f, -.15f, -.35f, .05f, -.7f, 0, -1.1f); g.FillPath(b, q); } break;
            case 2: using (GraphicsPath q = new GraphicsPath()) { q.AddBezier(-.8f, .8f, -1f, -.5f, .1f, -1f, .95f, -.95f); q.AddBezier(.95f, -.95f, 1f, .1f, .4f, 1.05f, -.8f, .8f); g.FillPath(b, q); } g.DrawLine(p, -1, 1, -.6f, .6f); break;
            case 3: { PointF[] q = new PointF[16]; for (int i = 0; i < 16; i++) { float h = i % 2 == 0 ? 1.05f : .5f; q[i] = new PointF((float)Math.Cos(i * .3927) * h, (float)Math.Sin(i * .3927) * h); } g.FillPolygon(b, q); break; }
            case 4: { PointF[] q = new PointF[6]; for (int i = 0; i < 6; i++) q[i] = new PointF((float)Math.Cos(i * 1.0472) * .9f, (float)Math.Sin(i * 1.0472) * .9f); g.DrawPolygon(p, q); g.FillEllipse(b, -.35f, -.35f, .7f, .7f); break; }
            case 5: g.FillEllipse(b, -1f, -.25f, .5f, .5f); for (int i = 0; i < 3; i++) { float h = .55f + i * .5f; g.DrawArc(p, -.85f - h, -h, h * 2, h * 2, -48, 96); } break;
            case 6: for (int i = -1; i < 2; i++) g.DrawLine(p, i * .55f, -.95f, i * .55f, .95f); g.DrawLine(p, -.95f, -.55f, .95f, -.55f); break;
            case 7: g.DrawBezier(p, -1, -.25f, .2f, -.25f, 1.1f, -.2f, .7f, -.8f); g.DrawBezier(p, .7f, -.8f, .5f, -1.05f, .15f, -.95f, .15f, -.7f); g.DrawBezier(p, -1, .25f, .3f, .25f, 1.35f, .25f, .8f, .8f); g.DrawBezier(p, .8f, .8f, .55f, 1f, .25f, .9f, .25f, .7f); g.DrawLine(p, -.7f, .75f, -.1f, .75f); break;
            default: g.DrawEllipse(p, -.85f, -.85f, 1.7f, 1.7f); g.DrawLine(p, -.55f, .55f, .55f, -.55f); break; } } g.Restore(s);
    }
    /// Page pleine : titre d'affiche, renseignement à sa suite, corde d'un bord à l'autre.
    public static void Page(Graphics g, string titre, string info, float droite) { Aplat(g, Papier, 0, 0, 1280, 720); Tx(g, titre, T(60), Encre, 54, 20); if (info != "") Tx(g, info, F(19), Gris, 54 + Lg(g, titre, T(60)) + 22, 56); Corde(g, "page", titre.GetHashCode(), 0, droite, 98, Encre, 2); }
    static readonly string[] Touches = { "← →", "↑ ↓", "Entrée", "Échap", "←→", "Maj" };
    /// Une touche de clavier ; rend sa largeur.
    public static float Touche(Graphics g, string s, float x, float y, Color c) { float w = (float)Math.Ceiling(Lg(g, s, F(15))) + 14; x = (float)Math.Round(x); y = (float)Math.Round(y); using (Pen q = new Pen(c, 1)) { SmoothingMode m = g.SmoothingMode; g.SmoothingMode = SmoothingMode.None; g.DrawRectangle(q, x, y, w, 22); g.SmoothingMode = m; } Ce(g, s, F(15), c, x + w / 2, y + 2); return w; }
    /// Ligne d'aide écrite « touche : effet », séparée par des blancs, montrée avec des touches.
    public static void Aide(Graphics g, string s, float x, float y) { Aide(g, s, x, y, Gris); }
    public static void Aide(Graphics g, string s, float x, float y, Color c) { foreach (string m0 in s.Split(new string[] { "     " }, StringSplitOptions.RemoveEmptyEntries)) { string m = m0.Trim(); int i = m.IndexOf(" : "); if (i > 0 && Array.IndexOf(Touches, m.Substring(0, i)) >= 0) { string t = m.Substring(0, i); float lt = Touche(g, t, x, y, c); m = m.Substring(i + 3); ZoneTouche(t, x, y, lt, x + lt + 8 + Lg(g, m, F(17))); x += lt + 8; } Tx(g, m, F(17), c, x, y + 1); x += Lg(g, m, F(17)) + 28; } }
    static float Hz(int x, int y) { unchecked { int n = x * 374761393 + y * 668265263; n = (n ^ (n >> 13)) * 1274126177; return ((n ^ (n >> 16)) & 0xffff) / 65535f; } }
    static float Br(float x, float y) { int i = (int)Math.Floor(x), j = (int)Math.Floor(y); float u = x - i, v = y - j; u = u * u * (3 - 2 * u); v = v * v * (3 - 2 * v); return (Hz(i, j) * (1 - u) + Hz(i + 1, j) * u) * (1 - v) + (Hz(i, j + 1) * (1 - u) + Hz(i + 1, j + 1) * u) * v; }
    static float Fb(float x, float y) { return Br(x, y) * .55f + Br(x * 2.1f + 7, y * 2.1f) * .28f + Br(x * 4.3f, y * 4.3f + 3) * .17f; }
    /// Place d'un lieu sur la carte du monde (repère de l'écran).
    public static PointF Lieu(Lieu l) { return new PointF(132 + (l.Cx - 1) * 168 + (Hz(l.Cx, l.Cy * 7) - .5f) * 44, 134 + (l.Cy - 1) * 70 + (Hz(l.Cy * 3, l.Cx) - .5f) * 24); }
    public static PointF[] Route(PointF a, PointF b) { float dx = b.X - a.X, dy = b.Y - a.Y, k = (Hz((int)(a.X + b.X), (int)(a.Y + b.Y)) - .5f) * .5f; PointF m = new PointF((a.X + b.X) / 2 - dy * k, (a.Y + b.Y) / 2 + dx * k); PointF[] r = new PointF[13]; for (int i = 0; i < 13; i++) { float u = i / 12f, v = 1 - u; r[i] = new PointF(a.X * v * v + 2 * m.X * u * v + b.X * u * u, a.Y * v * v + 2 * m.Y * u * v + b.Y * u * u); } return r; }
    /// Le pays peint : côte, reliefs et cultures ; les régions jamais approchées restent dans la brume.
    public static void Monde(Graphics g, List<Lieu> connus, int x0, int y0, int w, int h) {
        string cle = CleMonde(connus); System.Threading.Tasks.Task<Bitmap> t; if (peints.TryGetValue(cle, out t)) {
#if WEB
            /* encore chez l'ouvrier */ if (!t.IsCompleted) { using (SolidBrush b = new SolidBrush(Color.FromArgb(134, 194, 200))) g.FillRectangle(b, x0, y0, w, h); return; }
#endif
            g.DrawImageUnscaled(t.Result, x0, y0); return; } Preparer(connus, x0, y0, w, h); Monde(g, connus, x0, y0, w, h);
    }
    static readonly Dictionary<string, System.Threading.Tasks.Task<Bitmap>> peints = new Dictionary<string, System.Threading.Tasks.Task<Bitmap>>(); static string CleMonde(List<Lieu> l) { string c = ""; foreach (Lieu q in l) c += "," + q.Id; return c; }
    /// Peint la carte à l'avance, pour que la page s'ouvre sans attendre.
    public static void Preparer(List<Lieu> connus, int x0, int y0, int w, int h) { string cle = CleMonde(connus); if (peints.ContainsKey(cle)) return; foreach (System.Threading.Tasks.Task<Bitmap> v in peints.Values) v.ContinueWith(delegate(System.Threading.Tasks.Task<Bitmap> q) { q.Result.Dispose(); }); peints.Clear(); List<Lieu> copie = new List<Lieu>(connus); 
#if WEB
        System.Threading.Tasks.TaskCompletionSource<Bitmap> rendu = new System.Threading.Tasks.TaskCompletionSource<Bitmap>(); peints[cle] = rendu.Task; Action<byte[]> fait = delegate(byte[] o) { Bitmap b = new Bitmap(w, h, System.Drawing.Imaging.PixelFormat.Format32bppPArgb); using (Graphics k = Graphics.FromImage(b)) { k.SmoothingMode = SmoothingMode.AntiAlias; Peindre(k, copie, x0, y0, w, h, o); } rendu.SetResult(b); }; Ouvriers.Octets("carte=" + x0 + "," + y0 + "," + w + "," + h + cle, fait); }
#else
        peints[cle] = System.Threading.Tasks.Task.Factory.StartNew(delegate { Bitmap b = new Bitmap(w, h, System.Drawing.Imaging.PixelFormat.Format32bppPArgb); using (Graphics k = Graphics.FromImage(b)) { k.SmoothingMode = SmoothingMode.AntiAlias; Peindre(k, copie, x0, y0, w, h, null); } return b; }); }
#endif
    /// Le calcul point par point (chez un ouvrier dans le navigateur) : couleur, hauteur, part de terre connue.
    internal static void Champs(List<Lieu> connus, int x0, int y0, int w, int h, out int[] px, out float[] ter, out float[] br) { {
            int W = w / 2, H = h / 2; px = new int[W * H]; float[] ht = new float[W * H]; int n = Atlas.L.Count; PointF[] c = new PointF[n]; Color[] so = new Color[n]; bool[] vu = new bool[n]; for (int i = 0; i < n; i++) { Lieu l = Atlas.L[i]; PointF q = Lieu(l); c[i] = new PointF((q.X - x0) / 2, (q.Y - y0) / 2); so[i] = Me(Atlas.Bio(l.Biome).Sol, Color.FromArgb(196, 190, 140), .22f); vu[i] = connus.Contains(l); }
            ter = new float[W * H]; br = new float[W * H]; Color[] co = new Color[W * H]; for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) { float s = 0, sv = 0, sp = 0, R = 0, V = 0, B = 0, bo = (Fb(x * .035f, y * .035f) - .5f) * 26, bx = x + bo, by = y + (Fb(x * .035f + 40, y * .035f) - .5f) * 22; for (int i = 0; i < n; i++) { float dx = (bx - c[i].X) * .80f, dy = (by - c[i].Y) * 1.25f, d = dx * dx + dy * dy, e = (float)Math.Exp(-d / 820), f = (float)Math.Exp(-d / 420) + 1e-9f; s += e; if (vu[i]) sv += f; sp += f; R += so[i].R * f; V += so[i].G * f; B += so[i].B * f; } int o = y * W + x; ter[o] = s; br[o] = sv / sp; co[o] = Color.FromArgb((int)(R / sp), (int)(V / sp), (int)(B / sp)); ht[o] = Fb(x * .06f, y * .08f) * 8 + Math.Min(1, s) * 5; }
            for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) { int o = y * W + x; float s = ter[o]; Color q; if (s < .42f) { float u = s / .42f; q = Me(Color.FromArgb(64, 122, 150), Color.FromArgb(134, 194, 200), u * u); if (u > .80f && u < .86f || u > .62f && u < .655f) q = Cl(q, .22f); q = Cl(q, (Fb(x * .02f, y * .09f) - .5f) * .2f + .06f); } else { float om = x > 0 && y > 0 ? (ht[o] - ht[o - W - 1]) * .22f : 0; q = s < .47f ? Color.FromArgb(240, 222, 170) : Me(co[o], Cl(co[o], .25f), Fb(x * .12f, y * .12f)); q = om > 0 ? Cl(q, Math.Min(.35f, om)) : So(q, Math.Min(.35f, -om)); } float m = 1 - br[o]; m = Math.Max(0, Math.Min(1, (m - .35f) * 2.6f)); if (s < .30f) m *= .0f; else if (s < .42f) m *= (s - .30f) / .12f; q = Me(q, Me(Color.FromArgb(222, 214, 204), Color.FromArgb(244, 238, 228), Fb(x * .05f, y * .07f)), m * .93f); px[o] = q.ToArgb(); } } }
    static void Peindre(Graphics k, List<Lieu> connus, int x0, int y0, int w, int h, byte[] recu) { {
            int W = w / 2, H = h / 2; int[] px; float[] ter, br; int n = Atlas.L.Count; PointF[] c = new PointF[n]; bool[] vu = new bool[n]; for (int i = 0; i < n; i++) { PointF q = Lieu(Atlas.L[i]); c[i] = new PointF((q.X - x0) / 2, (q.Y - y0) / 2); vu[i] = connus.Contains(Atlas.L[i]); }
            if (recu == null) Champs(connus, x0, y0, w, h, out px, out ter, out br); else { int m = W * H * 4; px = new int[W * H]; ter = new float[W * H]; br = new float[W * H]; Buffer.BlockCopy(recu, 0, px, 0, m); Buffer.BlockCopy(recu, m, ter, 0, m); Buffer.BlockCopy(recu, 2 * m, br, 0, m); }
            using (Bitmap b = new Bitmap(W, H, System.Drawing.Imaging.PixelFormat.Format32bppArgb)) { System.Drawing.Imaging.BitmapData bd = b.LockBits(new Rectangle(0, 0, W, H), System.Drawing.Imaging.ImageLockMode.WriteOnly, System.Drawing.Imaging.PixelFormat.Format32bppArgb); System.Runtime.InteropServices.Marshal.Copy(px, 0, bd.Scan0, px.Length); b.UnlockBits(bd); GraphicsState s = k.Save(); { k.InterpolationMode = InterpolationMode.HighQualityBicubic; k.PixelOffsetMode = PixelOffsetMode.Half; k.DrawImage(b, new Rectangle(0, 0, w, h), 0, 0, W, H, GraphicsUnit.Pixel); }
                Random r = new Random(4); List<PointF> pl = new List<PointF>(); for (int t = 0; t < 2600; t++) { float x = 14 + (float)r.NextDouble() * (w - 28), y = 16 + (float)r.NextDouble() * (h - 30); int o = (int)(y / 2) * W + (int)(x / 2); if (ter[o] < .52f || br[o] < .7f) continue; int bi = 0; float bd2 = 1e9f; for (int i = 0; i < n; i++) { float d = (c[i].X * 2 - x) * (c[i].X * 2 - x) * .5f + (c[i].Y * 2 - y) * (c[i].Y * 2 - y); if (d < bd2) { bd2 = d; bi = i; } } if (!vu[bi] || bd2 < 520) continue; bool pris = false; foreach (PointF q in pl) if (Math.Abs(q.X - x) < 15 && Math.Abs(q.Y - y) < 10) { pris = true; break; } if (!pris) foreach (Sortie e in Atlas.L[bi].Sorties) foreach (PointF q in Route(Lieu(Atlas.L[bi]), Lieu(Atlas.Par(e.Vers)))) if (Math.Abs(q.X - x0 - x) < 17 && Math.Abs(q.Y - y0 - y) < 12) pris = true; if (pris) continue; pl.Add(new PointF(x, y)); }
                pl.Sort(delegate(PointF a, PointF q) { return a.Y.CompareTo(q.Y); }); foreach (PointF q in pl) { int bi = 0; float d0 = 1e9f; for (int i = 0; i < n; i++) { float d = (c[i].X * 2 - q.X) * (c[i].X * 2 - q.X) * .5f + (c[i].Y * 2 - q.Y) * (c[i].Y * 2 - q.Y); if (d < d0) { d0 = d; bi = i; } } Motif(k, Atlas.L[bi].Biome, q.X, q.Y, .8f + .4f * Hz((int)q.X, (int)q.Y)); }
                k.Restore(s); } }
    }
    static void Motif(Graphics g, string biome, float x, float y, float t) {
        GraphicsState s = g.Save(); g.TranslateTransform(x, y); g.ScaleTransform(t, t); Color v = Atlas.Bio(biome).Sol; switch (biome) {
            case "carriere": case "volcan": case "neige": case "hauteurs": case "cite": case "grotte": case "crypte": { Color c = biome == "volcan" ? Color.FromArgb(112, 82, 84) : biome == "carriere" ? Color.FromArgb(178, 140, 108) : Color.FromArgb(140, 146, 164); PointF[] a = { new PointF(-10, 5), new PointF(-1, -10), new PointF(9, 5) }, o = { new PointF(-1, -10), new PointF(9, 5), new PointF(1, 5) }; using (SolidBrush b = new SolidBrush(c)) g.FillPolygon(b, a); using (SolidBrush b = new SolidBrush(So(c, .3f))) g.FillPolygon(b, o); if (biome != "carriere") using (SolidBrush b = new SolidBrush(biome == "volcan" ? Color.FromArgb(240, 130, 60) : Color.White)) g.FillPolygon(b, new PointF[] { new PointF(-1, -10), new PointF(-4.2f, -4.6f), new PointF(-1, -6), new PointF(2.4f, -4.4f) }); break; }
            case "cote": using (Pen p = new Pen(Color.FromArgb(150, 116, 74), 1.8f)) g.DrawBezier(p, 0, 5, -1, 0, 0, -4, 3, -7); using (Pen p = new Pen(Color.FromArgb(86, 142, 76), 2f)) for (int i = 0; i < 4; i++) { double a = -2.9 + i * .9; g.DrawBezier(p, 3, -7, 3 + (float)Math.Cos(a) * 4, -10, 3 + (float)Math.Cos(a) * 6, -8, 3 + (float)Math.Cos(a) * 8, -4); } break;
            default: { Color c = Me(So(v, .34f), Color.FromArgb(60, 110, 70), .25f); using (SolidBrush b = new SolidBrush(Color.FromArgb(50, 30, 30, 40))) g.FillEllipse(b, -5, 2, 13, 5); using (Pen p = new Pen(Color.FromArgb(104, 74, 54), 2)) g.DrawLine(p, 0, 5, 0, -1); using (SolidBrush b = new SolidBrush(c)) g.FillEllipse(b, -6, -10, 12, 11); using (SolidBrush b = new SolidBrush(Cl(c, .24f))) g.FillEllipse(b, -4.5f, -9.4f, 7, 6); break; } } g.Restore(s);
    }
    /// Petit village.
    public static void Village(Graphics g, float x, float y, Color toit) { for (int i = 0; i < 3; i++) { float a = x + (i - 1) * 11, b = y + (i == 1 ? 3 : -3); using (SolidBrush q = new SolidBrush(Papier)) g.FillRectangle(q, a - 5, b - 3, 10, 9); using (SolidBrush q = new SolidBrush(toit)) g.FillPolygon(q, new PointF[] { new PointF(a - 7, b - 2), new PointF(a, b - 10), new PointF(a + 7, b - 2) }); using (Pen q = new Pen(Encre, 1.3f)) { g.DrawRectangle(q, a - 5, b - 2, 10, 8); g.DrawPolygon(q, new PointF[] { new PointF(a - 7, b - 2), new PointF(a, b - 10), new PointF(a + 7, b - 2) }); } } }
}
