// Interface 2D : couleurs, caractères, textes, vitrines.
using System; using System.Collections.Generic; using System.Drawing; using System.Drawing.Drawing2D;
public static partial class U {
    public static readonly Color Encre = Color.FromArgb(24, 38, 76), Papier = Color.FromArgb(245, 247, 248), Filet = Color.FromArgb(214, 220, 228), Corail = Color.FromArgb(255, 122, 100), Vif = Color.FromArgb(212, 66, 44), Rouge = Color.FromArgb(170, 26, 56), Vert = Color.FromArgb(22, 116, 88), Gris = Color.FromArgb(88, 100, 128), Pale = Color.FromArgb(152, 162, 182);
    static readonly Dictionary<int, Font> fs = new Dictionary<int, Font>(), ts = new Dictionary<int, Font>(); static readonly StringFormat sf = new StringFormat(StringFormat.GenericTypographic); static U() { sf.FormatFlags |= StringFormatFlags.MeasureTrailingSpaces; }
    static Font Creer(string nom, string secours, FontStyle st, int t) { Font f = new Font(nom, t, GraphicsUnit.Pixel); if (f.Name == nom) return f; f.Dispose(); return new Font(secours, t, st, GraphicsUnit.Pixel); }
    /// Texte courant, et titres d'affiche.
    public static Font F(int t) { Font f; if (!fs.TryGetValue(t, out f)) fs[t] = f = Creer("Bahnschrift SemiCondensed", "Segoe UI Semibold", FontStyle.Regular, t); return f; }
    public static Font T(int t) { Font f; if (!ts.TryGetValue(t, out f)) ts[t] = f = Creer("Bahnschrift SemiBold Condensed", "Segoe UI", FontStyle.Bold, t); return f; }
    // Écrire coûte cher, recopier presque rien : chaque texte n'est composé qu'une fois.
    static readonly Dictionary<string, Bitmap> mots = new Dictionary<string, Bitmap>(); static readonly Dictionary<string, float> largeurs = new Dictionary<string, float>();
    public static void Mot(Graphics g, string cle, int x, int y, int w, int h, Action<Graphics> d) { Bitmap b; if (!mots.TryGetValue(cle, out b)) { if (mots.Count > 900) { foreach (Bitmap q in mots.Values) q.Dispose(); mots.Clear(); } b = new Bitmap(Math.Max(1, w), Math.Max(1, h), System.Drawing.Imaging.PixelFormat.Format32bppPArgb); using (Graphics k = Graphics.FromImage(b)) { k.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit; d(k); } mots[cle] = b; } g.DrawImage(b, new Rectangle(x, y, b.Width, b.Height), 0, 0, b.Width, b.Height, GraphicsUnit.Pixel); }
    public static void Tx(Graphics g, string s, Font f, Color c, float x, float y) { if (s == "") return; Mot(g, s + "|" + f.Name + f.Size + "|" + c.ToArgb(), (int)Math.Round(x) - 2, (int)Math.Round(y) - Haut(f), (int)Lg(g, s, f) + 7, (int)(f.Size * 1.7f) + 4, delegate(Graphics k) { using (SolidBrush b = new SolidBrush(c)) k.DrawString(s, f, b, 2, Haut(f) + Cale(f), sf); }); }
    /// Ces caractères posent leurs accents au-dessus de la ligne : place gardée en haut, et texte recalé au milieu de sa ligne.
    static int Haut(Font f) { return (int)(f.Size * .25f) + 1; } static int Cale(Font f) { return (int)Math.Round(f.Size * .1f); }
    public static void Tx(Graphics g, string s, Font f, Color c, RectangleF r) { if (s == "") return; s = Lie(s); Mot(g, s + "|" + f.Name + f.Size + "|" + c.ToArgb() + "|" + (int)r.Width + "x" + (int)r.Height, (int)Math.Round(r.X) - 2, (int)Math.Round(r.Y) - Haut(f), (int)r.Width + 6, (int)r.Height + Haut(f) + 8, delegate(Graphics k) { using (SolidBrush b = new SolidBrush(c)) k.DrawString(s, f, b, new RectangleF(2, Haut(f) + Cale(f), r.Width, r.Height), StringFormat.GenericTypographic); }); }
    /// Texte qui change à chaque image (réplique en train de s'écrire) : tracé directement.
    public static void Vivant(Graphics g, string s, Font f, Color c, RectangleF r) { using (SolidBrush b = new SolidBrush(c)) { r.Y += Cale(f); g.DrawString(s, f, b, r, StringFormat.GenericTypographic); } }
    public static float Lg(Graphics g, string s, Font f) { float l; string k = s + "|" + f.Name + f.Size; if (largeurs.TryGetValue(k, out l)) return l; if (largeurs.Count > 4000) largeurs.Clear(); return largeurs[k] = g.MeasureString(s, f, 4000, sf).Width; }
    public static void Ce(Graphics g, string s, Font f, Color c, float x, float y) { Tx(g, s, f, c, x - Lg(g, s, f) / 2, y); }
    public static void Dr(Graphics g, string s, Font f, Color c, float x, float y) { Tx(g, s, f, c, x - Lg(g, s, f), y); }
    /// La ponctuation double reste collée à son mot en fin de ligne.
    static string Lie(string s) { return s.Replace("« ", "«\u00a0").Replace(" »", "\u00a0»").Replace(" !", "\u00a0!").Replace(" ?", "\u00a0?").Replace(" :", "\u00a0:"); }
    public static float Hauteur(Graphics g, string s, Font f, float w) { return g.MeasureString(Lie(s), f, (int)w, StringFormat.GenericTypographic).Height; }
    // Dessins qui ne changent pas d'une image à l'autre : gardés tout faits, un par clé.
    static readonly Dictionary<string, Bitmap> faits = new Dictionary<string, Bitmap>();
    public static void Garde(Graphics g, string cle, int x, int y, int w, int h, Action<Graphics> d) { Bitmap b; if (!faits.TryGetValue(cle, out b)) { if (faits.Count > 260) { foreach (Bitmap q in faits.Values) q.Dispose(); faits.Clear(); } b = new Bitmap(Math.Max(1, w), Math.Max(1, h), System.Drawing.Imaging.PixelFormat.Format32bppPArgb); using (Graphics k = Graphics.FromImage(b)) { k.SmoothingMode = SmoothingMode.AntiAlias; k.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit; d(k); } faits[cle] = b; } g.DrawImage(b, new Rectangle(x, y, b.Width, b.Height), 0, 0, b.Width, b.Height, GraphicsUnit.Pixel); }
    public static void Trou(Graphics g, float x, float y, float w, float h) { CompositingMode m = g.CompositingMode; SmoothingMode s = g.SmoothingMode; g.SmoothingMode = SmoothingMode.None; g.CompositingMode = CompositingMode.SourceCopy; using (SolidBrush b = new SolidBrush(Color.Transparent)) g.FillRectangle(b, x, y, w, h); g.CompositingMode = m; g.SmoothingMode = s; }
}
public class Vig { public Objet O; public RectangleF R; public V3 Oeil, Cible; public float Fov; public Color Fond; }
