// Le peu de System.Drawing dont le jeu se sert, rejoué sur les toiles 2D de la page.
using System; using System.Collections.Generic; using System.Drawing.Drawing2D; using System.Drawing.Imaging; using System.Drawing.Text; using System.Runtime.InteropServices; using System.Runtime.InteropServices.JavaScript;
static partial class T2 {
    const string M = "toile";
    [JSImport("creer", M)] internal static partial int Creer(int w, int h, double echelle); [JSImport("effacer", M)] internal static partial void Jeter(int id); [JSImport("pixels", M)] internal static partial void Pixels(int id, int w, int h, [JSMarshalAs<JSType.MemoryView>] Span<byte> rgba);
    [JSImport("vider", M)] internal static partial void Vider(int id); [JSImport("rect", M)] internal static partial void Rect(int id, double x, double y, double w, double h, int c, bool trou); [JSImport("trace", M)] internal static partial void Trace(int id, [JSMarshalAs<JSType.Array<JSType.Number>>] double[] d, int fond, int trait, double ep, bool rond);
    [JSImport("degrade", M)] internal static partial void Degrade(int id, [JSMarshalAs<JSType.Array<JSType.Number>>] double[] d, double y0, double y1, int a, int b); [JSImport("image", M)] internal static partial void Image(int id, int src, double x, double y, double w, double h, int teinte);
    [JSImport("texte", M)] internal static partial void Texte(int id, string s, int police, double taille, int c, double x, double y); [JSImport("largeur", M)] internal static partial double Largeur(string s, int police, double taille);
    [JSImport("sauver", M)] internal static partial void Sauver(int id); [JSImport("rendre", M)] internal static partial void Rendre(int id); [JSImport("decouper", M)] internal static partial void Decouper(int id, double x, double y, double w, double h); [JSImport("bouger", M)] internal static partial void Bouger(int id, double x, double y); [JSImport("tourner", M)] internal static partial void Tourner(int id, double deg); [JSImport("grossir", M)] internal static partial void Grossir(int id, double x, double y); [JSImport("remettre", M)] internal static partial void Remettre(int id);
}
namespace System.Drawing {
    public enum GraphicsUnit { Pixel } public enum FontStyle { Regular, Bold } [Flags] public enum StringFormatFlags { MeasureTrailingSpaces = 0x800 } public enum RotateFlipType { RotateNoneFlipY }
    public sealed class StringFormat { public StringFormatFlags FormatFlags; public static readonly StringFormat GenericTypographic = new StringFormat(); public StringFormat() { } public StringFormat(StringFormat a) { FormatFlags = a.FormatFlags; } }
    /// Deux polices seulement : 0 le texte courant, 1 les titres.
    public sealed class Font : IDisposable { public readonly string Name; public readonly float Size; internal readonly int No; public Font(string n, float t, GraphicsUnit u) { Name = n; Size = t; No = n.Contains("Bold") ? 1 : 0; } public Font(string n, float t, FontStyle s, GraphicsUnit u) : this(n, t, u) { } public void Dispose() { } }
    public abstract class Brush : IDisposable { public void Dispose() { } } public sealed class SolidBrush : Brush { internal readonly int C; public SolidBrush(Color c) { C = c.ToArgb(); } }
    public sealed class Pen : IDisposable { internal readonly int C; internal readonly float E; public LineCap StartCap, EndCap; public LineJoin LineJoin; public Pen(Color c, float e) { C = c.ToArgb(); E = e; } public void Dispose() { } }
    public sealed class Bitmap : IDisposable {
        /// Netteté des toiles gardées : points réels par point du jeu.
        public static double Finesse = 1; internal int Id; public readonly int Width, Height; public readonly PixelFormat PixelFormat; byte[] px; GCHandle prise;
        public Bitmap(int w, int h, PixelFormat f) { Width = w; Height = h; PixelFormat = f; Id = T2.Creer(w, h, f == PixelFormat.Format32bppPArgb ? Finesse : 1); } internal Bitmap(int id, int w, int h) { Id = id; Width = w; Height = h; }
        public static Bitmap Ecran(int w, int h) { return new Bitmap(0, w, h); }
        public BitmapData LockBits(Rectangle r, ImageLockMode m, PixelFormat f) { px = new byte[Width * Height * 4]; prise = GCHandle.Alloc(px, GCHandleType.Pinned); BitmapData d = new BitmapData(); d.Scan0 = prise.AddrOfPinnedObject(); return d; }
        public void UnlockBits(BitmapData d) { prise.Free(); for (int i = 0; i < px.Length; i += 4) { byte b = px[i]; px[i] = px[i + 2]; px[i + 2] = b; if (PixelFormat == PixelFormat.Format32bppRgb) px[i + 3] = 255; } T2.Pixels(Id, Width, Height, px); px = null; }
        /// Image relue de la carte graphique : déjà en rouge, vert, bleu, mais tête en bas.
        internal void Lue(BitmapData d) { prise.Free(); byte[] q = new byte[px.Length]; int l = Width * 4; for (int y = 0; y < Height; y++) Buffer.BlockCopy(px, (Height - 1 - y) * l, q, y * l, l); T2.Pixels(Id, Width, Height, q); px = null; }
        public void Dispose() { if (Id > 0) T2.Jeter(Id); Id = -1; } ~Bitmap() { if (Id > 0) Perdus.Enqueue(Id); }
        static readonly System.Collections.Concurrent.ConcurrentQueue<int> Perdus = new System.Collections.Concurrent.ConcurrentQueue<int>(); public static void Balayer() { int i; while (Perdus.TryDequeue(out i)) T2.Jeter(i); }
    }
    public sealed class Graphics : IDisposable {
        readonly int id; public SmoothingMode SmoothingMode; public CompositingMode CompositingMode; public InterpolationMode InterpolationMode; public PixelOffsetMode PixelOffsetMode; public TextRenderingHint TextRenderingHint; Graphics(int i) { id = i; }
        public static Graphics FromImage(Bitmap b) { return new Graphics(b.Id); } public void Dispose() { }
        static int F(Brush b) { return ((SolidBrush)b).C; } static readonly double[] Rien = new double[0];
        public void Clear(Color c) { T2.Vider(id); if (c.A > 0) T2.Rect(id, 0, 0, 9999, 9999, c.ToArgb(), false); }
        public void FillRectangle(Brush b, float x, float y, float w, float h) { T2.Rect(id, x, y, w, h, F(b), CompositingMode == CompositingMode.SourceCopy); } public void FillRectangle(Brush b, RectangleF r) { FillRectangle(b, r.X, r.Y, r.Width, r.Height); }
        public void DrawRectangle(Pen p, float x, float y, float w, float h) { double d = SmoothingMode == SmoothingMode.None ? .5 : 0; T2.Trace(id, new double[] { 0, x + d, y + d, 1, x + w + d, y + d, 1, x + w + d, y + h + d, 1, x + d, y + h + d, 4 }, 0, p.C, p.E, false); }
        static double[] Ov(float x, float y, float w, float h) { return new double[] { 3, x + w / 2, y + h / 2, w / 2, h / 2, 0, 360 }; }
        public void FillEllipse(Brush b, float x, float y, float w, float h) { T2.Trace(id, Ov(x, y, w, h), F(b), 0, 0, false); } public void DrawEllipse(Pen p, float x, float y, float w, float h) { Trait(p, Ov(x, y, w, h)); }
        public void DrawArc(Pen p, float x, float y, float w, float h, float a, float s) { Trait(p, new double[] { 3, x + w / 2, y + h / 2, w / 2, h / 2, a, a + s }); }
        void Trait(Pen p, double[] d) { T2.Trace(id, d, 0, p.C, p.E, p.StartCap == LineCap.Round); }
        static double[] Li(PointF[] p, bool ferme) { double[] d = new double[p.Length * 3 + (ferme ? 1 : 0)]; for (int i = 0; i < p.Length; i++) { d[i * 3] = i == 0 ? 0 : 1; d[i * 3 + 1] = p[i].X; d[i * 3 + 2] = p[i].Y; } if (ferme) d[p.Length * 3] = 4; return d; }
        public void FillPolygon(Brush b, PointF[] p) { T2.Trace(id, Li(p, true), F(b), 0, 0, false); } public void DrawPolygon(Pen p, PointF[] q) { Trait(p, Li(q, true)); } public void DrawLines(Pen p, PointF[] q) { Trait(p, Li(q, false)); }
        public void DrawLine(Pen p, float a, float b, float c, float d) { Trait(p, new double[] { 0, a, b, 1, c, d }); } public void DrawLine(Pen p, PointF a, PointF b) { DrawLine(p, a.X, a.Y, b.X, b.Y); } public void DrawBezier(Pen p, float a, float b, float c, float d, float e, float f, float g, float h) { Trait(p, new double[] { 0, a, b, 2, c, d, e, f, g, h }); }
        public void FillPath(Brush b, GraphicsPath p) { LinearGradientBrush l = b as LinearGradientBrush; if (l != null) T2.Degrade(id, p.D.ToArray(), l.R.Y, l.R.Bottom, l.A, l.B); else T2.Trace(id, p.D.ToArray(), F(b), 0, 0, false); }
        public void DrawImage(Bitmap b, float x, float y, float w, float h) { T2.Image(id, b.Id, x, y, w, h, 0); } public void DrawImageUnscaled(Bitmap b, int x, int y) { T2.Image(id, b.Id, x, y, b.Width, b.Height, 0); }
        public void DrawImage(Bitmap b, Rectangle d, int x, int y, int w, int h, GraphicsUnit u) { T2.Image(id, b.Id, d.X, d.Y, d.Width, d.Height, 0); } public void DrawImage(Bitmap b, Rectangle d, int x, int y, int w, int h, GraphicsUnit u, ImageAttributes a) { T2.Image(id, b.Id, d.X, d.Y, d.Width, d.Height, a.Teinte); }
        // Mêmes proportions que la police de Windows : ligne de 1,2 et base à 0,794.
        const float Ligne = 1.2f, Base = .794f;
        public void DrawString(string s, Font f, Brush b, float x, float y, StringFormat q) { T2.Texte(id, s, f.No, f.Size, F(b), x, y + f.Size * Base); }
        public void DrawString(string s, Font f, Brush b, RectangleF r, StringFormat q) { float y = r.Y; foreach (string l in Lignes(s, f, r.Width)) { if (y + f.Size > r.Bottom + 1 && y > r.Y) break; if (l != "") DrawString(l, f, b, r.X, y, q); y += f.Size * Ligne; } }
        public SizeF MeasureString(string s, Font f, int w, StringFormat q) { if (w >= 4000 && s.IndexOf('\n') < 0) return new SizeF((float)T2.Largeur(s, f.No, f.Size), f.Size * Ligne); float m = 0; List<string> l = Lignes(s, f, w); foreach (string c in l) m = Math.Max(m, (float)T2.Largeur(c, f.No, f.Size)); return new SizeF(m, l.Count * f.Size * Ligne); }
        static string clef; static List<string> dern;
        static List<string> Lignes(string s, Font f, float w) {
            string k = f.No + "," + f.Size + "," + w + s; if (k == clef) return dern; List<string> r = new List<string>(); foreach (string p in s.Replace("\r", "").Split('\n')) { string c = ""; foreach (string m in p.Split(' ')) { string e = c == "" ? m : c + " " + m; if (c != "" && T2.Largeur(e, f.No, f.Size) > w) { r.Add(c); c = m; } else c = e; } r.Add(c); } clef = k; dern = r; return r;
        }
        public GraphicsState Save() { T2.Sauver(id); return new GraphicsState(); } public void Restore(GraphicsState s) { T2.Rendre(id); } public void SetClip(RectangleF r) { T2.Decouper(id, r.X, r.Y, r.Width, r.Height); } public void TranslateTransform(float x, float y) { T2.Bouger(id, x, y); } public void RotateTransform(float a) { T2.Tourner(id, a); } public void ScaleTransform(float x, float y) { T2.Grossir(id, x, y); } public void ResetTransform() { T2.Remettre(id); }
    }
}
namespace System.Drawing.Drawing2D {
    public enum SmoothingMode { Default, AntiAlias, None } public enum CompositingMode { SourceOver, SourceCopy } public enum InterpolationMode { Default, HighQualityBicubic } public enum PixelOffsetMode { Default, Half } public enum LineCap { Flat, Round } public enum LineJoin { Miter, Round } public sealed class GraphicsState { }
    public sealed class GraphicsPath : IDisposable { internal readonly List<double> D = new List<double>(); public void AddBezier(float a, float b, float c, float d, float e, float f, float g, float h) { D.AddRange(new double[] { D.Count == 0 ? 0 : 1, a, b, 2, c, d, e, f, g, h }); } public void Dispose() { } }
    public sealed class LinearGradientBrush : Brush { internal RectangleF R; internal int A, B; public LinearGradientBrush(RectangleF r, Color a, Color b, float angle) { R = r; A = a.ToArgb(); B = b.ToArgb(); } }
}
namespace System.Drawing.Imaging {
    public enum PixelFormat { Format32bppArgb, Format32bppPArgb, Format32bppRgb } public enum ImageLockMode { ReadOnly, WriteOnly } public sealed class BitmapData { public IntPtr Scan0; }
    /// Seul usage du jeu : une silhouette d'une couleur unie, donnée par la dernière ligne.
    public sealed class ColorMatrix { internal readonly float[][] M; public ColorMatrix(float[][] m) { M = m; } } public sealed class ImageAttributes : IDisposable { internal int Teinte; public void SetColorMatrix(ColorMatrix m) { float[] l = m.M[4]; Teinte = Color.FromArgb((int)(l[0] * 255), (int)(l[1] * 255), (int)(l[2] * 255)).ToArgb(); } public void Dispose() { } }
}
namespace System.Drawing.Text { public enum TextRenderingHint { Default, AntiAliasGridFit } }
