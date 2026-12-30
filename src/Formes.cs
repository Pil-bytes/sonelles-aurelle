// Construction de volumes : formes nettes (tubes, cônes, boîtes) et sculpture lisse (champ de distance).
using System; using System.Collections.Generic; using System.Drawing;

public class Mb {
    public List<Som> S = new List<Som>(); public List<int> I = new List<int>(); public V3 Anim; public int Os; public uint Mat; public Squelette Sq;
    /// Matière : métal et brillance de 0 à 1, couche de Matieres (-1 = aucune), force du relief.
    public static uint Ma(float metal, float brill, int couche, float force) { return (uint)((int)(metal * 255) | (int)(brill * 255) << 8 | (int)(force * 255) << 16 | (couche + 1) << 24); }
    public static readonly uint Metal = Ma(1, .8f, -1, 0), BoisM = Ma(0, .1f, Matieres.Bois, .8f); static readonly uint cOr = Col(Color.FromArgb(232, 178, 62)) & 0xffffff, cOr2 = Col(Color.FromArgb(216, 162, 60)) & 0xffffff, cBo = Col(Color.FromArgb(150, 92, 54)) & 0xffffff, cBo2 = Col(Color.FromArgb(140, 98, 66)) & 0xffffff, cBo3 = Col(Color.FromArgb(122, 82, 56)) & 0xffffff;
    /// L'or brille et le bois a des veines, sans avoir à le préciser partout.
    static uint Auto(uint c, uint m) { c &= 0xffffff; return c == cOr || c == cOr2 ? Metal : c == cBo || c == cBo2 || c == cBo3 ? BoisM : m; }
    public static uint Col(Color c, float lum) { return (uint)(c.R | c.G << 8 | c.B << 16 | (int)(255 * (1 - lum)) << 24); }
    public static uint Col(Color c) { return Col(c, 0); }
    public int Som(V3 p, V3 n, uint c) { Som s = new Som(); s.P = p; s.N = n; s.C = c; s.A = Anim; s.M = Auto(c, Mat); s.B = (uint)Os; S.Add(s); return S.Count - 1; }
    public void Tri(int a, int b, int c) { I.Add(a); I.Add(b); I.Add(c); }
    public void Face(uint c, params V3[] p) { V3 n = (p[1] - p[0]).Cross(p[2] - p[0]).Norm(); int b = S.Count; foreach (V3 q in p) Som(q, n, c); for (int i = 2; i < p.Length; i++) Tri(b, b + i - 1, b + i); }
    /// Face visible des deux côtés.
    public void Lame(uint c, params V3[] p) { Face(c, p); V3[] q = (V3[])p.Clone(); Array.Reverse(q); Face(c, q); }
    static void Repere(V3 d, out V3 u, out V3 v) { u = Math.Abs(d.Y) > .9f ? new V3(1, 0, 0) : new V3(0, 1, 0); u = u.Cross(d).Norm(); v = d.Cross(u); }
    /// Tube conique fermé.
    public void Tube(uint c, V3 a, V3 b, float ra, float rb, int seg) {
        V3 d = (b - a).Norm(), u, v; Repere(d, out u, out v); int o = S.Count; float pente = (ra - rb) / Math.Max(.001f, (b - a).Lg);
        for (int i = 0; i <= seg; i++) { double t = i * 2 * Math.PI / seg; V3 r = u * (float)Math.Cos(t) + v * (float)Math.Sin(t), n = (r + d * pente).Norm(); Som(a + r * ra, n, c); Som(b + r * rb, n, c); }
        for (int i = 0; i < seg; i++) { int k = o + i * 2; Tri(k, k + 2, k + 1); Tri(k + 1, k + 2, k + 3); }
        Disque(c, a, d * -1, ra, seg); if (rb > .002f) Disque(c, b, d, rb, seg);
    }
    public void Disque(uint c, V3 o, V3 d, float r, int seg) { V3 u, v; Repere(d, out u, out v); int k = Som(o, d, c); for (int i = 0; i <= seg; i++) { double t = i * 2 * Math.PI / seg; Som(o + u * (r * (float)Math.Cos(t)) + v * (r * (float)Math.Sin(t)), d, c); } for (int i = 0; i < seg; i++) Tri(k, k + 1 + i, k + 2 + i); }
    public void Fil(uint c, float ra, float rb, params V3[] p) { for (int i = 1; i < p.Length; i++) Tube(c, p[i - 1], p[i], ra + (rb - ra) * (i - 1) / (p.Length - 1), ra + (rb - ra) * i / (p.Length - 1), 7); }
    public void Boule(uint c, V3 o, V3 r, int seg) {
        int b = S.Count, h = seg / 2 + 1; for (int j = 0; j <= h; j++) for (int i = 0; i <= seg; i++) { double t = i * 2 * Math.PI / seg, f = j * Math.PI / h; V3 n = new V3((float)(Math.Sin(f) * Math.Cos(t)), (float)Math.Cos(f), (float)(Math.Sin(f) * Math.Sin(t))); Som(o + n * r, new V3(n.X / r.X, n.Y / r.Y, n.Z / r.Z).Norm(), c); }
        for (int j = 0; j < h; j++) for (int i = 0; i < seg; i++) { int k = b + j * (seg + 1) + i; Tri(k, k + 1, k + seg + 1); Tri(k + 1, k + seg + 2, k + seg + 1); }
    }
    public void Boite(uint c, V3 o, V3 t, float ry) {
        float co = (float)Math.Cos(ry), si = (float)Math.Sin(ry); V3[] q = new V3[8]; for (int i = 0; i < 8; i++) { float x = ((i & 1) * 2 - 1) * t.X / 2, y = ((i >> 1 & 1) * 2 - 1) * t.Y / 2, z = ((i >> 2) * 2 - 1) * t.Z / 2; q[i] = o + new V3(x * co + z * si, y, -x * si + z * co); }
        int[][] f = { new int[] { 0, 2, 3, 1 }, new int[] { 4, 5, 7, 6 }, new int[] { 0, 4, 6, 2 }, new int[] { 1, 3, 7, 5 }, new int[] { 2, 6, 7, 3 }, new int[] { 0, 1, 5, 4 } }; foreach (int[] k in f) Face(c, q[k[0]], q[k[1]], q[k[2]], q[k[3]]);
    }
    public void Anneau(uint c, V3 o, V3 axe, float R, float r, int seg) {
        V3 u, v; Repere(axe.Norm(), out u, out v); axe = axe.Norm(); int b = S.Count; const int m = 8;
        for (int i = 0; i <= seg; i++) for (int j = 0; j <= m; j++) { double t = i * 2 * Math.PI / seg, f = j * 2 * Math.PI / m; V3 d = u * (float)Math.Cos(t) + v * (float)Math.Sin(t), n = d * (float)Math.Cos(f) + axe * (float)Math.Sin(f); Som(o + d * R + n * r, n, c); }
        for (int i = 0; i < seg; i++) for (int j = 0; j < m; j++) { int k = b + i * (m + 1) + j; Tri(k, k + m + 1, k + 1); Tri(k + 1, k + m + 1, k + m + 2); }
    }
    /// Pierre taillée : enveloppe convexe de points tirés autour d'un ovale, à facettes franches. Les faces tournées vers le haut prennent la couleur dessus.
    public void Roc(Color c, Color dessus, V3 o, V3 r, int gr) {
        Random al = new Random(gr * 7919 + 13); const int n = 22; V3[] q = new V3[n]; for (int i = 0; i < n; i++) { double y = 1 - 2 * (i + .5) / n, a = i * 2.39996 + al.NextDouble() * .5, k = Math.Sqrt(1 - y * y), e = 1.04 + .13 * al.NextDouble(); q[i] = new V3((float)(Math.Cos(a) * k * e), (float)(y * e), (float)(Math.Sin(a) * k * e)); float g = Math.Max(Math.Abs(q[i].X), Math.Max(Math.Abs(q[i].Y), Math.Abs(q[i].Z))); q[i] = q[i] * (.62f + .38f / Math.Max(.6f, g)) * r; }
        for (int i = 0; i < n; i++) for (int j = i + 1; j < n; j++) for (int k = j + 1; k < n; k++) { V3 no = (q[j] - q[i]).Cross(q[k] - q[i]).Norm(); float d = no.Dot(q[i]); bool p = true, m = true; for (int l = 0; l < n && (p || m); l++) if (l != i && l != j && l != k) { float e = no.Dot(q[l]) - d; if (e > 0) p = false; else m = false; } if (!p && !m) continue; if (m) no = no * -1; float lu = .90f + .16f * (float)al.NextDouble(); Color b = no.Y > .62f ? dessus : c; uint u = Col(Color.FromArgb(Math.Min(255, (int)(b.R * lu)), Math.Min(255, (int)(b.G * lu)), Math.Min(255, (int)(b.B * lu)))); int x = Som(o + q[i], no, u), y = Som(o + q[p ? j : k], no, u), z = Som(o + q[p ? k : j], no, u); Tri(x, y, z); }
    }
    /// Surface de révolution autour de l'axe d, profil = (rayon, hauteur)...
    public void Tour(uint c, V3 o, V3 d, int seg, params float[] p) { V3 u, v; d = d.Norm(); Repere(d, out u, out v); int m = p.Length / 2; for (int k = 0; k + 1 < m; k++) { float r1 = p[2 * k], h1 = p[2 * k + 1], r2 = p[2 * k + 2], h2 = p[2 * k + 3]; int b = S.Count; for (int i = 0; i <= seg; i++) { double t = i * 2 * Math.PI / seg; V3 r = u * (float)Math.Cos(t) + v * (float)Math.Sin(t), n = (r * (h2 - h1) + d * (r1 - r2)).Norm(); Som(o + r * r1 + d * h1, n, c); Som(o + r * r2 + d * h2, n, c); } for (int i = 0; i < seg; i++) { int q = b + i * 2; Tri(q, q + 2, q + 1); Tri(q + 1, q + 2, q + 3); } } }
}

