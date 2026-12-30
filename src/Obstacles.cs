using System; using System.Collections.Generic;

/// Forme pleine au sol : un rond (Hx = 0) ou un rectangle tourné comme son modèle.
public class Obstacle { public string K = "";
    public float X, Z, R, Hx, Hz, C = 1, S;
    /// De combien un corps de rayon r s'enfonce dans la forme (0 = pas de contact), et vers où en sortir.
    public float Dans(float x, float z, float r, out float nx, out float nz) {
        float dx = x - X, dz = z - Z; nx = 1; nz = 0;
        if (Hx <= 0) { float d = (float)Math.Sqrt(dx * dx + dz * dz); if (d >= R + r) return 0; if (d > 1e-4f) { nx = dx / d; nz = dz / d; } return R + r - d; }
        float lx = C * dx - S * dz, lz = S * dx + C * dz, qx = Math.Max(-Hx, Math.Min(Hx, lx)), qz = Math.Max(-Hz, Math.Min(Hz, lz)), ex = lx - qx, ez = lz - qz, p, ax, az, e = (float)Math.Sqrt(ex * ex + ez * ez);
        if (e > 1e-4f) { if (e >= r) return 0; p = r - e; ax = ex / e; az = ez / e; }
        else { float px = Hx - Math.Abs(lx), pz = Hz - Math.Abs(lz); if (px < pz) { p = px + r; ax = lx < 0 ? -1 : 1; az = 0; } else { p = pz + r; ax = 0; az = lz < 0 ? -1 : 1; } }
        nx = C * ax + S * az; nz = -S * ax + C * az; return p;
    }
    public float Portee { get { return Hx <= 0 ? R : (float)Math.Sqrt(Hx * Hx + Hz * Hz); } }
}

/// Collisions : le décor bloque selon la forme du modèle, le relief et l'eau selon leur vrai contour.
public partial class Terrain {
    public const float Corps = .35f; const float Marge = .7f;
    public readonly List<Obstacle> Obstacles = new List<Obstacle>(); List<Obstacle>[,] index;

