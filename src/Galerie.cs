using System; using System.Collections.Generic; using System.Diagnostics; using System.Drawing; using System.IO; using System.Windows.Forms;
public static class Galerie {
    public static Mb Forme(Espece e) { return Sculpteur.Creature(e.Corps, e.C1, e.C2, e.C3, e.Traits); }
    /// Au-delà de 1000 : la même créature avec un timbre rare, d'une autre couleur.
    public static Mb Forme(int n) { Espece e = Bestiaire.L[n % 1000]; if (n < 1000) return Forme(e); if (n >= 2000) return Sculpteur.Creature(e.Corps, Neg(e.C1), Neg(e.C2), Neg(e.C3), e.Traits); return Sculpteur.Creature(e.Corps, Autre(e.C1, e.Num), Autre(e.C2, e.Num), Color.FromArgb(244, 206, 110), e.Traits); }
    /// Couleurs de la cassette : le négatif.
    static Color Neg(Color c) { return Color.FromArgb(255 - c.R, 255 - c.G, 255 - c.B); }
    static Color Autre(Color c, int g) { float h = c.GetHue() + 150 + g % 3 * 25, s = Math.Max(.34f, c.GetSaturation()), l = Math.Max(.36f, Math.Min(.86f, c.GetBrightness() + .05f)); if (c.GetSaturation() < .15f && l > .7f) s = .25f; h = h % 360 / 60; float q = (1 - Math.Abs(2 * l - 1)) * s, x = q * (1 - Math.Abs(h % 2 - 1)), m = l - q / 2; float r = h < 1 || h >= 5 ? q : h < 2 || h >= 4 ? x : 0, v = h < 1 || h >= 3 && h < 4 ? x : h < 3 ? q : 0, b = h < 2 ? 0 : h < 3 || h >= 5 ? x : q; return Color.FromArgb((int)((r + m) * 255), (int)((v + m) * 255), (int)((b + m) * 255)); }
    /// Planches de toutes les créatures.
    public static void Lancer(string dos, Rendu r) {
        Stopwatch s = Stopwatch.StartNew(); int n = 0, tris = 0; for (int p = 0; p < 3; p++) using (Bitmap b = new Bitmap(1800, 1100)) { using (Graphics g = Graphics.FromImage(b)) { g.Clear(Color.FromArgb(238, 230, 210)); using (Font f = new Font("Segoe UI", 15, GraphicsUnit.Pixel)) for (int i = 0; i < 50 && n < Bestiaire.N; i++, n++) { Espece e = Bestiaire.L[n]; Mb mb = Forme(e); tris += mb.I.Count / 3; Mesh m = new Mesh(mb); using (Bitmap c = r.Icone(m, 256)) g.DrawImage(c, i % 10 * 180 + 6, i / 10 * 218 + 2, 172, 186); m.Liberer(); g.DrawString((n + 1) + " " + e.Nom, f, Brushes.Black, i % 10 * 180 + 6, i / 10 * 218 + 190); } } b.Save(Path.Combine(dos, "creatures-" + (p + 1) + ".png")); }
        File.WriteAllText(Path.Combine(dos, "galerie.txt"), n + " créatures, " + tris / n + " triangles en moyenne, " + s.ElapsedMilliseconds / n + " ms chacune\r\n" + GL.Carte);
    }
}