/// Sculpture : volumes fondus les uns dans les autres, puis maillés (surface nets).
public class Argile {
    class Vol { public bool Cap; public V3 A, B; public float Ra, Rb, K; public Color C; public V3 An; public int Os, Cote; public uint Mat; public float Pivot, Lg, Bas; }
    readonly List<Vol> v = new List<Vol>(); public float Lisse = .07f; public int Os; public uint Mat; public V3 Anim; /* Cote (-1, 1) : sous la hauteur Bas, ce volume reste de son côté et ne se soude pas à son jumeau */ public int Cote; public float Bas; /* relief de roche ou d'écorce, et ses creux par mètre */ public float Bosse, Grain = 9; /* force de l'ombre dans les plis */ public float Creux = .42f; public float Pivot, Longueur;   // Longueur > 0 : l'animation grandit en s'éloignant du pivot (hauteur)
    /// Motif : couleur franche d'un point (rôle de l'os en dernier) ; Nuance : dégradé posé par-dessus.
    public Func<V3, V3, Color, int, Color> Motif; public Func<V3, V3, Color, Color> Nuance;
    Vol Aj(Color c) { Vol o = new Vol(); o.C = c; o.K = Lisse; o.An = Anim; o.Pivot = Pivot; o.Lg = Longueur; o.Os = Os; o.Mat = Mat; o.Cote = Cote; o.Bas = Bas; v.Add(o); return o; }
    public void Ovale(Color c, V3 o, V3 r) { Vol q = Aj(c); q.A = o; q.B = r; }
    public void Ovale(Color c, float x, float y, float z, float a, float b, float d) { Ovale(c, new V3(x, y, z), new V3(a, b, d)); }
    public void Membre(Color c, V3 a, V3 b, float ra, float rb) { Vol q = Aj(c); q.Cap = true; q.A = a; q.B = b; q.Ra = ra; q.Rb = rb; }
    static float D1(Vol o, V3 p) {
        if (o.Cap) { V3 ab = o.B - o.A, ap = p - o.A; float t = Math.Max(0, Math.Min(1, ap.Dot(ab) / Math.Max(1e-6f, ab.Dot(ab)))); return (ap - ab * t).Lg - (o.Ra + (o.Rb - o.Ra) * t); }
        V3 q = p - o.A, a = new V3(q.X / o.B.X, q.Y / o.B.Y, q.Z / o.B.Z), b = new V3(a.X / o.B.X, a.Y / o.B.Y, a.Z / o.B.Z); float k = a.Lg, l = b.Lg; return l < 1e-5f ? -Math.Min(o.B.X, Math.Min(o.B.Y, o.B.Z)) : k * (k - 1) / l;
    }
    static float Pt(int x, int y, int z) { unchecked { int n = x * 374761393 + y * 668265263 + z * 1440662683; n = (n ^ (n >> 13)) * 1274126177; return ((n ^ (n >> 16)) & 0x7fffffff) / 2147483647f; } }
    static float Br3(float x, float y, float z) { int a = (int)Math.Floor(x), b = (int)Math.Floor(y), c = (int)Math.Floor(z); float u = x - a, v = y - b, w = z - c; u = u * u * (3 - 2 * u); v = v * v * (3 - 2 * v); w = w * w * (3 - 2 * w); float r = 0; for (int i = 0; i < 8; i++) r += Pt(a + (i & 1), b + (i >> 1 & 1), c + (i >> 2)) * ((i & 1) == 1 ? u : 1 - u) * ((i >> 1 & 1) == 1 ? v : 1 - v) * (i >> 2 == 1 ? w : 1 - w); return r; }
    float Dist(V3 p) { float d = Dist0(p); if (Bosse > 0 && Math.Abs(d) < .12f) { float a = Br3(p.X * Grain, p.Y * Grain, p.Z * Grain), b = Br3(p.X * Grain * 2.3f + 7, p.Y * Grain * 2.3f, p.Z * Grain * 2.3f); d += Bosse * (1.6f * Math.Abs(a - .5f) * 2 - .6f + (b - .5f) * .5f); } return d; }
    static float Fond(float d, float e, float k) { float h = Math.Max(0, k - Math.Abs(d - e)) / k; return Math.Min(d, e) - h * h * k * .25f; }
    // Chaque jambe est fondue à part puis gardée de son côté : sans cela, les deux se soudent et le maillage s'étire en pointes pendant la course.
    // Les bras (Cote -2, 2) gardent de même un jour de 2 cm avec le corps sous la hauteur Bas.
    float Dist0(V3 p) {
        float d = 9, g = 9, r = 9, k = .045f, bas = 0, b = 9, kb = .045f, basB = 0; foreach (Vol o in v) { float e = D1(o, p); if (o.Cote == 0) d = Fond(d, e, o.K); else if (o.Cote == 2 || o.Cote == -2) { kb = o.K; basB = o.Bas; b = Fond(b, e, kb); } else { bas = o.Bas; k = o.K; if (o.Cote < 0) g = Fond(g, e, k); else r = Fond(r, e, k); } }
        if (g < 9) d = Fond(d, Math.Max(g, Math.Min(.02f + p.X, bas - p.Y)), k); if (r < 9) d = Fond(d, Math.Max(r, Math.Min(.02f - p.X, bas - p.Y)), k); if (b < 9) { b = Math.Max(b, Math.Min(.022f - d, basB - p.Y)); d = Fond(d, b, Math.Max(.002f, kb * Math.Min(1, (p.Y - basB) / .06f))); } return d;
    }
    /// Point de la surface devant p, vu dans la direction f (p lui-même si rien n'est touché).
    public V3 Toucher(V3 p, V3 f, float recul) { V3 o = p + f * recul; float t = 0; for (int i = 0; i < 48; i++) { float e = Dist(o - f * t); if (e < .0006f) return o - f * t; t += e * .8f; if (t > recul * 2.2f) break; } /* à côté du volume : on revient au point le plus proche */ for (int i = 0; i < 6; i++) { float e = Dist(p); if (Math.Abs(e) < .0008f) break; p = p - Normale(p) * e; } return p; }
    public V3 Normale(V3 p) { float e = .006f, d = Dist(p); return new V3(Dist(p + new V3(e, 0, 0)) - d, Dist(p + new V3(0, e, 0)) - d, Dist(p + new V3(0, 0, e)) - d).Norm(); }
    /// Couleur et matière du volume le plus proche : une seule par point, pour des limites franches.
    ulong Zone(V3 p, V3 n) {
        float db = 9, dc = 9, bb = -9; Vol b1 = null, c1 = null; foreach (Vol o in v) { float e = D1(o, p); if (o.Cote == 2 || o.Cote == -2) { bb = o.Bas; if (e < db) { db = e; b1 = o; } } else if (o.Cote * p.X >= 0 || p.Y > o.Bas) { if (e < dc) { dc = e; c1 = o; } } }
        Vol k = c1 == null || db < dc ? b1 : c1; if (k == null) k = v[0]; Color c = k.C; if (Motif != null) c = Motif(p, n, c, k.Os); return (ulong)(uint)c.ToArgb() << 32 | k.Mat;
    }
    public void Mailler(Mb m, int res) {
        if (v.Count == 0) return; V3 a = new V3(9, 9, 9), b = a * -1; foreach (Vol o in v) { V3 r = o.Cap ? new V3(1, 1, 1) * Math.Max(o.Ra, o.Rb) : o.B; foreach (V3 q in o.Cap ? new V3[] { o.A, o.B } : new V3[] { o.A }) { a = new V3(Math.Min(a.X, q.X - r.X), Math.Min(a.Y, q.Y - r.Y), Math.Min(a.Z, q.Z - r.Z)); b = new V3(Math.Max(b.X, q.X + r.X), Math.Max(b.Y, q.Y + r.Y), Math.Max(b.Z, q.Z + r.Z)); } }
        V3 t = b - a; float h = Math.Max(t.X, Math.Max(t.Y, t.Z)) / res; a = a - new V3(h, h, h) * 2.5f; int nx = (int)(t.X / h) + 6, ny = (int)(t.Y / h) + 6, nz = (int)(t.Z / h) + 6; float[] g = new float[nx * ny * nz];
        int nbz = (nz + 3) / 4; System.Threading.Tasks.Parallel.For(0, nbz, delegate(int bz) { for (int by = 0; by < ny; by += 4) for (int bx = 0; bx < nx; bx += 4) { float dc = Dist(a + new V3(bx + 1.5f, by + 1.5f, bz * 4 + 1.5f) * h); bool loin = Math.Abs(dc) > h * 6.5f; for (int z = bz * 4; z < Math.Min(nz, bz * 4 + 4); z++) for (int y = by; y < Math.Min(ny, by + 4); y++) for (int x = bx; x < Math.Min(nx, bx + 4); x++) g[(z * ny + y) * nx + x] = loin ? dc : Dist(a + new V3(x, y, z) * h); } });
        int[] id = new int[g.Length]; int[] dx = { 1, nx, nx * ny }; List<V3> pts = new List<V3>();
        for (int z = 0; z < nz - 1; z++) for (int y = 0; y < ny - 1; y++) for (int x = 0; x < nx - 1; x++) {
            int o = (z * ny + y) * nx + x; V3 s = new V3(); int n = 0;
            for (int e = 0; e < 12; e++) { int ax = e / 4, p = (ax + 1) % 3, q = (ax + 2) % 3, u = e & 1, w = e >> 1 & 1, i = o + u * dx[p] + w * dx[q]; float A = g[i], B = g[i + dx[ax]]; if ((A < 0) == (B < 0)) continue; float[] c = new float[3]; c[ax] = A / (A - B); c[p] = u; c[q] = w; s = s + new V3(c[0], c[1], c[2]); n++; }
            id[o] = -1; if (n > 0) { id[o] = pts.Count; pts.Add(a + (new V3(x, y, z) + s * (1f / n)) * h); }
        }
        // une main qui passe près de la cuisse ne doit pas l'entraîner : bras (1) et jambes (-1) ne se partagent aucun sommet
        int[] fam = new int[Squelette.Max]; if (m.Sq != null) for (int i = 0; i < m.Sq.Os.Count; i++) { string ro = m.Sq.Os[i].R; fam[i] = ro == "bras" || ro == "avantbras" ? 1 : ro == "cuisse" || ro == "mollet" || ro == "pied" ? -1 : 0; }
        Som[] so = new Som[pts.Count]; ulong[] zo = new ulong[pts.Count]; float[] ocs = new float[pts.Count]; System.Threading.Tasks.Parallel.For(0, pts.Count, delegate(int i) {
            V3 p = pts[i]; float e = h * .6f, d = Dist(p); V3 n = new V3(Dist(p + new V3(e, 0, 0)) - d, Dist(p + new V3(0, e, 0)) - d, Dist(p + new V3(0, 0, e)) - d).Norm(); p = p - n * d; float W = 0; V3 an = new V3(); float[] po = new float[Squelette.Max]; float db = 9, dc = 9, bb = -9; foreach (Vol o in v) if (o.Cote == 2 || o.Cote == -2) { db = Math.Min(db, D1(o, p)); bb = o.Bas; } else dc = Math.Min(dc, D1(o, p)); bool trie = p.Y < bb, bras = db < dc;
            foreach (Vol o in v) { if (trie && bras != (o.Cote == 2 || o.Cote == -2)) continue; float w = (float)Math.Exp(-Math.Max(0, D1(o, p) - d) * 120); W += w; float k = o.Lg > 0 ? Math.Max(0, Math.Min(1, (o.Pivot - p.Y) / o.Lg)) : o.Lg < 0 ? Math.Max(0, Math.Min(1, (Math.Abs(p.X) - o.Pivot) / -o.Lg)) : 1; an = an + o.An * (w * k); if (o.Cote * p.X >= 0 || p.Y > o.Bas) po[o.Os] += (float)Math.Exp(-Math.Max(0, D1(o, p) - d) * 32) * (o.Cote * p.X >= 0 ? 1 : Math.Max(0, 1 - Math.Abs(p.X) / .05f)); }
            int b1 = 0, b2 = 0; for (int q = 1; q < po.Length; q++) if (po[q] > po[b1]) b1 = q; b2 = b1; float s2 = 0; for (int q = 0; q < po.Length; q++) if (q != b1 && po[q] > s2 && fam[q] * fam[b1] >= 0) { s2 = po[q]; b2 = q; } so[i].B = (uint)(b1 | b2 << 8 | (int)(255 * s2 / (s2 + po[b1])) << 16);
            float oc = 0; for (int q = 1; q < 4; q++) { float l = q * .045f; oc += Math.Max(0, l - Dist(p + n * l)) / l * (1.15f - q * .25f); } oc = 1 - Math.Min(.5f, oc * Creux);
            zo[i] = Zone(p, n); ocs[i] = oc; so[i].P = p; so[i].N = n; so[i].A = an * (1 / W); Teindre(ref so[i], zo[i], oc);
        });
        Coupe k3 = new Coupe(); k3.G = this; k3.M = m; k3.Zo = zo; k3.Oc = ocs; k3.So = so; int bs = k3.Bs = m.S.Count; m.S.AddRange(so);
        for (int z = 1; z < nz - 1; z++) for (int y = 1; y < ny - 1; y++) for (int x = 1; x < nx - 1; x++) { int o = (z * ny + y) * nx + x; for (int ax = 0; ax < 3; ax++) { bool A = g[o] < 0, B = g[o + dx[ax]] < 0; if (A == B) continue; int p = dx[(ax + 1) % 3], q = dx[(ax + 2) % 3]; int i0 = bs + id[o], i1 = bs + id[o - p], i2 = bs + id[o - p - q], i3 = bs + id[o - q]; if (A) { k3.Tri(i0, i1, i2); k3.Tri(i0, i2, i3); } else { k3.Tri(i0, i2, i1); k3.Tri(i0, i3, i2); } } }
    }
    void Teindre(ref Som s, ulong z, float oc) { Color c = Color.FromArgb((int)(uint)(z >> 32)); if (Nuance != null) c = Nuance(s.P, s.N, c); s.C = Mb.Col(Color.FromArgb((int)(c.R * oc), (int)(c.G * oc), (int)(c.B * Math.Min(1, oc * 1.04f)))); s.M = (uint)z; }
    /// Découpe les triangles à cheval sur deux couleurs, exactement là où la couleur change.
    class Coupe {
        public Argile G; public Mb M; public ulong[] Zo; public float[] Oc; public Som[] So; public int Bs; readonly Dictionary<long, int> bords = new Dictionary<long, int>();
        int Poser(Som s, ulong z, float oc) { G.Teindre(ref s, z, oc); M.S.Add(s); return M.S.Count - 1; }
        static Som Entre(Som a, Som b, float t) { Som s = t < .5f ? a : b; s.P = V3.Mix(a.P, b.P, t); s.N = V3.Mix(a.N, b.N, t).Norm(); s.A = V3.Mix(a.A, b.A, t); return s; }
        /// Point de l'arête i-j où l'on quitte la couleur de i : deux sommets, celui de i puis celui de j (numéro + 1).
        int Bord(int i, int j) {
            bool inv = i > j; if (inv) { int q = i; i = j; j = q; } long cle = (long)i << 32 | (uint)j; int r; if (!bords.TryGetValue(cle, out r)) { Som a = So[i], b = So[j]; float lo = 0, hi = 1; for (int k = 0; k < 6; k++) { float t = (lo + hi) * .5f; if (G.Zone(V3.Mix(a.P, b.P, t), V3.Mix(a.N, b.N, t).Norm()) == Zo[i]) lo = t; else hi = t; } float f = Math.Max(.03f, Math.Min(.97f, (lo + hi) * .5f)), oc = Oc[i] + (Oc[j] - Oc[i]) * f; Som s = Entre(a, b, f); r = Poser(s, Zo[i], oc); Poser(s, Zo[j], oc); bords[cle] = r; }
            return inv ? r + 1 : r;   // sommet de la couleur du premier point demandé
        }
        public void Tri(int a, int b, int c) {
            a -= Bs; b -= Bs; c -= Bs; ulong x = Zo[a], y = Zo[b], z = Zo[c]; if (x == y && y == z) { M.Tri(a + Bs, b + Bs, c + Bs); return; }
            if (x == y) Deux(a, b, c); else if (y == z) Deux(b, c, a); else if (z == x) Deux(c, a, b); else { int[] p = { a, b, c }; Som s = So[a]; s.P = (So[a].P + So[b].P + So[c].P) * (1 / 3f); s.N = (So[a].N + So[b].N + So[c].N).Norm(); float oc = (Oc[a] + Oc[b] + Oc[c]) / 3; for (int i = 0; i < 3; i++) { int u = p[i], v = p[(i + 1) % 3], w = p[(i + 2) % 3], m = Poser(s, Zo[u], oc), e = Bord(u, v), f = Bord(u, w); M.Tri(u + Bs, e, m); M.Tri(u + Bs, m, f); } }
        }
        void Deux(int a, int b, int c) { int e = Bord(b, c), f = Bord(a, c); M.Tri(a + Bs, b + Bs, e); M.Tri(a + Bs, e, f); M.Tri(Bord(c, b), c + Bs, Bord(c, a)); }
    }
}
