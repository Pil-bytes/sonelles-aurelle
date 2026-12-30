// Synthétiseur et musique composée par le code : une forme AABA différente par région.
using System; using System.Collections.Generic; using System.Runtime.InteropServices; using System.Threading;
public class Audio {
    [StructLayout(LayoutKind.Sequential)] struct Format { public ushort Tag, Canaux; public uint Freq, Octets; public ushort Bloc, Bits, Extra; }
    [StructLayout(LayoutKind.Sequential)] struct Entete { public IntPtr Data; public uint Taille, Lu; public IntPtr User; public uint Etat, Boucles; public IntPtr Suiv, Res; }
#if !WEB
    [DllImport("winmm.dll")] static extern int waveOutOpen(out IntPtr h, int id, ref Format f, IntPtr cb, IntPtr inst, int flags); [DllImport("winmm.dll")] static extern int waveOutPrepareHeader(IntPtr h, IntPtr hdr, int n); [DllImport("winmm.dll")] static extern int waveOutWrite(IntPtr h, IntPtr hdr, int n);
#endif
    /// Navigateur : le jeu décrit ses sons, un ouvrier à part les fabrique sans jamais attendre l'image.
    public static Action<double[]> Relais;
    class Voix { public double F, Vol, Dec, T, Ph; public int Timbre; public bool Mus; /* gauche -1, droite 1 */ public float Pan; public double Bas; /* son tout prêt, et sans écho */ public float[] Son; public bool Mat; /* enveloppe retournée : le son gonfle puis se coupe */ public bool Inv; }
    /// Un musicien de l'équipe : timbre de son type, motif propre à son espèce, hauteur de sa voix.
    public class Musicien { public int Sp, T, Graine; public double Haut; }
    /// L'orchestre joue la musique d'exploration : chaque place a son rôle. Renfort : instruments ajoutés par un village reconnaissant.
    public volatile Musicien[] Orchestre; public volatile int Renfort; public volatile bool Envers, Silence, Pluie; public volatile float VolConcert = 1; public const int Concert = 30;
    public static Musicien Jouant(Sonelle s) { Musicien m = new Musicien(); m.Sp = s.Sp; m.T = TimT[s.E.T1]; m.Graine = (s.E.Origine + 3) * 40503 ^ s.E.Origine * 977; m.Haut = Math.Pow(2, (s.Voix % 100 < 20 ? -1 : s.Voix % 100 > 80 ? 1 : 0)); return m; }
    public static readonly string[] Roles = { "mélodie", "arpège", "basse", "nappe", "contre-chant", "percussion" };
    const int SR = 44100, N = 1024; readonly List<Voix> voix = new List<Voix>(); readonly object verrou = new object(); public int VolM = 7, VolS = 8; public volatile int Air = -1; public volatile bool Accordage, Sourdine; public volatile float F1 = 220, F2 = 220; double volAcc, p1, p2, volMus = 1; int reste, pas, airJoue = -9; int[] prog, mel, rythme; double tonique, tempo; int[] gamme; int timM, timA; readonly double[] echo = new double[SR / 3], echoD = new double[SR * 2 / 7]; int ie, ieD; uint alea = 2463534242; double fr1, fr2, fr3, ambG, ambT, prochainCri; public volatile string Fond = ""; public volatile float Nuit; double Hasard() { alea ^= alea << 13; alea ^= alea >> 17; alea ^= alea << 5; return alea / 2147483648.0 - 1; }
    // ---- pas : le talon, le déroulé puis la pointe ; chaque sol est un essaim de petits grains qui craquent, froissent ou claquent
    /// 0 herbe, 1 pierre, 2 sable, 3 neige, 4 gravier, 5 feuilles mortes, 6 terre et mousse, 7 eau peu profonde.
    const int NbPas = 6; readonly float[][][] tapis = new float[16][][]; int pied, dernierPas = -1; readonly Random hPas = new Random(71);
    // sourd, grains, grave et aigu des grains (Hz), durée d'un grain (ms), inégalité, frottement, grave et aigu du frottement, claquement, voile
    static readonly double[][] Sols = {
        new double[] { .55, 46, 1300, 4200, 1.3, 1.5, .34, 700, 2600, 0, 4800 }, new double[] { .42, 7, 1800, 4200, 1.2, 1.4, .05, 1800, 4600, .85, 6500 },
        new double[] { .42, 260, 1500, 5200, .7, 1.2, .42, 900, 3600, 0, 5200 }, new double[] { .40, 190, 650, 2300, 3.0, 1.6, .30, 380, 1500, 0, 3600 },
        new double[] { .45, 62, 1500, 5200, 2.2, 2.4, .12, 900, 3000, .10, 6200 }, new double[] { .38, 58, 2100, 7000, 1.6, 2.6, .24, 1500, 5200, 0, 7500 },
        new double[] { .85, 26, 700, 2400, 1.6, 1.6, .20, 350, 1500, 0, 3000 }, new double[] { .45, 14, 900, 2600, 2.0, 1.3, .55, 350, 1900, 0, 3800 } };
    static double Cloche2(double x, double c, double l) { x = (x - c) / l; return Math.Exp(-x * x * .5); }
    /// Un pas complet, calculé une fois puis rejoué à des hauteurs légèrement différentes.
    public static float[] Empreinte(int sol, bool vite, int graine) {
        double[] p = Sols[sol]; Random r = new Random(sol * 101 + graine * 13 + (vite ? 7 : 0)); double tal = .012, poi = (vite ? .062 : .105) * (.9 + .2 * r.NextDouble()), kp = (vite ? .9 : .62) * (.85 + .3 * r.NextDouble()); int n = (int)(SR * (sol == 7 ? .42 : sol == 3 ? .34 : .28)); double[] s = new double[n];
        Func<double, double> appui = delegate(double t) { return Cloche2(t, tal, t < tal ? .004 : .016) + kp * Cloche2(t, poi, t < poi ? .024 : .030) + .16 * Cloche2(t, (tal + poi) * .5, .03); };
        double f0 = 78 + 22 * r.NextDouble(), ph = 0, bs = 0, bs2 = 0; for (int i = 0; i < n; i++) { double t = i / (double)SR; ph += 2 * Math.PI * (f0 * (1 + .8 * Math.Exp(-t * 90))) / SR; double b = r.NextDouble() * 2 - 1; bs += (b - bs) * .035; bs2 += (bs - bs2) * .035; double q = Math.Max(0, t - poi); s[i] += p[0] * (Math.Min(1, t * 500) * Math.Exp(-t * 48) * (Math.Sin(ph) * .55 + bs2 * 5.5) + (q > 0 ? kp * .5 * Math.Min(1, q * 160) * Math.Exp(-q * 42) * bs2 * 6 : 0)); }
        int ng = (int)(p[1] * (.8 + .4 * r.NextDouble())); for (int g = 0; g < ng; g++) {
            double t = r.NextDouble() < 1 / (1 + kp * 1.35) ? tal + (r.NextDouble() + r.NextDouble() + r.NextDouble() - 1.1) * .013 : poi + (r.NextDouble() + r.NextDouble() + r.NextDouble() - 1.5) * .038; if (t < .001) t = .001 + .004 * r.NextDouble();
            double fc = p[2] * Math.Pow(p[3] / p[2], r.NextDouble()), tau = p[4] * .001 * (.5 + 1.2 * r.NextDouble()), am = Math.Pow(r.NextDouble(), p[5] * 1.6) * 2.6 / Math.Sqrt(p[1] + 6); double w = 2 * Math.PI * fc / SR, R = Math.Exp(-1 / (tau * SR)), y1 = 0, y2 = 0; int d = (int)(t * SR), lg = (int)(tau * SR * 6) + 40; for (int i = 0; i < lg && d + i < n; i++) { double x = i < 14 ? r.NextDouble() * 2 - 1 : 0, y = x * .5 + 2 * R * Math.Cos(w) * y1 - R * R * y2; y2 = y1; y1 = y; s[d + i] += y * am * .30; } }
        double l1 = 0, l2 = 0, vac = 0, vb = 0, a1 = 1 - Math.Exp(-2 * Math.PI * p[8] / SR), a2 = 1 - Math.Exp(-2 * Math.PI * p[7] / SR); for (int i = 0; i < n; i++) { double t = i / (double)SR, b = r.NextDouble() * 2 - 1; l1 += (b - l1) * a1; l2 += (l1 - l2) * a2; if (i % 90 == 0) vb = r.NextDouble(); vac += (vb - vac) * .02; s[i] += p[6] * (l1 - l2) * appui(t) * (.35 + 1.3 * vac); }
        if (p[9] > 0) { double[] fm = { 640, 1230, 2150, 3350 }, am = { .5, .42, .30, .16 }, de = { 130, 190, 260, 380 }; double ec = .94 + .12 * r.NextDouble(); for (int c = 0; c < 2; c++) for (int k = 0; k < 4; k++) { int d = (int)((c == 0 ? .006 : poi + .008) * SR); double a = am[k] * p[9] * (c == 0 ? .5 : .20 * kp) * (.7 + .6 * r.NextDouble()), w = 2 * Math.PI * fm[k] * ec * (c == 0 ? 1 : 1.12) / SR; for (int i = 0; d + i < n; i++) { double t = i / (double)SR; s[d + i] += a * Math.Min(1, t * 2500) * Math.Exp(-t * de[k]) * Math.Sin(w * i); } } }
        if (sol == 7) for (int g = 0; g < 9; g++) { double t0 = .01 + r.NextDouble() * .2, f = 380 + 750 * r.NextDouble(), a = .10 + .14 * r.NextDouble(), pb = 0; int d = (int)(t0 * SR); for (int i = 0; d + i < n; i++) { double t = i / (double)SR; pb += 2 * Math.PI * f * (1 + t * 9) / SR; s[d + i] += a * Math.Min(1, t * 900) * Math.Exp(-t * 62) * Math.Sin(pb); } }
        double v1 = 0, v2 = 0, k1 = 1 - Math.Exp(-2 * Math.PI * p[10] / SR), en = 0; for (int i = 0; i < n; i++) { v1 += (s[i] - v1) * k1; v2 += (v1 - v2) * k1; s[i] = v2 * Math.Min(1, (n - i) / 1200.0); en += s[i] * s[i]; }
        // même force ressentie d'un sol à l'autre, pointes adoucies
        double g0 = .115 / Math.Sqrt(en / (SR * .12) + 1e-9); float[] o = new float[n]; for (int i = 0; i < n; i++) o[i] = (float)(Math.Tanh(s[i] * g0 * 1.6) / 1.6); return o;
    }
    public void Preparer(int c) { if (tapis[c] != null) return; float[][] t = new float[NbPas][]; for (int i = 0; i < NbPas; i++) t[i] = Empreinte(c / 2, c % 2 == 1, i); tapis[c] = t; }
    public void Pas(int sol, bool vite, bool resonne) {
        if (Relais != null) { Relais(new double[] { 1, sol, vite ? 1 : 0, resonne ? 1 : 0, VolS }); return; } int c = sol * 2 + (vite ? 1 : 0); Preparer(c); int k = hPas.Next(NbPas); if (k == dernierPas) k = (k + 1) % NbPas; dernierPas = k; pied = 1 - pied;
        Voix v = new Voix(); v.Son = tapis[c][k]; v.F = .93 + .13 * hPas.NextDouble() + pied * .02; v.Vol = (vite ? .32 : .22) * (.82 + .3 * hPas.NextDouble()) * VolS / 8.0; v.Pan = (pied * 2 - 1) * .13f; v.Mat = !resonne; lock (verrou) voix.Add(v);
    }
    /// Rejoue ce que le jeu a décrit par Relais.
    public void Entendre(double[] d) { if (d[0] == 0) Aj(d[1], (int)d[2], d[3], d[4], d[5], false, (float)d[6], d[7] == 1); else { VolS = (int)d[4]; Pas((int)d[1], d[2] == 1, d[3] == 1); } }
    void Br(double f, double vol, double duree, double retard) { Aj(f, 6, vol * VolS / 8.0, duree, retard, false); }
    /// Départ d'une note : le souffle du projectile.
    public void Elan(int type, int puiss) { double v = puiss >= 75 ? .10 : .07; Br(type == 1 ? 900 : type == 3 || type == 8 ? 350 : type == 4 ? 6000 : 1500, v, .38, .08); if (type == 7) Br(2600, v, .5, .14); if (type == 6) for (int i = 0; i < 3; i++) Note(440 * (1 + i * .25), 1, .07, .4, .08 + i * .05); if (type == 5) for (int i = 0; i < 3; i++) Note(620 - i * 60, 0, .05, .3, .1 + i * .11); }
    /// Geste de la note : course, bond, rayon qui se charge, pluie... d = instant du contact.
    public void Allure(char st, float d) { switch (st) {
        case 'c': for (int i = 0; i < 4; i++) Br(260 + i * 40, .10 + i * .02, .06, .16 + i * .085); break; case 'b': Br(420, .10, .12, .16); Br(1500, .06, .3, .24); break; case 't': Br(5200, .10, .16, d - .10); Br(3400, .08, .14, d - .04); break;
        case 'm': Br(300, .08, .06, .2); Note(120, 5, .16, .10, .42); Note(138, 5, .17, .10, .56); break; case 'e': Br(600, .09, .3, .16); break; case 's': for (int i = 0; i < 6; i++) Note(700 + i * 90, 0, .035, .09, .10 + i * .05); break;
        case 'r': Note(220, 2, .05, .3, 0); Note(330, 2, .05, .25, .1); Note(165, 1, .09, .45, .25); Br(1900, .08, .45, .25); break; case 'y': for (int i = 0; i < 6; i++) Note(1100 - i * 110, 0, .035, .14, d - .5 + i * .06); break; case 'o': Br(170, .20, .5, .10); break; case 'v': Br(1300, .08, .6, .1); Br(2300, .06, .45, .25); break; } }
    /// Arrivée d'une note : une matière sonore par type.
    public void Choc(int type, int puiss, bool crit) {
        double k = (puiss >= 100 ? 1.35 : puiss >= 75 ? 1.15 : 1) * (crit ? 1.25 : 1); Note(crit ? 62 : 88, 5, .26 * k, crit ? .5 : .32, 0); switch (type) {
            case 0: Br(800, .22 * k, .7, 0); Br(2400, .09 * k, .45, .05); for (int i = 0; i < 4; i++) Note(520 + i * 170, 0, .03, .1, .12 + i * .07); break;
            case 1: Br(600, .26 * k, .8, 0); for (int i = 0; i < 9; i++) Br(3200 + i * 300, .10, .03, .05 + i * .055 + (i * 7 % 3) * .02); break;
            case 2: for (int i = 0; i < 4; i++) Note(150 + i * 45, 1, .10 * k, .14, i * .04); Br(1700, .12 * k, .35, .02); break;
            case 3: Note(48, 5, .34 * k, .7, 0); Br(300, .30 * k, .4, 0); Br(1400, .10 * k, .16, .01); break;
            case 4: Note(1870, 2, .09 * k, .8, 0); Note(2790, 2, .06 * k, .6, .01); Note(3620, 2, .04 * k, .5, .03); Br(6500, .08 * k, .12, 0); break;
            case 5: for (int i = 0; i < 5; i++) Note(392, 3, .09 * k * Math.Pow(.68, i), .4, i * .15); Note(196, 0, .08 * k, .9, 0); break;
            case 6: Note(294, 1, .12 * k, .9, 0); Note(370, 1, .10 * k, .9, .02); Note(440, 1, .10 * k, .9, .04); Note(587, 1, .08 * k, 1.1, .06); break;
            case 7: Br(1300, .24 * k, .8, 0); Br(3400, .10 * k, .6, .08); break;
            default: Note(55, 3, .20 * k, 1.1, 0); Note(58.5, 3, .16 * k, 1.1, 0); Br(220, .30 * k, .5, 0); break; }
        if (crit) { Note(1319, 2, .10, .6, .02); Note(1976, 2, .08, .7, .07); }
    }
    public void Soutien(string e) { double[] f = e == "force" ? new double[] { 392, 494, 587, 784 } : e == "soin" || e == "purge" ? new double[] { 523, 659, 784, 1047 } : new double[] { 330, 440, 494, 659 }; for (int i = 0; i < 4; i++) Note(f[i], e == "force" ? 1 : 2, .085, .7, i * .07); }
    public void Victoire(bool grande) { double[] f = grande ? new double[] { 392, 523, 659, 784, 1047, 1319 } : new double[] { 523, 659, 784, 1047 }; for (int i = 0; i < f.Length; i++) { Note(f[i], 1, .12, .7, i * .1); Note(f[i] / 2, 0, .06, .7, i * .1); } for (int i = 0; i < 3; i++) Note(f[f.Length - 1] / (i == 0 ? 1 : i == 1 ? 1.26 : 1.5), 2, .1, 1.6, f.Length * .1); }
    // 0 vent (flûte), 1 corde pincée, 2 cloche, 3 nappe, 4 basse, 5 tambour
    static readonly int[] Majeur = { 0, 2, 4, 5, 7, 9, 11 }, Mineur = { 0, 2, 3, 5, 7, 8, 10 }, Dorien = { 0, 2, 3, 5, 7, 9, 10 }, Phryg = { 0, 1, 3, 5, 7, 8, 10 };
    static readonly int[][] Progs = { new int[] { 0, 4, 5, 3 }, new int[] { 0, 5, 3, 4 }, new int[] { 0, 3, 0, 4 }, new int[] { 0, 6, 5, 6 }, new int[] { 0, 2, 3, 4 }, new int[] { 0, 5, 1, 4 } };
#if !WEB
    public void Demarrer() { Thread t = new Thread(Boucle); t.IsBackground = true; t.Priority = ThreadPriority.AboveNormal; t.Start(); t = new Thread(delegate() { for (int c = 0; c < 16; c++) Preparer(c); }); t.IsBackground = true; t.Priority = ThreadPriority.BelowNormal; t.Start(); }
#endif
    public void Note(double f, int timbre, double vol, double duree, double retard) { Aj(f, timbre, vol * VolS / 8.0, duree, retard, false); } public void Note(double f, int timbre, double vol, double duree, double retard, float pan, bool inv) { Aj(f, timbre, vol * VolS / 8.0, duree, retard, false, pan, inv); }
    void Aj(double f, int timbre, double vol, double duree, double retard, bool mus) { Aj(f, timbre, vol, duree, retard, mus, 0, mus && Envers); }
    void Aj(double f, int timbre, double vol, double duree, double retard, bool mus, float pan, bool inv) { if (Relais != null) { Relais(new double[] { 0, f, timbre, vol, duree, retard, pan, inv ? 1 : 0 }); return; } lock (verrou) { if (voix.Count > 64) return; Voix v = new Voix(); v.F = f; v.Timbre = timbre; v.Vol = vol; v.Dec = 5 / duree; v.T = -retard; v.Mus = mus; v.Inv = inv; v.Pan = !mus ? pan : timbre == 4 || timbre == 5 ? 0 : timbre == 3 ? (voix.Count % 2 == 0 ? -.5f : .5f) : timbre == timM ? .15f : -.35f; voix.Add(v); } }
    static readonly int[] TimT = { 0, 1, 0, 5, 2, 3, 1, 0, 3 };
    public void Cri(Espece e) { Cri(e, 50, false, 1, 0); } public void Cri(Sonelle s) { Cri(s.E, s.Voix, s.Rare, 1, 0); }
    /// Cri d'une Sonelle : l'espèce donne l'air, la voix donne la hauteur. Un timbre rare sonne faux, une voix à l'envers dit tout dans l'autre sens.
    public void Cri(Espece e, int voix, bool rare, double vol, float pan) {
        double f = (210 + (e.Num * 97 % 390)) * Math.Pow(2, (voix % 100 - 50) / 50.0 * 4 / 12); if (e.Stade > 0) f *= .8; int t = TimT[e.T1], don = voix / 100; int[] iv = e.Num % 3 == 0 ? new int[] { 0, 4, 7 } : e.Num % 3 == 1 ? new int[] { 0, 7, 5 } : new int[] { 7, 3, 0 }; t = t == 5 ? 2 : t;
        for (int i = 0; i < 3; i++) { int k = don == 2 ? 2 - i : i; double g = f * Math.Pow(2, iv[k] / 12.0), d = .5 + k * .2, r = i * (don == 2 ? .2 : .11); Note(g, t, .15 * vol, d, r, pan, don == 2); if (rare) Note(g * 1.034, t, .13 * vol, d * 1.3, r + .015, pan, don == 2); if (don == 1) Note(g * 2, 2, .05 * vol, d * 1.6, r, pan, false); }
    }
    /// Accord d'équipe, tel qu'il sonne.
    public void Accord(int a) { int[] iv = a == 1 ? new int[] { 0, 4, 7, 12 } : a == 2 ? new int[] { 0, 3, 7, 12 } : a == 3 ? new int[] { 0, 1, 2, 11 } : a == 4 ? new int[] { 0, 5, 7, 12 } : new int[] { 0, 3, 6, 9 }; for (int i = 0; i < 4; i++) { Note(262 * Math.Pow(2, iv[i] / 12.0), 1, .11, 1.6, i * .06); Note(262 * Math.Pow(2, iv[i] / 12.0), 3, .04, 2.2, .1); } }
    /// Berceuse écrite à deux : chacune répond à l'autre.
    public void Berceuse(Sonelle a, Sonelle b) { int[] g = { 0, 2, 4, 7, 9, 12, 14 }; Random r = new Random(a.Sp * 151 + b.Sp); int d = 3; for (int i = 0; i < 16; i++) { Sonelle s = i / 4 % 2 == 0 ? a : b; int t = TimT[s.E.T1]; d = Math.Max(0, Math.Min(6, d + r.Next(-2, 3))); if (i == 15) d = 0; Note(330 * Math.Pow(2, g[d] / 12.0) * (i / 4 % 2 == 0 ? 1 : .5), t == 5 ? 2 : t, .10, 1.1, i * .3); if (i % 4 == 0) Note(165, 3, .03, 1.8, i * .3); } }
    /// L'ensemble : la mélodie du lieu, mais des musiciens qui changent avec l'équipe.
    void Ensemble(Musicien[] o, int i, int tab, int ac, double v) {
        for (int k = 0; k < o.Length && k < 6; k++) {
            Musicien m = o[k]; int gr = m.Graine & 0x7fffffff, mot = (gr ^ gr >> 7) & 0xffff | 0x1111, t = m.T == 5 ? 1 : m.T == 4 ? 1 : m.T; double h = m.Haut; bool sourd = m.T == 5; switch (k) {
                case 0: if (rythme[tab + i] == 1) Aj(Hz(mel[tab + i]) * (h < 1 ? .5 : 1), t, .070 * v, sourd ? .35 : t == 0 ? .8 : 1.3, 0, true); else if (i > 0 && rythme[tab + i - 1] == 1 && (gr >> (i % 11) & 3) == 0) Aj(Hz(mel[tab + i - 1] + 1) * (h < 1 ? .5 : 1), t, .034 * v, .4, 0, true); break;
                case 1: if ((mot >> (i % 16) & 1) == 1 && i % 2 == (gr & 1) * (i % 8 == 0 ? 0 : 1)) Aj(Hz(ac + new int[] { 0, 2, 4, 7 }[gr >> (i % 13) & 3]) * h, t, .030 * v, sourd ? .3 : .7, 0, true); break;
                case 2: if (i % 8 == 0 || i % 8 == 3 + gr % 4) Aj(Hz(ac + (i % 8 == 0 ? 0 : 4)) / 2, m.T == 2 || m.T == 3 ? m.T : 4, .11 * v, 1.2, 0, true); break;
                case 3: if (i % 8 == 0) for (int q = 0; q < 3; q++) Aj(Hz(ac + q * 2) * (h > 1 ? 2 : 1), t == 1 ? 3 : t, .017 * v, 2.6, q * .03, true); break;
                case 4: if (i % 4 == 0 && (gr >> (i / 4) & 1) == 1) Aj(Hz(Math.Max(0, mel[tab + i] - 2 - gr % 2 * 2)) * h, t, .036 * v, 1.2, 0, true); break;
                default: if (i % 8 == 0) Aj(70, 5, .11 * v, .25, 0, true); if ((mot >> (i % 16) & 1) == 1 && i % 2 == 0) { if (m.T == 2) Aj(Hz(ac + 7) * 2, 2, .014 * v, .6, 0, true); else Aj(sourd ? 210 : 5200, sourd ? 5 : 6, (sourd ? .06 : .016) * v, .1, 0, true); } break;
            }
        }
        if (o.Length < 3 && i % 8 == 0) Aj(Hz(ac) / 2, 4, .055 * v, 1.9, 0, true); if (o.Length < 4 && i % 8 == 0) for (int k = 0; k < 3; k++) Aj(Hz(ac + k * 2), 3, .010 * v, 2.6, 0, true);
    }
    /// Un instrument de plus par histoire terminée dans le village.
    void Village(int n, int i, int tab, int ac, double v) {
        if (n > 0 && i % 4 == 2) Aj(6200, 6, .022 * v, .09, 0, true); if (n > 1 && i % 8 == 0) Aj(Hz(mel[tab + i]) * 2, 2, .020 * v, 1.1, 0, true); if (n > 2 && i % 8 == 4) Aj(Hz(ac + 4) / 2, 4, .07 * v, .7, 0, true); if (n > 3 && rythme[tab + i] == 1 && i % 2 == 0) Aj(Hz(mel[tab + i] + 2), 1, .026 * v, .8, 0, true);
        if (n > 4 && (i % 16 == 0 || i % 16 == 10)) Aj(66, 5, .12 * v, .3, 0, true); if (n > 5 && i % 2 == 1) Aj(Hz(ac + new int[] { 7, 9, 11, 9 }[i / 2 % 4]), 0, .014 * v, .35, 0, true);
    }
    void Composer(int a) {
        airJoue = a; pas = 0; Random r = new Random(a * 7919 + 13); bool combat = a >= 20 && a < Concert; gamme = a == 5 || a == 12 || a == 7 || a == 22 ? Mineur : a == 11 || a == 21 ? Phryg : a == 2 || a == 6 || a == 10 || a == 20 ? Dorien : Majeur; prog = Progs[(a * 5 + r.Next(3)) % 6]; tonique = 130.8 * Math.Pow(2, (a * 5 % 12) / 12.0); if (tonique > 200) tonique /= 1.5; tempo = combat ? .135 : a == 7 ? .36 : .2 + (a * 3 % 5) * .018; timM = combat ? 1 : new int[] { 0, 0, 1, 1, 0, 1, 0, 3, 1, 2, 0, 2, 3, 2 }[a % 14]; timA = timM == 1 ? 2 : 1;
        mel = new int[64]; rythme = new int[64]; int d = 7; for (int s = 0; s < 2; s++) for (int i = 0; i < 32; i++) { int k = s * 32 + i, ac = prog[i / 8 % 4]; bool fort = i % 4 == 0; rythme[k] = fort ? (r.NextDouble() < .85 ? 1 : 0) : r.NextDouble() < (combat ? .6 : a == 7 ? .1 : i % 2 == 0 ? .5 : .2) ? 1 : 0; if (i >= 28) rythme[k] = i == 28 ? 1 : 0; if (fort) { int m = d, b = 99; for (int q = 2; q < 15; q++) { int g = (q - ac + 14) % 7; if ((g == 0 || g == 2 || g == 4) && Math.Abs(q - d) < b && (q != d || r.Next(2) == 0)) { b = Math.Abs(q - d); m = q; } } d = m; } else d = Math.Max(3, Math.Min(14, d + r.Next(-1, 2))); if (s == 1 && i % 8 == 0) d = Math.Min(14, d + 2); mel[k] = d; }
    }
    double Hz(int deg) { int o = (int)Math.Floor(deg / 7.0); return tonique * Math.Pow(2, o + gamme[deg - o * 7] / 12.0); }
    void Mesure() {
        int a = Air; if (a != airJoue) { if (a < 0) { airJoue = a; return; } Composer(a); } if (a < 0) return; double v = VolM / 8.0 * .9; if (a == Concert) v *= VolConcert; if (v <= 0) { pas++; return; } int p = Envers ? 127 - pas % 128 : pas % 128, sec = p / 32, i = p % 32, tab = sec == 2 ? 32 : 0, ac = prog[i / 8]; bool combat = a >= 20 && a < Concert; Musicien[] or = Orchestre; if (!combat && or != null && or.Length > 0) { Ensemble(or, i, tab, ac, v); if (Renfort > 0) Village(Renfort, i, tab, ac, v); pas++; return; } if (!combat && Renfort > 0) Village(Renfort, i, tab, ac, v);
        if (rythme[tab + i] == 1) Aj(Hz(mel[tab + i]) * (timM == 3 ? 1 : 1), timM, .062 * v, timM == 0 ? .8 : 1.3, 0, true);
        if (i % 8 == 0) { Aj(Hz(ac) / 2, 4, .10 * v, combat ? .8 : 1.9, 0, true); if (!combat) for (int k = 0; k < 3; k++) Aj(Hz(ac + k * 2), 3, .018 * v, 2.6, 0, true); } if (combat && i % 4 == 2) Aj(Hz(ac) / 2, 4, .08 * v, .4, 0, true);
        if (a != 7 && (i % 2 == 0 || combat)) Aj(Hz(ac + new int[] { 0, 4, 2, 4, 7, 4, 2, 4 }[i % 8]), timA, .022 * v, .7, 0, true); if (combat || a == 3 || a == 5 || a == 8) { if (i % 8 == 0 || combat && i % 8 == 5) Aj(70, 5, .16 * v, .25, 0, true); if (i % 8 == 4) { Aj(190, 5, .07 * v, .16, 0, true); Aj(1900, 6, .035 * v, .12, 0, true); } if (i % 2 == 0) Aj(6500, 6, .012 * v, .05, 0, true); } pas++;
    }
#if !WEB
    void Boucle() {
        IntPtr h; Format f = new Format(); f.Tag = 1; f.Canaux = 2; f.Freq = SR; f.Bits = 16; f.Bloc = 4; f.Octets = SR * 4; if (waveOutOpen(out h, -1, ref f, IntPtr.Zero, IntPtr.Zero, 0) != 0) return;
        int th = Marshal.SizeOf(typeof(Entete)), off = (int)Marshal.OffsetOf(typeof(Entete), "Etat"); IntPtr[] hd = new IntPtr[4], da = new IntPtr[4]; bool[] neuf = { true, true, true, true }; short[] b = new short[N * 2];
        for (int i = 0; i < 4; i++) { da[i] = Marshal.AllocHGlobal(N * 4); hd[i] = Marshal.AllocHGlobal(th); Entete e = new Entete(); e.Data = da[i]; e.Taille = N * 4; Marshal.StructureToPtr(e, hd[i], false); waveOutPrepareHeader(h, hd[i], th); }
        while (true) { for (int i = 0; i < 4; i++) if (neuf[i] || (Marshal.ReadInt32(hd[i], off) & 1) != 0) { neuf[i] = false; Remplir(b); Marshal.Copy(b, 0, da[i], N * 2); waveOutWrite(h, hd[i], th); } Thread.Sleep(4); }
    }
#endif
    public void Remplir(short[] b) {
        lock (verrou) for (int i = 0; i + 1 < b.Length; i += 2) {
            if (--reste <= 0) { Mesure(); reste = (int)(SR * (Air >= 0 ? tempo : .1)); } double s = 0, m = 0, cs = 0, cm = 0, sp = 0, cp = 0;
            for (int k = voix.Count - 1; k >= 0; k--) {
                Voix v = voix[k]; if (v.Son != null) { int q = (int)v.Ph; if (q + 1 >= v.Son.Length) { voix.RemoveAt(k); continue; } double u = v.Ph - q, x = (v.Son[q] + (v.Son[q + 1] - v.Son[q]) * u) * v.Vol; v.Ph += v.F; if (v.Mat) { sp += x; cp += x * v.Pan; } else { s += x; cs += x * v.Pan; } continue; } v.T += 1.0 / SR; if (v.T < 0) continue; double e = Math.Exp(-(v.Inv ? 5 / v.Dec - v.T : v.T) * v.Dec); if (v.Inv ? v.T > 5 / v.Dec : e < .003) { voix.RemoveAt(k); continue; } v.Ph += 2 * Math.PI * v.F / SR; double a = v.Ph, o, at = 400;
                switch (v.Timbre) { case 0: a += .12 * Math.Sin(v.T * 33) * Math.Min(1, v.T * 3); o = Math.Sin(a) + .22 * Math.Sin(2 * a) + .06 * Math.Sin(3 * a); at = 40; break; case 1: o = Math.Sin(a) + .5 * e * Math.Sin(2 * a) + .33 * e * e * Math.Sin(3 * a) + .2 * e * e * Math.Sin(4 * a); break; case 2: o = Math.Sin(a) + .45 * e * Math.Sin(2.76 * a) + .25 * e * e * Math.Sin(5.4 * a); break; case 3: o = Math.Sin(a) + .3 * Math.Sin(2.003 * a) + .3 * Math.Sin(.998 * a); at = 5; break; case 4: o = Math.Sin(a) + .3 * Math.Sin(2 * a) * e; at = 120; break; case 6: { double kf = Math.Min(.9, v.F / 7000); double h = Hasard(); v.Bas += (h - v.Bas) * kf; o = v.F > 5000 ? h - v.Bas : v.Bas * 1.6; at = 600; break; } default: v.Ph -= 2 * Math.PI * v.F / SR * (1 - Math.Exp(-v.T * 14)) * .6; o = Math.Sin(a); break; }
                o *= e * v.Vol * Math.Min(1, v.T * at); if (v.Mus) { m += o; cm += o * v.Pan; } else { s += o; cs += o * v.Pan; }
            }
            volMus += ((Sourdine ? .15 : Silence ? .10 : Accordage ? .35 : 1) - volMus) * .0002; double r = echo[ie], rd = echoD[ieD]; double sec = s + m * volMus, cote = cs + cm * volMus, am = Ambiance0(); echo[ie] = (sec - cote) * .26 + rd * .34; echoD[ieD] = (sec + cote) * .26 + r * .34; ie = (ie + 1) % echo.Length; ieD = (ieD + 1) % echoD.Length; volAcc += ((Accordage ? .07 * VolS / 8.0 : 0) - volAcc) * .0006; p1 += F1 / SR; p2 += F2 / SR; p1 -= Math.Floor(p1); p2 -= Math.Floor(p2); double acc = volAcc * (Math.Sin(2 * Math.PI * p1) + Math.Sin(2 * Math.PI * p2)); sec += sp; cote += cp; b[i] = (short)(Math.Tanh((sec - cote * .8 + r * .55 + acc + am) * 2.1) * 27000); b[i + 1] = (short)(Math.Tanh((sec + cote * .8 + rd * .55 + acc + am * .8 + fr2 * ambG * .15) * 2.1) * 27000);
        }
    }
    /// Fond sonore du lieu : vent, vagues, ruisseau, braises, grillons la nuit, oiseaux le jour.
    double averse; double Ambiance0() {
        string f = Fond; bool dehors = Air >= 0 && Air < 20 || Air == Concert; double but = !dehors || f == "" || Sourdine ? 0 : f == "cote" ? .10 : f == "riviere" || f == "marais" ? .05 : f == "neige" || f == "hauteurs" ? .10 : f == "muet" ? .02 : f == "volcan" ? .07 : f == "grotte" || f == "crypte" ? .035 : .045; ambG += (but * VolS / 8.0 - ambG) * .00004; ambT += 1.0 / SR; double h = Hasard(); fr1 += (h - fr1) * .02; fr2 += (fr1 - fr2) * .06; fr3 += (h - fr3) * .25;
        double houle = f == "cote" ? .25 + .75 * Math.Pow(.5 + .5 * Math.Sin(ambT * .75), 2) : f == "riviere" || f == "marais" ? .8 + .2 * Math.Sin(ambT * 5.3) * Math.Sin(ambT * 3.1) : .45 + .55 * Math.Sin(ambT * .31) * Math.Sin(ambT * .17 + 1); double o = (f == "cote" ? fr1 * 3 + fr3 * .12 : f == "riviere" || f == "marais" ? (fr3 - fr1) * .5 : f == "volcan" ? fr2 * 5 : fr2 * 4) * houle;
        if (f == "volcan" && Hasard() > .99985) fr3 += 2.2; if (ambT > prochainCri && ambG > .002) { double q = Hasard() * .5 + .5; prochainCri = ambT + 1.2 + q * 5; bool nuit = Nuit > .5f; double vol = .018 * VolS / 8.0; if (f == "prairie" || f == "foret" || f == "riviere" || f == "jardin" || f == "marais" || f == "cite") { if (nuit) for (int i = 0; i < 5; i++) Attarde(4100 + q * 500, 0, vol * .45, .05, i * .07, (float)Hasard()); else { double b = 1900 + q * 1500; float p = (float)Hasard(); int n = 2 + (int)(q * 4); for (int i = 0; i < n; i++) Attarde(b * (1 + .12 * Math.Sin(i * 2.1 + q * 9)), 0, vol, .10, i * .12, p); } } else if (f == "cote" && !nuit) { float p = (float)Hasard(); for (int i = 0; i < 3; i++) Attarde(1250 - i * 90, 0, vol * .8, .3, i * .28, p); } else if (f == "grotte" || f == "crypte") Attarde(900 + q * 900, 2, vol * 1.3, .4, 0, (float)Hasard()); }
        averse += ((Pluie && !Sourdine ? .055 * VolS / 8.0 : 0) - averse) * .00003; return o * ambG + (fr3 - fr1) * averse;
    }
    // Sous le verrou de Remplir, entre deux parcours des voix.
    void Attarde(double f, int t, double vol, double duree, double retard, float pan) { Voix v = new Voix(); v.F = f; v.Timbre = t; v.Vol = vol; v.Dec = 5 / duree; v.T = -retard; v.Pan = pan; voix.Add(v); }
}
