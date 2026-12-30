// Mise en scène des notes : au contact (charge, bond, tranche, rafale, étreinte) ou à distance (salve, rayon, pluie, onde au sol, tourbillon).
using System; using System.Collections.Generic; using System.Drawing;
public partial class Effets {
    /// Où se trouvent les deux corps à cet instant, course comprise.
    public V3 CorpsM, CorpsE; char st = 'p'; float D = .5f, avT, drT = 9; bool phys, drE; Color[] drC;
    float Av(float de, float a) { return Math.Max(0, Math.Min(1, (tirT - de) / (a - de))); }
    /// Un seul élément du type : goutte, flamme, feuille, pierre, cymbale, anneau, note, tourbillon, bille noire.
    void Grain(List<Objet> l, List<Lueur> g, Jeu j, V3 p, float k, int type, float rd, float t) {
        Color[] c = Pal[type]; switch (type) {
            case 0: Ob(l, j.MBoule, p, .19f * k, rd, c[1], .4f).Etire = V(1, 1, 1.5f); L1(g, p, .55f * k, .7f, c[0], 3, .5f, t * 3); break;
            case 1: L1(g, p, .75f * k, 1, c[0], 0, 0, 0); L1(g, p, 1.05f * k, .8f, c[1], 3, 0, t * 7); Ob(l, j.MBoule, p, .13f * k, 0, c[0], 1.6f); break;
            case 2: Ob(l, j.Feuille, p, .55f * k, t * 9, c[1], .15f).Etire = V(1, 1 + S(t * 13), 1); L1(g, p, .7f * k, .35f, c[1], 0, 0, 0); break;
            case 3: Ob(l, j.MRoche, p, .28f * k, t * 11, c[1], 0); break;
            case 4: Ob(l, j.MCible, p, .55f * k, t * 26, K(214, 226, 244), .35f).Etire = V(.55f, 1.25f, .55f); L1(g, p, .6f * k, .35f, c[0], 0, 0, 0); break;
            case 5: Ob(l, j.MAnneau, p, .38f * k, rd, c[1], .9f).Etire = V(1, 1, .6f); L1(g, p, .9f * k, .4f, c[1], 0, 0, 0); break;
            case 6: Ob(l, j.MNote, p, .50f * k, rd + S(t * 6) * .5f, c[1], .7f); L1(g, p, .8f * k, .5f, c[1], 0, 0, 0); break;
            case 7: for (int s = 0; s < 3; s++) { double w = t * 20 + s * 2.094; float q = .30f * k; Trait(g, p + V(C(w) * q, -.1f, S(w) * q), p + V(C(w + 1) * q, .1f, S(w + 1) * q), .09f, .8f, s == 0 ? c[0] : c[1]); } L1(g, p, .7f * k, .4f, c[1], 0, 0, 0); break;
            default: Ob(l, j.MBoule, p, .19f * k, 0, K(16, 12, 30), 0); L1(g, p, .75f * k, .9f, c[1], 1, 0, 0); break;
        }
    }
    /// Petite matière laissée derrière soi.
    void Semer(V3 p, V3 v, float k, int type) {
        Color[] c = Pal[type]; V3 q = p + V(B(), B(), B()) * (.18f * k); switch (type) {
            case 0: Aj(q, v + V(B(), 1.2f + A(), B()), 7, .3f, .5f, .11f * k, .04f, .85f, c[0], c[1], 5, .5f); break; case 1: Aj(q, v + V(B() * .5f, .7f + A(), B() * .5f), -1, 1, .4f, .5f * k, .08f, .8f, A() < .4f ? c[0] : c[1], c[2], 3, 0); break;
            case 2: Aj(q, v + V(B(), .8f + A(), B()), 3, 1, .7f, .15f * k, .07f, .9f, c[1], c[2], 5, .8f); break; case 3: Aj(q, v + V(B() * .5f, .7f, B() * .5f), 0, 1.4f, .6f, .28f * k, .9f * k, .5f, K(226, 206, 176), K(170, 146, 120), 3, .85f); break;
            case 4: Aj(q, v, 0, 0, .28f, .32f * k, .05f, .9f, Color.White, c[1], 2, 0); break; case 5: Aj(q, v, 0, 0, .45f, .25f * k, .8f * k, .5f, c[0], c[2], 1, 0); break; case 6: Aj(q, v + V(B(), B(), B()), 0, 1, .45f, .22f * k, .03f, .9f, c[0], c[1], 2, 0); break;
            case 7: { Etinc e = Aj(q, v + V(B() * 3, B() * 2, B() * 3), 0, 1, .35f, .05f, .02f, .8f, c[0], c[1], 4, 0); e.Long = .12f; break; } default: Aj(q, v + V(B(), B(), B()) * .3f, 0, .5f, .55f, .42f * k, .1f, .8f, c[2], c[2], 3, 1); break; }
    }
    void Gerbe(V3 p, int n, float k, int type) { for (int i = 0; i < n; i++) Semer(p, Bille(.1f) * (2.4f * k), k, type); }
    bool Passe(float x) { return avT < x && tirT >= x; }
    /// Un des coups d'une rafale : petite étoile et éclats.
    public void Coup(bool surEux, int type) { if (!pret) return; V3 o = (surEux ? pe : pm) + V(0, .9f, 0) + cote * (B() * .4f) + V(0, B() * .35f, 0) + (surEux ? dir * -.35f : dir * .35f); Aj(o, V(0, 0, 0), 0, 0, .20f, .7f, 1.7f, 1, Color.White, Pal[type][1], 2, 0); Gerbe(o, 5, .8f, type); }
    /// Choc des corps : étoile blanche, éclats en couronne, poussière aux pieds.
    void Contact(bool crit) {
        Color[] c = Pal[impType]; V3 pied = impE ? pe : pm, vers = impE ? dir : dir * -1, o = pied + V(0, .95f, 0) - vers * .45f; Aj(o, V(0, 0, 0), 0, 0, .22f, 1.3f * impK, 3.1f * impK, 1, Color.White, c[0], 2, 0);
        for (int i = 0; i < 12; i++) { double a = i * .5236 + B() * .2; V3 v = (cote * C(a) + V(0, S(a), 0)) * (7 * impK); Etinc e = Aj(o + v * .05f, v, 0, 3, .26f, .10f, .03f, 1, Color.White, c[1], 4, 0); e.Long = .10f; }
        int n = st == 'b' ? 22 : 9; for (int i = 0; i < n; i++) { double a = i * 6.2832 / n; Aj(pied + V(C(a) * .4f, .15f, S(a) * .4f), V(C(a), .15f, S(a)) * ((st == 'b' ? 4.6f : 2.4f) * impK), 0, 2.6f, .7f, .28f, 1.0f, .5f, K(226, 206, 176), K(170, 146, 120), 3, .85f); }
    }
    void MajStyle(float dt) {
        int ty = tirType; float k = tirK; V3 src = tirE ? pe : pm, but = tirE ? pm : pe, d = tirE ? dir * -1 : dir, corps = tirE ? CorpsE : CorpsM;
        if (phys && tirT > .16f && tirT < D + .05f) { Semer(corps + V(0, .6f, 0), d * -1.2f, .8f * k, ty); if (st != 'b') Aj(corps + V(B() * .3f, .1f, B() * .3f), d * -.8f + V(0, .4f, 0), 0, 1.4f, .5f, .18f, .6f, .35f, K(226, 206, 176), K(170, 146, 120), 3, .85f); }
        switch (st) {
            case 's': for (int i = 0; i < 6; i++) if (Passe(.10f + i * .05f + .36f)) Gerbe(but + V(0, .9f, 0), 4, .8f, ty); break;
            case 'r': if (tirT < .26f) { V3 o = src + V(0, 1, 0) + d * .8f, v = Bille(-.9f); Etinc e = Aj(o + v * 1.1f, v * -4.4f, 0, 0, .22f, .04f, .02f, .9f, Pal[ty][0], Pal[ty][1], 4, 0); e.Long = .08f; } else if (tirT < D + .1f) Semer(but + V(0, .95f, 0) - d * .4f, Bille(-.2f) * 2.2f - d * 1.5f, .8f * k, ty); break;
            case 'y': for (int i = 0; i < 14; i++) if (Passe(D - .30f + i * .0231f)) Gerbe(but + Lieu(i) + V(0, .15f, 0), 5, .9f * k, ty); break;
            case 'o': if (tirT > .10f && tirT < D) { float u = Av(.10f, D); Semer(V3.Mix(src, but, u) + cote * (B() * (.4f + .8f * u)) + V(0, .15f, 0), V(0, 1.1f, 0), .9f * k, ty); } break;
            case 'v': if (tirT > .12f && tirT < D + .1f) for (int i = 0; i < 2; i++) { double a = A() * 6.28; float q = 1.6f - .9f * Av(.1f, D); Semer(but + V(C(a) * q, .1f + A() * 1.8f, S(a) * q), V(-S(a), .3f, C(a)) * 3.2f, .7f * k, ty); } break;
        }
        drT += dt; if (drT < .45f) { V3 a = (drE ? CorpsE : CorpsM) + V(0, .9f, 0), b = (drE ? CorpsM : CorpsE) + V(0, .9f, 0); for (int i = 0; i < 2; i++) { V3 e = V(B(), B(), B()) * .45f; Aj(a + e, (b - a - e) * 2.4f + V(0, 1.1f, 0), 2.4f, 0, .42f, .24f, .10f, .95f, K(236, 255, 190), drC[1], i, 0); } }
        avT = tirT;
    }
    /// Point de chute du i-ème élément d'une pluie ; le dernier tombe au centre.
    V3 Lieu(int i) { if (i == 13) return V(0, 0, 0); double a = i * 2.4; float q = .40f + .075f * i; return V(C(a) * q, 0, S(a) * q); }
    void DessinerStyle(List<Objet> l, List<Lueur> g, float t, Jeu j) {
        if (tirT > D + .6f) return; int ty = tirType; float k = tirK; Color[] c = Pal[ty]; V3 a = tirE ? pe : pm, b = tirE ? pm : pe, d = tirE ? dir * -1 : dir, corps = tirE ? CorpsE : CorpsM; float rd = (float)Math.Atan2(d.X, d.Z), fin = 1 - Li(D + .06f, D + .32f, tirT);
        switch (st) {
            case 'c': case 'e': case 'm': case 't': case 'b': { float v = Li(.14f, .24f, tirT) * (1 - Li(D - .02f, D + .10f, tirT)); if (v > .01f) { V3 o = corps + V(0, .85f, 0), arr = st == 'b' ? V(0, 1.2f, 0) - d * .7f : d * -1.9f; for (int i = 0; i < 9; i++) { double w = i * .698; V3 q = o + cote * (C(w) * .75f) + V(0, S(w) * .65f, 0); Trait(g, q + arr * (.7f + .5f * S(i * 5.3)), q, .07f, v * .75f, i % 3 == 0 ? Color.White : c[1]); }
                    if (st == 'c') { L1(g, o + d * .9f, 1.9f * k, v * .7f, c[1], 0, 0, 0); for (int i = 0; i < 4; i++) { float q = .85f - i * .17f; V3 p0 = o + d * (.55f + i * .18f); for (int s = 0; s < 12; s++) { double x = s * .5236; Trait(g, p0 + cote * (C(x) * q) + V(0, S(x) * q, 0), p0 + cote * (C(x + .5236) * q) + V(0, S(x + .5236) * q, 0), .06f, v * .55f, i == 3 ? c[0] : c[1]); } } } }
                if (st == 't') { float x = (tirT - D + .08f) / .30f; if (x > 0 && x < 1) for (int n = 0; n < 3; n++) { float vu = Li(0, .45f, x - n * .08f), al = (1 - Li(.55f, 1, x)) * .95f; V3 o = b + V(0, .95f, 0) - d * .55f, p0 = new V3(); for (int s = 0; s <= 12; s++) { float w = s / 12f; if (w > vu) break; float z = (w - .5f) * 2; V3 q = o + cote * (z * 1.15f + (n - 1) * .22f) + V(0, z * 1.0f - (n - 1) * .30f + (1 - z * z) * .28f, 0); if (s > 0) { float ep = (1 - z * z) * .27f * k + .03f; Trait(g, p0, q, ep * 1.9f, al * .8f, c[1]); Trait(g, p0, q, ep * .8f, al, Color.White); } p0 = q; } } }
                if (st == 'e') { float x = Av(D - .10f, D + .30f); if (x > 0 && x < 1) for (int i = 0; i < 3; i++) Sol(g, b + V(0, .35f + i * .5f, 0), 1.35f - .65f * Li(0, .4f, x), (1 - Li(.6f, 1, x)) * .9f, i == 1 ? c[0] : c[1]); }
                break; }
            case 's': for (int i = 0; i < 6; i++) { float u = (tirT - .10f - i * .05f) / .36f; if (u <= 0 || u >= 1) continue; double w = i * 1.0472 + .5; float ou = S(u * 3.14) * 1.15f; V3 p = V3.Mix(a + V(0, 1, 0) + d * .5f, b + V(0, .9f, 0), u * (.55f + .45f * u)) + cote * (C(w) * ou) + V(0, S(w) * ou * .75f + ou * .35f, 0); Grain(l, g, j, p, .95f * k, ty, rd, t + i); } break;
            case 'r': { V3 o = a + V(0, 1, 0) + d * .8f, z = b + V(0, .95f, 0); float ch = Li(.02f, .26f, tirT); L1(g, o, (.4f + 1.1f * ch) * k, ch * fin, c[1], 0, 0, 0); L1(g, o, (.2f + .55f * ch) * k, ch * fin, Color.White, 0, 0, 0); if (tirT < .24f) break; V3 q = V3.Mix(o, z, Li(.24f, .38f, tirT)); float ep = k * fin * (.72f + .10f * S(t * 60) + .55f * Li(D - .14f, D, tirT)); Trait(g, o, q, .62f * ep, .55f * fin, c[2]); Trait(g, o, q, .42f * ep, .8f * fin, c[1]); Trait(g, o, q, .17f * ep, fin, Color.White); for (int h = 0; h < 2; h++) { V3 p0 = o; for (int s = 1; s <= 22; s++) { float w = s / 22f; double x = w * 17 - t * 26 + h * 3.1416; V3 p = V3.Mix(o, q, w) + (cote * C(x) + V(0, S(x), 0)) * (.40f * ep); Trait(g, p0, p, .055f, .8f * fin, h == 0 ? c[0] : c[1]); p0 = p; } } for (int i = 0; i < 3; i++) { float w = (t * 2.6f + i / 3f) % 1; if (fin > .5f) Grain(l, g, j, V3.Mix(o, q, w), .55f * k, ty, rd, t + i); } L1(g, q, 1.7f * ep, .9f * fin, c[0], 0, 0, 0); break; }
            case 'y': Sol(g, b + V(0, .09f, 0), 1.25f * Li(0, .25f, tirT), .75f * fin, c[1]); Sol(g, b + V(0, .09f, 0), .8f * Li(.05f, .3f, tirT), .45f * fin, c[0]); L1(g, b + V(0, 4.1f, 0), 3.4f, .5f * Li(0, .2f, tirT) * fin, c[2], 3, .4f, t); for (int i = 0; i < 14; i++) { float u = (tirT - (D - .30f + i * .0231f) + .34f) / .34f; if (u <= 0 || u >= 1) continue; V3 p = b + Lieu(i) + V(0, .2f + 3.6f * (1 - u * u), 0) - d * (.9f * (1 - u)); Grain(l, g, j, p, (i == 13 ? 2.3f : 1.45f) * k, ty, rd, t + i); Trait(g, p + V(0, 1.2f, 0) - d * .26f, p, .13f, .7f, c[1]); } break;
            case 'o': { float u = (tirT - .10f) / (D - .10f); if (u <= 0) break; for (int n = 1; n <= 8; n++) { float w = n / 8f, x = (u - w * .92f) / .42f; if (x <= 0 || x >= 1) continue; float h = S(Math.Sqrt(x) * 3.14) * (.55f + .55f * w) * k, la = .25f + .75f * w; int m = 2 + n / 3; for (int i = 0; i < m; i++) { float z = m == 1 ? 0 : (i / (m - 1f) - .5f) * 2; V3 p = V3.Mix(a, b, w) + cote * (z * la) - d * (z * z * .3f); Pic(l, g, j, p, h, ty, rd, t + n * 1.7f + i); } } if (u < 1) for (int i = 0; i < 2; i++) Sol(g, V3.Mix(a, b, Math.Max(0, u - i * .12f)) + V(0, .10f, 0), (.45f + .7f * u) * k, .75f - i * .3f, c[i]); break; }
            case 'v': { float u = Li(.08f, D, tirT), v = Li(.06f, .22f, tirT) * fin; if (v < .02f) break; float ra = 1.75f - .95f * u; for (int i = 0; i < 9; i++) { float h = i / 8f, q = ra * (.55f + .6f * h) * (.8f + .2f * k); double w = t * 13 + i * .7; V3 ce = b + V(S(t * 7 + h * 3) * .10f, .1f + h * 2.1f, 0); for (int s = 0; s < 3; s++) { V3 p0 = new V3(); for (int n = 0; n <= 4; n++) { double x = w + s * 2.094 + n * .3; V3 p = ce + V(C(x) * q, n * .015f, S(x) * q); if (n > 0) Trait(g, p0, p, .13f, v * (.30f + .15f * n), s == 0 ? c[0] : c[1]); p0 = p; } } } for (int i = 0; i < 6; i++) { double w = t * 9 + i * 1.0472; float h = (t * .9f + i / 6f) % 1; Grain(l, g, j, b + V(C(w) * ra, .2f + h * 1.8f, S(w) * ra), .7f * k * v, ty, (float)-w, t + i); } L1(g, b + V(0, .9f, 0), 3.2f, v * .4f, c[1], 0, 0, 0); break; }
        }
    }
    /// Ce qui jaillit du sol sur le passage d'une onde.
    void Pic(List<Objet> l, List<Lueur> g, Jeu j, V3 p, float h, int type, float rd, float t) {
        if (h < .03f) return; Color[] c = Pal[type]; V3 m = p + V(0, h * .5f, 0); switch (type) {
            case 0: Ob(l, j.MBoule, m, .22f, rd, c[1], .25f).Etire = V(1, h * 2.8f, 1); L1(g, p + V(0, h, 0), .5f, .75f, c[0], 3, .5f, t * 3); break; case 1: for (int i = 0; i < 3; i++) L1(g, p + V(0, h * (.25f + i * .4f), 0), (.95f - i * .24f), .75f, i == 0 ? c[2] : i == 1 ? c[1] : c[0], 3, 0, t * 5 + i); break;
            case 2: Ob(l, j.MBoule, m, .13f, rd, c[2], .05f).Etire = V(1, h * 5, 1); Ob(l, j.Feuille, p + V(0, h, 0), .5f, t * 2, c[1], .1f); break; case 3: Ob(l, j.MRoche, m - V(0, .1f, 0), .30f, t * 5, c[1], 0).Etire = V(1, Math.Max(.5f, h * 2.2f), 1); break;
            case 4: Ob(l, j.MCible, m, .5f, t * 5, K(214, 226, 244), .3f).Etire = V(.5f, h * 2.4f, .5f); L1(g, p + V(0, h, 0), .45f, .6f, Color.White, 2, 0, t); break; case 5: for (int i = 0; i < 2; i++) Sol(g, p + V(0, .1f + h * (.4f + i * .5f), 0), .38f + .1f * i, .7f, c[i]); break;
            case 6: for (int i = -1; i <= 1; i++) Trait(g, p + cote * (i * .13f), p + cote * (i * .13f + S(t * 50) * .04f) + V(0, h * 1.5f, 0), .07f, .85f, i == 0 ? c[0] : c[1]); break; case 7: for (int i = 0; i < 5; i++) { double w = t * 16 + i; float q = .12f + .07f * i, y = h * i * .35f; Trait(g, p + V(C(w) * q, y, S(w) * q), p + V(C(w + 1.4) * q, y, S(w + 1.4) * q), .08f, .75f, i % 2 == 0 ? c[0] : c[1]); } break;
            default: Ob(l, j.MBoule, m, .17f, 0, K(16, 12, 30), 0).Etire = V(1, h * 3.6f, 1); L1(g, p + V(0, h, 0), .6f, .7f, c[1], 1, 0, 0); break; }
    }
}