    /// Formes d'un modèle à l'échelle 1 : { x, z, rayon } ou { x, z, demi-largeur, demi-profondeur }, relevées sur la partie basse du modèle.
    public static float[][] Emprise(string k) {
        switch (k) {
            case "arbre": case "cerisier": return new[] { new[] { 0, 0, .36f } };
            case "saule": return new[] { new[] { 0, 0, .40f } };
            case "pin": case "sapin": case "roux": return new[] { new[] { 0, 0, .70f } }; // les branches descendent presque au sol
            case "palmier": return new[] { new[] { .03f, 0, .25f } };
            case "mort": return new[] { new[] { .03f, 0, .24f } };
            case "buisson": return new[] { new[] { 0, 0, .56f } };
            case "champi": return new[] { new[] { -.2f, 0, .42f }, new[] { .22f, .34f, .30f }, new[] { .64f, 0, .19f } };
            case "roche": return new[] { new[] { -.07f, 0, .68f } };
            case "basalte": return new[] { new[] { -.08f, 0, .60f } };
            case "cristal": case "glace": return new[] { new[] { .04f, -.12f, .52f } };
            case "stalag": return new[] { new[] { 0, 0, .44f }, new[] { .5f, .2f, .29f } };
            case "pilier": return new[] { new[] { 0, 0, .55f, .55f } };
            case "orgue": return new[] { new[] { 0, 0, .85f, .40f } };
            case "etagere": return new[] { new[] { 0, 0, .70f, .27f } };
            case "torche": case "lampe": return new[] { new[] { 0, 0, .09f } };
            case "panneau": return new[] { new[] { 0, .02f, .60f, .09f } };
            case "fontaine": return new[] { new[] { 0, 0, 1.75f } };
            case "maison0": case "maison1": case "maison2": return new[] { new[] { 0, 0, 2.38f, 1.98f }, new[] { 0, 2.2f, .65f, .35f }, new[] { 2.55f, 1.3f, .30f } };
            case "boutique": return new[] { new[] { 0, 0, 2.8f, 2.05f }, new[] { 0, 2.4f, 2.3f, .5f }, new[] { 2.35f, 2.5f, .33f }, new[] { -2.55f, 2.35f, .28f }, new[] { 2.65f, 3.05f, .08f }, new[] { -2.65f, 3.05f, .08f } };
            case "salle": return new[] { new[] { 0, .3f, 4.9f, 3.6f }, new[] { 0, 4.1f, 1.7f, .4f } };
            case "conservatoire": return new[] { new[] { 0, .3f, 6.4f, 4.4f } };
            case "tour": return new[] { new[] { 0, 0, 4f, 4f } };
            case "coffre": return new[] { new[] { 0, 0, .43f, .31f } };
            default: return null; // fleurs, roseaux, coquilles : on marche dedans
        }
    }
    static float Largeur(string k, float e) { float[][] f = Emprise(k); float m = 0; if (f != null) foreach (float[] q in f) m = Math.Max(m, (float)Math.Sqrt(q[0] * q[0] + q[1] * q[1]) + (q.Length == 3 ? q[2] : (float)Math.Sqrt(q[2] * q[2] + q[3] * q[3]))); return m * e; }
    /// Rapproche un objet large du milieu de sa case, pour qu'on puisse toujours longer la case voisine.
    float Caler(float p, int c, float large) { float m = Math.Max(0, Math.Min(T / 2, large + Corps + .02f - T / 2)); return Math.Max(c * T + m, Math.Min((c + 1) * T - m, p)); }
    void Solide(string k, float x, float z, float e, float ry) {
        float[][] f = Emprise(k); if (f == null) return; float c = (float)Math.Cos(ry), s = (float)Math.Sin(ry);
        foreach (float[] q in f) { Obstacle o = new Obstacle(); o.K = k; o.X = x + (c * q[0] + s * q[1]) * e; o.Z = z + (-s * q[0] + c * q[1]) * e; if (q.Length == 3) o.R = q[2] * e; else { o.Hx = q[2] * e; o.Hz = q[3] * e; o.C = c; o.S = s; } Poser(o); }
    }
    public void Poser(Obstacle o) {
        Obstacles.Add(o); float p = o.Portee + Marge; int a0 = Math.Max(0, (int)Math.Floor((o.X - p) / T)), a1 = Math.Min(W - 1, (int)Math.Floor((o.X + p) / T)), b0 = Math.Max(0, (int)Math.Floor((o.Z - p) / T)), b1 = Math.Min(H - 1, (int)Math.Floor((o.Z + p) / T));
        for (int a = a0; a <= a1; a++) for (int b = b0; b <= b1; b++) { if (index[a, b] == null) index[a, b] = new List<Obstacle>(); index[a, b].Add(o); }
    }
    bool Plein(int a, int b) { return (a <= 0 || b <= 0 || a >= W - 1 || b >= H - 1) && !Sorti(Math.Max(0, Math.Min(W - 1, a)), Math.Max(0, Math.Min(H - 1, b))); }

