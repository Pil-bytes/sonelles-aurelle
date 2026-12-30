// Pièces fines posées sur les corps : plumes, voiles de nageoires, flammes, pétales. Surfaces lisses, visibles des deux côtés.
using System; using System.Drawing;
public static class Anat {
    static V3 V(float x, float y, float z) { return new V3(x, y, z); }
    public static Color M(Color a, Color b, float t) { t = Math.Max(0, Math.Min(1, t)); return Color.FromArgb((int)(a.R + (b.R - a.R) * t), (int)(a.G + (b.G - a.G) * t), (int)(a.B + (b.B - a.B) * t)); }
    static float S(double a) { return (float)Math.Sin(a); } static float C(double a) { return (float)Math.Cos(a); }
    /// Surface à partir d'une grille de points ; ferme : la première et la dernière colonne se touchent.
    public static void Nappe(Mb m, V3[,] p, Func<int, int, uint> col, bool deux, bool ferme) {
        int a = p.GetLength(0), b = p.GetLength(1); V3[,] n = new V3[a, b]; for (int i = 0; i < a; i++) for (int k = 0; k < b; k++) { V3 u = ferme ? p[i == a - 1 ? 1 : i + 1, k] - p[i == 0 ? a - 2 : i - 1, k] : p[Math.Min(a - 1, i + 1), k] - p[Math.Max(0, i - 1), k], v = p[i, Math.Min(b - 1, k + 1)] - p[i, Math.Max(0, k - 1)]; V3 q = u.Cross(v); n[i, k] = q.Lg > 1e-9f ? q.Norm() : V(0, 1, 0); }
        if (ferme && !deux) { float so = 0; for (int k = 0; k < b; k++) { V3 ce = V(0, 0, 0); for (int i = 0; i < a - 1; i++) ce = ce + p[i, k] * (1f / (a - 1)); for (int i = 0; i < a - 1; i++) so += n[i, k].Dot(p[i, k] - ce); } if (so < 0) for (int i = 0; i < a; i++) for (int k = 0; k < b; k++) n[i, k] = n[i, k] * -1; } /* tube fermé : normales vers l'extérieur */
        for (int f = 0; f < (deux ? 2 : 1); f++) { int o = m.S.Count; for (int i = 0; i < a; i++) for (int k = 0; k < b; k++) m.Som(p[i, k], f == 0 ? n[i, k] : n[i, k] * -1, col(i, k)); for (int i = 0; i < a - 1; i++) for (int k = 0; k < b - 1; k++) { int q = o + i * b + k; if (f == 0) { m.Tri(q, q + b, q + 1); m.Tri(q + 1, q + b, q + b + 1); } else { m.Tri(q, q + 1, q + b); m.Tri(q + 1, q + b + 1, q + b); } } }
    }
    /// Plume ou feuille : part de a, suit d, large de w (demi-largeur), courbée vers c.
    public static void Plume(Mb m, Color c, Color bout, V3 a, V3 d, V3 w, V3 c0) {
        const int L = 8; V3 no = d.Cross(w).Norm(); V3[,] p = new V3[5, L]; for (int k = 0; k < L; k++) { float u = k / (L - 1f), la = (float)Math.Pow(Math.Sin(Math.PI * Math.Min(1, .10 + u * .90)), .62) * (.72f + .4f * u); if (k == L - 1) la = 0; V3 ax = a + d * u + c0 * (u * u); for (int i = 0; i < 5; i++) { float x = (i - 2) / 2f; p[i, k] = ax + w * (x * la) + no * ((1 - x * x) * w.Lg * .22f); } }
        Nappe(m, p, delegate(int i, int k) { Color q = M(c, bout, (k / (L - 1f) - .45f) * 1.9f); return Mb.Col(i == 2 ? M(q, Color.White, .16f) : i % 4 == 0 ? M(q, Color.Black, .10f) : q); }, true, false);
    }
    /// Voile tendu entre des rayons, au bord festonné (nageoires, ailes de peau).
    public static void Voile(Mb m, Color c, Color bord, V3[] pied, V3[] tete, float feston, float creux) {
        const int SU = 5, L = 7; int n = pied.Length, a = (n - 1) * SU + 1; V3[,] p = new V3[a, L]; V3 no = (tete[0] - pied[0]).Cross(tete[n - 1] - pied[0]); no = no.Lg > 1e-7f ? no.Norm() : V(1, 0, 0);
        for (int i = 0; i < a; i++) { int r = Math.Min(n - 2, i / SU); float f = i / (float)SU - r, ar = S(f * Math.PI); V3 o = V3.Mix(pied[r], pied[r + 1], f), e = V3.Mix(tete[r], tete[r + 1], f); e = o + (e - o) * (1 - feston * ar); for (int k = 0; k < L; k++) { float u = k / (L - 1f); p[i, k] = V3.Mix(o, e, u) + no * (creux * (ar * u - .5f * u * u)); } }
        Nappe(m, p, delegate(int i, int k) { float u = k / (L - 1f); Color q = M(c, bord, u * u); return Mb.Col(i % SU == 0 ? M(q, Color.Black, .22f) : M(q, Color.White, .10f * u)); }, true, false);
        for (int i = 0; i < n; i++) m.Fil(Mb.Col(M(c, Color.Black, .18f)), .011f, .003f, pied[i], V3.Mix(pied[i], tete[i], .97f));
    }
    /// Langue de feu : cœur clair, pointe rouge, tige qui ondule.
    public static void Flamme(Mb m, V3 a, V3 h, float r, float ph, Color coeur, Color milieu, Color bout) {
        const int L = 11, N = 11; V3 d = h.Norm(), u = Math.Abs(d.Y) > .8f ? V(1, 0, 0) : V(0, 1, 0), v = d.Cross(u).Norm(); u = v.Cross(d); V3[,] p = new V3[N, L]; for (int k = 0; k < L; k++) { float t = k / (L - 1f), ra = r * (float)Math.Pow(Math.Sin(Math.PI * Math.Pow(.06 + t * .94, .60)), .85) * (1 - t * .25f); if (k == L - 1) ra = 0; V3 ax = a + h * t + u * (S(t * 4.6 + ph) * r * .75f * t) + v * (C(t * 3.9 + ph * 1.7) * r * .5f * t); for (int i = 0; i < N; i++) { double b = i * 2 * Math.PI / (N - 1); p[i, k] = ax + (u * C(b) + v * S(b)) * ra; } }
        Nappe(m, p, delegate(int i, int k) { float t = k / (L - 1f); return Mb.Col(t < .45f ? M(coeur, milieu, t / .45f) : M(milieu, bout, (t - .45f) / .5f), .82f - .25f * t); }, false, true);
    }
    /// Collerette ondulée autour d'un axe vertical.
    public static void Jupe(Mb m, Color c, Color bord, V3 o, float r0, float r1, float h, int plis, float amp) {
        int a = plis * 6 + 1; const int L = 6; V3[,] p = new V3[a, L]; for (int i = 0; i < a; i++) { double b = i * 2 * Math.PI / (a - 1); for (int k = 0; k < L; k++) { float u = k / (L - 1f), r = r0 + (r1 - r0) * (float)Math.Pow(u, .7) + amp * u * C(b * plis); p[i, k] = o + V(C(b) * r, -h * u + amp * .5f * u * S(b * plis), S(b) * r); } } Nappe(m, p, delegate(int i, int k) { float u = k / (L - 1f); return Mb.Col(M(M(c, bord, u * 1.1f), Color.White, k == L - 1 ? .25f : 0)); }, true, true);
    }
    /// Courbe lisse passant par tous les points.
    public static V3[] Courbe(V3[] q, int n) { V3[] r = new V3[(q.Length - 1) * n + 1]; for (int i = 0; i < r.Length; i++) { int k = Math.Min(q.Length - 2, i / n); float t = i / (float)n - k, t2 = t * t, t3 = t2 * t; V3 a = q[Math.Max(0, k - 1)], b = q[k], c = q[k + 1], d = q[Math.Min(q.Length - 1, k + 2)]; r[i] = (b * 2 + (c - a) * t + (a * 2 - b * 5 + c * 4 - d) * t2 + (a * -1 + b * 3 - c * 3 + d) * t3) * .5f; } return r; }
    /// Mèche de poils pointue, à section en losange ; le bout peut changer de couleur.
    public static void Meche(Mb m, Color c, Color bout, V3 a, V3 d, V3 w, V3 c0) {
        const int N = 7; V3 no = d.Cross(w).Norm() * (w.Lg * .55f); for (int z = 0; z < 2; z++) { const int L = 4; V3[,] p = new V3[N, L]; for (int k = 0; k < L; k++) { float u = z == 0 ? k * .19f : .57f + k * .43f / 3, la = u < .2f ? .30f + 3.5f * u : (float)Math.Pow(1 - (u - .2f) / .8f, .85); V3 ax = a + d * u + c0 * (u * u); for (int i = 0; i < N; i++) { double b = i * 2 * Math.PI / (N - 1); p[i, k] = ax + w * (C(b) * la) + no * (S(b) * la); } } Color q = z == 0 ? c : bout; Nappe(m, p, delegate(int i, int k) { return Mb.Col(q); }, false, true); }
    }
    /// Pavillon d'oreille creux : dos bombé, intérieur d'une autre couleur. pointe : 1 pointu, 0 rond.
    public static void Oreille(Mb m, Color dos, Color dedans, V3 a, V3 d, V3 cote, V3 face, float w, float pointe, float pli) {
        const int L = 13, N = 17; cote = cote.Norm(); face = face.Norm(); Func<float, float> W = delegate(float u) { float r = u < .5f ? .80f + .4f * u : (float)Math.Sqrt(Math.Max(0, 1 - (u - .5f) * (u - .5f) * 4)), q = (.72f + 1.1f * u) * (float)Math.Pow(1 - u, .78) * 1.18f; return w * (r + (q - r) * pointe); }; Func<float, V3> Ax = delegate(float u) { return a + d * u - face * (pli * u * u); };
        V3[,] p = new V3[N, L]; for (int k = 0; k < L; k++) { float u = k / (L - 1f), l = W(u); for (int i = 0; i < N; i++) { double b = i * 2 * Math.PI / (N - 1); float x = C(b), y = S(b); p[i, k] = Ax(u) + cote * (x * l) + face * (y > 0 ? l * (.10f * y - .24f * (1 - x * x)) : l * .50f * y); } } Nappe(m, p, delegate(int i, int k) { return Mb.Col(dos); }, false, true);
        const int A = 9, B = 9; V3[,] q2 = new V3[A, B]; for (int k = 0; k < B; k++) { float u = .06f + .78f * k / (B - 1f), l = W(u), e = .70f * (k == B - 1 ? .25f : k == B - 2 ? .72f : 1); for (int i = 0; i < A; i++) { float x = (i - 4) / 4f * e, y = (float)Math.Sqrt(1 - x * x); q2[i, k] = Ax(u) + cote * (x * l) + face * (l * (.10f * y - .24f * (1 - x * x)) + .004f); } } Nappe(m, q2, delegate(int i, int k) { return Mb.Col(M(dedans, Color.Black, .20f * (1 - k / (B - 1f)))); }, true, false);
    }
    /// Tache posée sur la peau : contour donné autour d'un centre, dans le plan (x, y) du visage.
    static void Pose(Mb m, Argile g, V3 p, V3 f, V3 x, V3 y, float recul, float cx, float cy, Func<double, PointF> bord, int seg, int an, float ecart, Func<float, float, uint> col) {
        V3[,] q = new V3[seg + 1, an + 1]; PointF[,] uv = new PointF[seg + 1, an + 1]; for (int i = 0; i <= seg; i++) { PointF b = bord(i * 2 * Math.PI / seg); for (int k = 0; k <= an; k++) { float t = k / (float)an, u = cx + (b.X - cx) * t, v = cy + (b.Y - cy) * t; uv[i, k] = new PointF(u, v); q[i, k] = k == 0 && i > 0 || i == seg ? q[0, k] : g.Toucher(p + x * u + y * v, f, recul) + f * ecart; } }
        int o = m.S.Count; for (int i = 0; i <= seg; i++) for (int k = 0; k <= an; k++) m.Som(q[i, k], f, col(uv[i, k].X, uv[i, k].Y)); for (int i = 0; i < seg; i++) for (int k = 0; k < an; k++) { int z = o + i * (an + 1) + k; m.Tri(z, z + 1, z + an + 1); m.Tri(z + 1, z + an + 2, z + an + 1); }
    }
    static void Axes(V3 f, float s, out V3 x, out V3 y) { x = V(0, 1, 0).Cross(f).Norm(); y = f.Cross(x).Norm(); if (s < 0) x = x * -1; }
    public static void Pastille(Mb m, Argile g, V3 p, V3 f, float rx, float ry, uint c, float ecart) { V3 x, y; f = f.Norm(); Axes(f, 1, out x, out y); Pose(m, g, p, f, x, y, .14f, 0, 0, delegate(double b) { return new PointF(C(b) * rx, S(b) * ry); }, 18, 3, ecart, delegate(float u, float v) { return c; }); }
    /// Trait au pinceau qui suit la peau, effilé aux deux bouts.
    public static void Trait(Mb m, Argile g, V3 p, V3 f, float s, uint c, float e, float ecart, params PointF[] pts) {
        V3 x, y; f = f.Norm(); Axes(f, s, out x, out y); V3[] q = new V3[pts.Length]; for (int i = 0; i < q.Length; i++) q[i] = V(pts[i].X, pts[i].Y, 0); q = q.Length > 2 ? Courbe(q, 5) : q; int n = q.Length; V3[,] r = new V3[n, 2]; for (int i = 0; i < n; i++) { V3 d = (q[Math.Min(n - 1, i + 1)] - q[Math.Max(0, i - 1)]).Norm(); float t = i / (n - 1f), l = e * (.25f + .75f * (float)Math.Pow(Math.Sin(Math.PI * t), .5)); for (int k = 0; k < 2; k++) { V3 u = q[i] + V(-d.Y, d.X, 0) * (k == 0 ? l : -l); r[i, k] = g.Toucher(p + x * u.X + y * u.Y, f, .14f) + f * ecart; } }
        int o = m.S.Count; for (int i = 0; i < n; i++) for (int k = 0; k < 2; k++) m.Som(r[i, k], f, c); for (int i = 0; i < n - 1; i++) { int z = o + i * 2; m.Tri(z, z + 1, z + 2); m.Tri(z + 1, z + 3, z + 2); }
    }
    /// OEil dessiné sur le visage. style : 0 rond, 1 vif, 2 fier, 3 doux. x va vers l'extérieur du visage.
    public static void Oeil(Mb m, Argile g, int osOeil, int osTete, V3 p, V3 f, int s, float w, float h, int style, Color iris, Color trait, bool lueur) {
        V3 x, y; f = f.Norm(); Axes(f, s, out x, out y); float rec = Math.Max(.10f, h * 1.6f), cy = -.12f * h; int os0 = m.Os; uint mat0 = m.Mat; m.Mat = 0; float mi = s < 0 ? -1 : 1;
        Func<float, float> Haut = delegate(float u) { float e = h * (float)Math.Sqrt(Math.Max(0, 1 - u * u)); return style == 1 ? Math.Min(e, h * .88f) : style == 2 ? Math.Min(e, h * (.40f + .40f * u)) : style == 3 ? Math.Min(e, h * (.70f - .04f * u)) : e; };
        Func<float, float, bool> Ded = delegate(float u, float v) { u /= w; return Math.Abs(u) < 1 && v < Haut(u) && v > -h * .94f * (float)Math.Sqrt(1 - u * u); };
        Func<float, float, float, float, Func<double, PointF>> Rond = delegate(float ox, float oy, float rx, float ry) { return delegate(double b) { float dx = C(b) * rx, dy = S(b) * ry, lo = 0, hi = 1; if (Ded(ox + dx, oy + dy)) return new PointF(ox + dx, oy + dy); for (int i = 0; i < 12; i++) { float t = (lo + hi) * .5f; if (Ded(ox + dx * t, oy + dy * t)) lo = t; else hi = t; } return new PointF(ox + dx * lo, oy + dy * lo); }; };
        // paupière fermée : cachée sous l'œil, elle apparaît quand il se ferme
        m.Os = osTete; Trait(m, g, p, f, s, Mb.Col(trait), h * .075f, .0012f, new PointF(-w * .85f, -.02f * h), new PointF(0, -.28f * h), new PointF(w * .85f, -.02f * h)); m.Os = osOeil;
        Func<double, PointF> bo = Rond(0, cy, w * 2, h * 2.4f); Pose(m, g, p, f, x, y, rec, 0, cy, delegate(double b) { PointF q = bo(b); return new PointF(q.X * 1.10f, cy + (q.Y - cy) * 1.09f); }, 30, 4, .0022f, delegate(float u, float v) { return Mb.Col(trait); });
        if (lueur) { Color l2 = Color.FromArgb(255, 236, 150); Pose(m, g, p, f, x, y, rec, 0, cy, bo, 30, 4, .0034f, delegate(float u, float v) { return Mb.Col(l2, .9f); }); }
        else {
            Pose(m, g, p, f, x, y, rec, 0, cy, bo, 30, 4, .0032f, delegate(float u, float v) { return Mb.Col(v > Haut(u / w) - h * .30f ? Color.FromArgb(206, 212, 230) : Color.White, .10f); }); float ix = -.10f * w, iy = -.06f * h, ir = w * .70f, ih = h * .80f; Color so = M(iris, Color.FromArgb(20, 14, 34), .55f), cl = M(iris, Color.White, .42f);
            Pose(m, g, p, f, x, y, rec, ix, iy, Rond(ix, iy, ir, ih), 28, 4, .0044f, delegate(float u, float v) { float t = (v - iy) / ih; return Mb.Col(t > .1f ? M(iris, so, (t - .1f) * 1.5f) : M(iris, cl, (.1f - t) * .95f), .16f); }); Pose(m, g, p, f, x, y, rec, ix, iy, Rond(ix, iy + h * .03f, ir * .50f, ih * .58f), 22, 3, .0056f, delegate(float u, float v) { return Mb.Col(Color.FromArgb(22, 16, 34)); });
            uint bl = Mb.Col(Color.White, .55f); float hx = ix + mi * w * .24f, hy = (style > 1 ? .10f : .30f) * h; Pose(m, g, p, f, x, y, rec, hx, hy, Rond(hx, hy, w * .20f, h * .19f), 16, 2, .0070f, delegate(float u, float v) { return bl; }); Pose(m, g, p, f, x, y, rec, ix - mi * w * .22f, -h * .46f, Rond(ix - mi * w * .22f, -h * .46f, w * .10f, h * .09f), 12, 2, .0070f, delegate(float u, float v) { return bl; });
        }
        float ex = style == 2 ? .10f : .16f; Trait(m, g, p, f, s, Mb.Col(trait), h * (style == 2 ? .13f : .10f), .0076f, new PointF(-w * (style == 2 ? 1.04f : .90f), Haut(-.90f) + (style == 2 ? 0 : -.02f * h)), new PointF(-w * .5f, Haut(-.5f) + .03f * h), new PointF(0, Haut(0) + .03f * h), new PointF(w * .6f, Haut(.6f) + .03f * h), new PointF(w * (1.06f + ex), Haut(.93f) + ex * h * .5f));
        m.Os = os0; m.Mat = mat0;
    }
}
