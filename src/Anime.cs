// Squelettes et animations : chaque os tourne autour de son pivot, entraîné par son père.
using System; using System.Collections.Generic;
public class Os { public string R; public int Pere; public V3 Pivot; public float K, Ph; }
public class Squelette { public const int Max = 24; public List<Os> Os = new List<Os>(); public string Genre = ""; public float Haut = 1;
    public int Aj(string role, int pere, V3 pivot, float k, float ph) { if (Os.Count >= Max) return pere < 0 ? 0 : pere; Os o = new Os(); o.R = role; o.Pere = pere; o.Pivot = pivot; o.K = k; o.Ph = ph; Os.Add(o); return Os.Count - 1; } }
public enum Geste { Aucun, Attaque, Chant, Touche, Chute, Parle, Lance, Joie, Ouvre, Secoue, Attente, Bond, Rafale, Tire }
public static class Anime {
    const float DP = 6.2831853f; static readonly float[] m = new float[Squelette.Max * 16];
    static float S(double x) { return (float)Math.Sin(x); }
    static float Li(float a, float b, float x) { float t = Math.Max(0, Math.Min(1, (x - a) / (b - a))); return t * t * (3 - 2 * t); }
    /// Monte de a à b puis redescend de c à d.
    static float Cl(float a, float b, float c, float d, float x) { return Li(a, b, x) * (1 - Li(c, d, x)); }
    static float Rebond(float x) { x = Math.Max(0, Math.Min(1, x)); return x < .6f ? x * x / .36f : 1 - .16f * S((x - .6f) / .4f * Math.PI) * (1 - x) * 2.2f; }
    static readonly float[] a = new float[16], b = new float[16];
    static void Mul(float[] x, int ox, float[] y, float[] r, int or) { for (int c = 0; c < 4; c++) for (int l = 0; l < 4; l++) { float s = 0; for (int k = 0; k < 4; k++) s += x[ox + k * 4 + l] * y[c * 4 + k]; r[or + c * 4 + l] = s; } }
    static void Local(V3 p, V3 rot, V3 tr, V3 e) {
        float cx = (float)Math.Cos(rot.X), sx = S(rot.X), cy = (float)Math.Cos(rot.Y), sy = S(rot.Y), cz = (float)Math.Cos(rot.Z), sz = S(rot.Z);
        // R = Ry * Rx * Rz
        float r00 = cy * cz + sy * sx * sz, r01 = -cy * sz + sy * sx * cz, r02 = sy * cx, r10 = cx * sz, r11 = cx * cz, r12 = -sx, r20 = -sy * cz + cy * sx * sz, r21 = sy * sz + cy * sx * cz, r22 = cy * cx;
        a[0] = r00 * e.X; a[1] = r10 * e.X; a[2] = r20 * e.X; a[3] = 0; a[4] = r01 * e.Y; a[5] = r11 * e.Y; a[6] = r21 * e.Y; a[7] = 0; a[8] = r02 * e.Z; a[9] = r12 * e.Z; a[10] = r22 * e.Z; a[11] = 0;
        a[12] = p.X + tr.X - (a[0] * p.X + a[4] * p.Y + a[8] * p.Z); a[13] = p.Y + tr.Y - (a[1] * p.X + a[5] * p.Y + a[9] * p.Z); a[14] = p.Z + tr.Z - (a[2] * p.X + a[6] * p.Y + a[10] * p.Z); a[15] = 1;
    }
    /// Matrices des os pour l'instant t. Marche : 0 arrêt, 1 marche, 1,35 course ; Cycle : foulées parcourues.
    public static float[] Poser(Objet o, float temps) {
        Squelette sq = o.M.Sq; float t = temps + o.Phase * 3.1f, w = o.Marche, c = o.Cycle * DP, g = o.Gt, course = Li(1.02f, 1.35f, w), pw = Math.Min(1, w); string ge = sq.Genre; bool pers = ge == "personne", vole = ge == "papillon" || ge == "poisson" || ge == "flottant", saute = ge == "goutte" || ge == "grenouille", reptile = ge == "serpent" || ge == "escargot";
        float att = 0, elan = 0, chant = 0, touche = 0, chute = 0, parle = 0, lance = 0, joie = 0; switch (o.G) { case Geste.Attaque: elan = Cl(0, .3f, .36f, .5f, g); att = Cl(.36f, .54f, .62f, 1, g); break; case Geste.Bond: elan = Cl(0, .16f, .20f, .32f, g); att = Cl(.52f, .64f, .72f, 1, g) - .7f * Cl(.24f, .36f, .42f, .56f, g); break; case Geste.Rafale: elan = Cl(0, .16f, .22f, .36f, g) + .6f * Cl(.58f, .66f, .68f, .76f, g); att = Cl(.36f, .42f, .43f, .49f, g) + Cl(.49f, .55f, .56f, .62f, g) + 1.2f * Cl(.68f, .78f, .82f, 1, g); break; case Geste.Tire: elan = Cl(0, .22f, .26f, .40f, g); att = .8f * Cl(.26f, .40f, .70f, 1, g); chant = .35f * Cl(.05f, .25f, .75f, 1, g); break; case Geste.Chant: chant = Cl(0, .35f, .75f, 1, g); break; case Geste.Touche: touche = g; break; case Geste.Chute: chute = g; break; case Geste.Parle: parle = 1; break; case Geste.Lance: elan = Cl(0, .35f, .4f, .55f, g); lance = Cl(.38f, .55f, .7f, 1, g); break; case Geste.Joie: joie = 1; break; }
        float souffle = S(t * 2.1), calme = 1 - pw; V3 rx = new V3(), tx = new V3(), ex = new V3(1, 1, 1);
        // --- corps entier
        ex.Y = 1 + .014f * souffle * calme; ex.X = ex.Z = 1 - .006f * souffle * calme; if (vole) { tx.Y = .06f * S(t * 2.2) + .03f; rx.Z = .05f * S(t * 1.3); rx.X = .14f * w; }
        else if (saute) { float h = Math.Max(0, S(c)); float sol = Math.Max(0, -S(c)); tx.Y = h * (ge == "goutte" ? .20f : .30f) * pw; ex.Y += (h * .16f - sol * .20f) * pw; ex.X -= (h * .07f - sol * .11f) * pw; ex.Z = ex.X; rx.X = -.22f * (float)Math.Cos(c) * pw * h; }
        else if (!reptile) { tx.Y = (pers ? .045f + .035f * course : .03f) * Math.Abs(S(c + .5)) * pw; rx.Z = (ge == "oiseau" ? .15f : ge == "golem" ? .11f : .045f) * S(c) * pw; rx.X = (pers ? .05f : .02f) * pw + (pers ? .17f : .07f) * course; if (ge == "quad" || ge == "cerf") rx.X += .055f * S(2 * c) * pw + .1f * S(c) * course; if (pers) rx.Y = .09f * S(c) * pw; else rx.Z += .018f * S(t * .9) * calme; }
        rx.X += -.24f * elan + .34f * att - .20f * chant - .30f * touche; tx.Y += -.07f * elan * sq.Haut; ex.Y *= 1 - .12f * elan + .08f * att + .05f * chant * (1 + .5f * S(t * 22)); ex.X *= 1 + .06f * elan; ex.Z *= 1 + .06f * elan + .1f * att; rx.Z += .16f * touche * S(t * 34); tx.X += .05f * touche * S(t * 41);
        if (pers) { rx.X *= .55f; rx.Y += .45f * elan - .5f * lance; }
        if (joie > 0) { float s = Math.Abs(S(t * 5.2)); tx.Y += .20f * s; ex.Y *= .94f + .1f * s; rx.Z += .06f * S(t * 5.2); } if (chute > 0) { float k = Rebond(chute); rx.Z += 1.42f * k; tx.Y += .16f * k * sq.Haut; tx.X += .3f * k * sq.Haut; }
        if (o.G == Geste.Secoue) { rx.Z = .42f * S(g * DP * 2) * Math.Max(0, 1 - g); rx.X = 0; ex = new V3(1, 1, 1); }
        // clignement, coups d'œil
        float u = (t * .27f + o.Phase * 1.7f) % 1; float oeil = u < .03f || u > .055f && u < .075f && o.Phase * 10 % 2 < 1 ? .08f : 1; if (chute > .25f || joie > 0 && u > .5f) oeil = .08f; if (touche > .25f || chant > .5f) oeil = .35f; float vue = calme * (S(t * .43 + S(t * .21) * 3) > .55 ? .45f * S(t * .37) : .12f * S(t * .5));
        for (int i = 0; i < sq.Os.Count; i++) {
            Os s = sq.Os[i]; V3 r = new V3(), d = new V3(), e = new V3(1, 1, 1); float k = s.K, f = c + s.Ph * DP;
            switch (s.R) {
                case "racine": r = rx; d = tx; e = ex; break;
                case "torse": r.Y = -.16f * S(c) * pw + .05f * S(t * .8) * calme; r.X = .02f * souffle * calme + .10f * elan - .12f * lance; r.Z = .02f * S(t * .8) * calme; break;
                case "tete": r.Y = o.Regard + vue * (o.Regard == 0 ? 1 : .2f) + (pers ? .07f * S(c) * pw : 0); r.X = -rx.X * .6f + .035f * S(t * 1.05 + 1) * calme + .06f * S(2 * c + 1) * pw * (pers ? .5f : 1) + parle * .06f * S(t * 5.1) - .32f * chant + .25f * elan - .22f * att; r.Z = -rx.Z * .5f + .05f * S(t * .61) * calme + parle * .05f * S(t * 2.3) + .2f * touche; break;
                case "cuisse": { float am = pers ? .62f + .38f * course : ge == "golem" ? .40f : ge == "oiseau" ? .62f : .50f + .25f * course; r.X = -am * S(f) * pw - .12f * elan + (k > 1 ? -.9f * chant * (ge == "quad" || ge == "cerf" ? 1 : 0) : 0) - .10f * course; if (joie > 0) r.X -= .25f * Math.Abs(S(t * 5.2)); r.Z = pers ? 0 : 0; break; }
                case "mollet": { float am = pers ? .85f + .75f * course : ge == "oiseau" ? .7f : .75f + .3f * course; r.X = am * Math.Max(0, (float)Math.Cos(f)) * pw + .10f * course + .24f * elan + (k > 1 ? 1.2f * chant : 0); if (joie > 0) r.X += .5f * Math.Abs(S(t * 5.2)); break; }
                case "bras": r.X = (.55f + .35f * course) * S(f) * pw + .03f * S(t * 1.1 + k) * calme - (k > 0 ? 0 : 0); r.Z = k * (.05f + .025f * souffle * calme + .10f * course + .06f * pw); if (parle > 0) { float q = Li(.1f, .7f, S(t * 1.7 + k * 1.1)); r.X -= .55f * q; r.Z += k * .18f * q; } if (k > 0) { r.X += .9f * elan * (pers ? 1.7f : .6f) - 2.1f * lance; } else r.X -= .3f * elan; r.X -= 1.0f * att; if (joie > 0) { r.X -= 2.6f; r.Z += k * .25f * S(t * 10); } r.X -= 1.1f * chant; r.Z += k * (.5f * chant + .7f * touche); break;
                case "avantbras": r.X = -(.22f + .85f * course) * pw - .12f - .25f * Math.Max(0, S(f)) * pw; if (parle > 0) r.X -= (.75f + .25f * S(t * 5 + k)) * Li(.1f, .7f, S(t * 1.7 + k * 1.1)); if (k > 0) r.X -= 1.3f * elan * (pers ? 1 : 0) - .1f * lance; r.X -= .4f * chant; break;
                case "pied": r.X = -.35f * Math.Max(0, (float)Math.Cos(f)) * pw; break;
                case "oeil": e.Y = oeil; break; case "bouche": e.Y = parle > 0 ? .5f + 1.1f * Math.Abs(S(t * 11) * S(t * 6.3)) : chant > 0 ? 1 + chant * 1.2f : touche > .2f ? 1.3f : .42f; e.X = parle > 0 ? .85f + .2f * S(t * 9) : 1; break;
                case "oreille": { float q = (t * .31f + k * .13f + o.Phase) % 1; float tic = q < .05f ? S(q / .05 * DP * 1.5) * .3f : 0; r.Z = -k * (.05f * S(t * 1.4) + tic - .22f * touche); r.X = -.22f * pw * (1 + course) - .08f * S(2 * c - .8) * pw - .4f * elan + .2f * chant; break; }
                case "queue": { r.Y = (.26f - .05f * k) * S(t * (1.9 + joie * 6) + c * .35 - k * .8) * (1 + joie); r.X = .10f * S(t * 1.6 - k * .7) - .12f * pw - .3f * chant; r.Z = .05f * S(t + c * .13 - k); break; }
                case "aile": { bool pap = ge == "papillon"; double v = pap ? t * 13 : vole ? t * 7 : t * (2.2 + 10 * joie) + c * 1.1; float am = pap ? .75f : .10f + .55f * pw + .4f * joie; am = Math.Max(am, chant * .8f); if (chant > 0) v = t * 16; r.Z = k * (am * S(v) + (pap ? .1f : 0) + .5f * chant + .3f * touche); r.Y = -k * .15f * S(v + 1) * (pap ? 1 : pw); break; }
                case "patte": r.Y = k * .38f * S(f) * pw; r.Z = k * (.32f * Math.Max(0, (float)Math.Cos(f)) * pw + .03f * S(t * 3 + s.Ph * 9) * calme); r.X = 0; if (chant > 0 && s.Ph < .01f) r.Z += k * .5f * chant; break;
                case "tentacule": { float v = t * 2.1f + s.Ph * DP; r.X = .24f * S(v) + .45f * w + .5f * chant * S(v * 4); r.Z = .22f * S(v * .83 + 1) + .3f * touche; break; }
                case "anneau": d.X = (.035f + .055f * pw) * S(t * 2 + c * .5 - k * 1.1) * (k > 3.5f ? .45f : 1); if (k > 3.5f) { d.Z = .14f * (k - 3.5f) * .4f * (att * 2.2f - elan) + .02f * S(t * 1.7); r.Y = .05f * S(t * 1.2 - k); } break;
                case "nageoire": r.Y = k == 0 ? (.34f + .3f * pw) * S(t * 4 + c * .4) : 0; r.Z = k * (.25f * S(t * 3.3) + .15f); break;
                case "souple": r.X = .035f * S(t * 1.5) + (.42f + .35f * course) * pw + .07f * S(2 * c) * pw; r.Z = .04f * S(t * 1.1) + .05f * S(c) * pw; if (joie > 0) r.X += .5f * Math.Abs(S(t * 5.2)); break;
                case "ballant": r.X = .06f * S(t * 2.4 + k) + .12f * S(2 * c + k) * pw; r.Z = .07f * S(t * 1.9 + k) + .1f * S(c) * pw + .35f * touche * S(t * 30); if (chant > 0) r.Z += .3f * S(t * 20) * chant; break;
                case "frappe": e.X = e.Y = e.Z = 1 + .05f * Math.Max(0, S(t * 2.1)) * calme + chant * .16f * Math.Abs(S(t * 18)); break;
                case "couvercle": r.X = -(o.G == Geste.Ouvre ? 1.9f * Li(0, 1, g) : 0); break;
                case "helice": r.Z = temps * .9f; break;
            }
            Local(s.Pivot, r, d, e); if (s.Pere < 0) Array.Copy(a, 0, m, i * 16, 16); else Mul(m, s.Pere * 16, a, m, i * 16);
        }
        for (int i = sq.Os.Count; i < Squelette.Max; i++) Array.Copy(m, 0, m, i * 16, 16); return m;
    }
}