    const int Fin = 6; float[,] champ, raide; // distance au bord de l'eau, à la pente ou à la paroi la plus proche (négative dedans)
    static float Inter(float[,] g, float u, float v) { int a = Math.Max(0, Math.Min(g.GetLength(0) - 2, (int)u)), b = Math.Max(0, Math.Min(g.GetLength(1) - 2, (int)v)); u = Math.Max(0, Math.Min(1, u - a)); v = Math.Max(0, Math.Min(1, v - b)); return (g[a, b] * (1 - u) + g[a + 1, b] * u) * (1 - v) + (g[a, b + 1] * (1 - u) + g[a + 1, b + 1] * u) * v; }
    /// Eau trop profonde, pente trop raide ou paroi à cet endroit précis. Les chemins restent toujours praticables.
    public bool Interdit(float x, float z) {
        float h = Haut(x, z); if (L.Donjon) return h > .5f; if (Inter(Ch, x / T, z / T) <= 1.3f) return false; if (Nage && h < MerY + .1f) return Math.Min(Math.Min(x, W * T - x), Math.Min(z, H * T - z)) < 2 * T;
        return h < MerY - .02f || Inter(raide, x / T, z / T) > 1.5f || Math.Min(Math.Min(x, W * T - x), Math.Min(z, H * T - z)) < 2 * T;
    }
    /// Le compagnon porte le joueur : l'eau ne l'arrête plus. Le second contour se calcule la première fois.
    public bool Nage { get { return nage; } set { if (value == nage) return; nage = value; if (L.Donjon) return; float[,] c = value ? surEau : surTerre; if (c == null) { Contours(); if (value) surEau = champ; else surTerre = champ; } else champ = c; } } bool nage; float[,] surEau, surTerre;
    void Contours() {
        raide = new float[W + 1, H + 1]; for (int x = 0; x <= W; x++) for (int y = 0; y <= H; y++) { float s = 0; int n = 0; for (int i = -1; i <= 0; i++) for (int k = -1; k <= 0; k++) { int a = x + i, b = y + k; if (a < 0 || b < 0 || a >= W || b >= H) continue; s += Math.Max(Math.Max(Math.Abs(ht[a + 1, b] - ht[a, b]), Math.Abs(ht[a, b + 1] - ht[a, b])), Math.Max(Math.Abs(ht[a + 1, b + 1] - ht[a, b + 1]), Math.Abs(ht[a + 1, b + 1] - ht[a + 1, b]))); n++; } raide[x, y] = s / n; }
        int w = W * Fin + 1, h = H * Fin + 1; float pas = T / Fin; bool[,] non = new bool[w, h]; for (int x = 0; x < w; x++) for (int y = 0; y < h; y++) non[x, y] = Interdit(x * pas, y * pas);
        // une tache minuscule serait un mur invisible : on l'ignore
        bool[,] vu = new bool[w, h]; List<int> amas = new List<int>(); for (int x = 0; x < w; x++) for (int y = 0; y < h; y++) { if (!non[x, y] || vu[x, y]) continue; amas.Clear(); amas.Add(x * h + y); vu[x, y] = true; for (int i = 0; i < amas.Count; i++) { int a = amas[i] / h, b = amas[i] % h; for (int k = 0; k < 4; k++) { int c = a + (k == 0 ? 1 : k == 1 ? -1 : 0), d = b + (k == 2 ? 1 : k == 3 ? -1 : 0); if (c < 0 || d < 0 || c >= w || d >= h || vu[c, d] || !non[c, d]) continue; vu[c, d] = true; amas.Add(c * h + d); } } if (amas.Count < 16) foreach (int i in amas) non[i / h, i % h] = false; }
        float[,] dehors = Distance(non, w, h, true), dedans = Distance(non, w, h, false); champ = new float[w, h]; for (int x = 0; x < w; x++) for (int y = 0; y < h; y++) champ[x, y] = ((float)Math.Min(20, dehors[x, y]) - (float)Math.Min(20, dedans[x, y])) * pas + (non[x, y] ? pas / 2 : -pas / 2);
        for (int p = 0; p < 2; p++) { float[,] c = new float[w, h]; for (int x = 0; x < w; x++) for (int y = 0; y < h; y++) { float s = 0; for (int i = -1; i <= 1; i++) for (int k = -1; k <= 1; k++) s += champ[Math.Max(0, Math.Min(w - 1, x + i)), Math.Max(0, Math.Min(h - 1, y + k))]; c[x, y] = s / 9; } champ = c; } if (!nage) surTerre = champ;
    }
    /// Distance exacte, en points de grille, au point le plus proche qui vaut « but ».
    static float[,] Distance(bool[,] g, int w, int h, bool but) {
        float[,] d = new float[w, h]; float[] f = new float[Math.Max(w, h)]; for (int x = 0; x < w; x++) { for (int y = 0; y < h; y++) f[y] = g[x, y] == but ? 0 : 1e9f; Ligne1(f, h); for (int y = 0; y < h; y++) d[x, y] = f[y]; }
        for (int y = 0; y < h; y++) { for (int x = 0; x < w; x++) f[x] = d[x, y]; Ligne1(f, w); for (int x = 0; x < w; x++) d[x, y] = (float)Math.Sqrt(f[x]); } return d;
    }
    static void Ligne1(float[] f, int n) { // enveloppe basse de paraboles
        int k = 0; int[] v = new int[n]; double[] z = new double[n + 1]; float[] r = new float[n]; z[0] = -1e18; z[1] = 1e18;
        for (int q = 1; q < n; q++) { double s; while (true) { int p = v[k]; s = ((f[q] + (double)q * q) - (f[p] + (double)p * p)) / (2.0 * (q - p)); if (s > z[k] || k == 0) break; k--; } if (s <= z[k]) s = z[k]; k++; v[k] = q; z[k] = s; z[k + 1] = 1e18; }
        k = 0; for (int q = 0; q < n; q++) { while (z[k + 1] < q) k++; r[q] = (q - v[k]) * (float)(q - v[k]) + f[v[k]]; } Array.Copy(r, f, n);
    }
    public float Relief(float x, float z) { return Inter(champ, x / T * Fin, z / T * Fin); }

    readonly Obstacle caseM = new Obstacle { Hx = T / 2, Hz = T / 2 };
    /// Contact le plus profond à cet endroit.
    float Contact(float x, float z, float r, List<Obstacle> plus, out float nx, out float nz) {
        float m = 0, ax, az, p; nx = nz = 0; int a = (int)Math.Floor(x / T), b = (int)Math.Floor(z / T);
        if (a >= 0 && b >= 0 && a < W && b < H && index[a, b] != null) foreach (Obstacle o in index[a, b]) if ((p = o.Dans(x, z, r, out ax, out az)) > m) { m = p; nx = ax; nz = az; }
        if (plus != null) foreach (Obstacle o in plus) if ((p = o.Dans(x, z, r, out ax, out az)) > m) { m = p; nx = ax; nz = az; }
        float re = r - Relief(x, z); if (re > m) { const float q = .2f; ax = Relief(x + q, z) - Relief(x - q, z); az = Relief(x, z + q) - Relief(x, z - q); p = (float)Math.Sqrt(ax * ax + az * az); if (p > 1e-4f) { m = re; nx = ax / p; nz = az / p; } else { m = re; nx = 1; } }
        for (int i = (int)Math.Floor((x - r) / T); i <= (int)Math.Floor((x + r) / T); i++) for (int k = (int)Math.Floor((z - r) / T); k <= (int)Math.Floor((z + r) / T); k++) if (Plein(i, k)) { caseM.X = (i + .5f) * T; caseM.Z = (k + .5f) * T; if ((p = caseM.Dans(x, z, r, out ax, out az)) > m) { m = p; nx = ax; nz = az; } }
        return m;
    }
    public bool Passe(float x, float z) { float a, b; return Contact(x, z, Corps, null, out a, out b) <= .002f; }
    /// Pour les créatures : libre, et que le joueur peut rejoindre (jamais dans un recoin fermé).
    public bool Atteint(float x, float z) { int a = (int)(x / T), b = (int)(z / T); return a >= 0 && b >= 0 && a < W && b < H && Joignable[a, b] && Passe(x, z); }
    /// Repousse hors des obstacles ; faux s'il n'y a pas de place tout près.
    public bool Degager(ref float x, ref float z, List<Obstacle> plus) { float nx, nz; for (int i = 0; i < 8; i++) { float p = Contact(x, z, Corps, plus, out nx, out nz); if (p <= .002f) return true; x += nx * (p + .0005f); z += nz * (p + .0005f); } return Contact(x, z, Corps, plus, out nx, out nz) <= .002f; }
    /// Avance d'un pas en glissant le long de ce qu'on touche.
    public void Avancer(ref float x, ref float z, float dx, float dz, List<Obstacle> plus) {
        int n = Math.Max(1, (int)Math.Ceiling(Math.Sqrt(dx * dx + dz * dz) / .1)); dx /= n; dz /= n;
        for (int i = 0; i < n; i++) { float a, b, av = Contact(x, z, Corps, plus, out a, out b), nx = x + dx, nz = z + dz; if (Degager(ref nx, ref nz, plus)) { x = nx; z = nz; } else if (av > .002f) { x += dx; z += dz; } else return; }
    }
    public bool Ligne(float x0, float z0, float x1, float z1) { float d = (float)Math.Sqrt((x1 - x0) * (x1 - x0) + (z1 - z0) * (z1 - z0)); int n = (int)(d / .3f) + 1; for (int i = 1; i < n; i++) if (!Passe(x0 + (x1 - x0) * i / n, z0 + (z1 - z0) * i / n)) return false; return true; }

    bool Ouverte(int x, int y) { return x >= 0 && y >= 0 && x < W && y < H && !Bloc[x, y] && Passe((x + .5f) * T, (y + .5f) * T); }
    /// Un coffre est plein, sauf s'il boucherait un passage étroit.
    void PoserCoffre(Coffre c) {
        int x = (int)(c.X / T), y = (int)(c.Z / T); bool[] v = new bool[8]; int[] dx = { -1, 0, 1, 1, 1, 0, -1, -1 }, dy = { -1, -1, -1, 0, 1, 1, 1, 0 }; int groupes = 0; for (int i = 0; i < 8; i++) { int a = x + dx[i], b = y + dy[i]; v[i] = a >= 0 && b >= 0 && a < W && b < H && Joignable[a, b]; }
        for (int i = 0; i < 8; i++) if (v[i] && !v[(i + 7) % 8]) groupes++; if (groupes > 1) return; for (int i = 1; i < 8; i += 2) if (v[i] && !v[(i + 1) % 8] && !v[(i + 7) % 8]) return; Solide("coffre", c.X, c.Z, 1, 0);
    }
}
