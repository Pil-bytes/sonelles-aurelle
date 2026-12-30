// Espèces, notes (attaques), types, Sonelles.
using System; using System.Collections.Generic; using System.Drawing; using System.Globalization; using System.IO; using System.Text;

public class Espece { public int Num, T1, T2 = -1, Evo, Stade; public string Nom, Corps, Traits, Profil, Texte; public Color C1, C2, C3; public float Rarete; /* Souffle, Attaque, Défense, Vitesse, Attaque spéciale, Défense spéciale */ public int[] Base = new int[6]; public float Penchant; /* de -1, au contact, à 1, à distance */ public int Origine; /* absente du carnet */ public bool Cache; }
public class Note { public int Id, Type, Puiss, PP, Prec = 100; public string Nom, Effet; public float Tempo;
    /// Mise en scène. Au contact : c charge, b bond, t tranche, m rafale de coups, e étreinte. À distance : p projectile, s salve, r rayon, y pluie, o onde au sol, v tourbillon. a : aura de soutien.
    public char Style = 'c'; public bool Physique { get { return Puiss > 0 && "cbtme".IndexOf(Style) >= 0; } } public string Genre { get { return Puiss == 0 ? "soutien" : Physique ? "physique" : "spéciale"; } }
    /// « physique 62 ×2 », ou « soutien ».
    public string ForceT { get { return Puiss == 0 ? "soutien" : Genre + " " + Puiss + (Effet == "double" ? " ×2" : ""); } }
    /// Instant où la note touche, depuis le départ du geste.
    public float Duree { get { switch (Style) { case 'c': return .52f; case 'b': return .64f; case 't': return .52f; case 'm': return .78f; case 'e': return .56f; case 's': return .72f; case 'r': return .66f; case 'y': return .74f; case 'o': return .64f; case 'v': return .76f; case 'a': return .46f; default: return .50f; } } }
    public string PrecT { get { return Prec > 100 ? "sûr" : Prec + " %"; } }
    /// Puissance attendue par coup joué, précision et contrecoup compris.
    public float Force { get { return Puiss * (Effet == "double" ? 2 : 1) * Math.Min(100, Prec) / 100f * (Effet == "recul" ? .85f : Effet == "vol" ? 1.15f : 1); } } }

public static class Bestiaire {
    public static readonly string[] Types = { "Onde", "Braise", "Sève", "Frappe", "Métal", "Écho", "Corde", "Vent", "Silence" };
    public static readonly Color[] CT = { Color.FromArgb(52, 112, 168), Color.FromArgb(196, 78, 40), Color.FromArgb(74, 124, 56), Color.FromArgb(150, 92, 52), Color.FromArgb(92, 108, 128), Color.FromArgb(112, 80, 158), Color.FromArgb(172, 62, 88), Color.FromArgb(30, 128, 122), Color.FromArgb(52, 48, 72) };
    public static List<Espece> L = new List<Espece>(); /* créatures du carnet ; les secrètes viennent après */ public static int N; public static List<Note> Notes = new List<Note>();
    /// Chaque type domine le suivant et le troisième après lui ; le Silence n'est ni fort ni faible.
    public static float Effet1(int a, int d) { if (a > 7 || d > 7 || d < 0) return 1; int k = (d - a + 8) % 8; return k == 1 || k == 3 ? 1.5f : k == 7 || k == 5 ? .66f : 1; }
    public static float Effet(int a, Espece e) { return Effet1(a, e.T1) * Effet1(a, e.T2); }
    static readonly string[] NomsNotes = { // par type : 6 notes de puissance croissante, les 2e et 4e avec un effet
        "Clapotis Ricochet Houle Berceuse·marine Déferlante Grand·large", "Étincelle Crépitement Flambée Danse·des·braises Brasier Éruption", "Bruissement Vrille Ronce Rosée Futaie Chant·des·racines", "Tape Roulement Coup·de·semelle Marche·forcée Fracas Tremblement", "Tintement Limaille Volée Acier·trempé Carillonnade Bourdon", "Murmure Ritournelle Réverbération Mémoire Chœur·absent Onze·secondes", "Pincement Trémolo Arpège Accordage Cadence Rhapsodie", "Souffle Courant·d'air Rafale Respiration Bourrasque Ouragan", "Pause Sourdine Demi-soupir Étouffement Point·d'orgue Grand·silence" };
    static readonly string[] Eff2 = { "lent", "brule", "ronce", "etourdi", "perce", "trouble", "trouble", "lent", "etourdi" }, Eff4 = { "soin", "force", "soin", "force", "garde", "garde", "force", "soin", "garde" };
    // Deux notes de plus par type, avec un effet qui change la façon de jouer : nom, puissance, PP, précision, effet.
    static readonly string[] Rares = { "Ressac,54,12,95,vol", "Raz-de-marée,122,5,82,recul", "Feu de joie,56,12,95,elan", "Embrasement,122,5,82,recul", "Racine avide,54,12,95,vol", "Floraison,0,8,100,purge", "Doublé,34,14,95,double", "Coup de bélier,122,5,82,recul", "Contrecoup,34,14,95,double", "Poids du bronze,70,10,92,casse", "Voix voilée,54,12,95,casse", "Résonance,66,12,999,sur", "Double corde,34,14,95,double", "Grand écart,122,5,82,recul", "Contre-chant,66,12,999,sur", "Brise légère,0,8,100,purge", "Aspiration,54,12,95,vol", "Vide,122,5,82,recul" };
    // Mise en scène de chaque note (voir Note.Style) : les six notes d'un type, puis ses deux rares.
    static readonly string[] Styles = { "pboacvey", "psracybc", "stoabvea", "cpbatomc", "ptsaybmc", "pvoatres", "tpsamvmb", "pcsatvra", "cpraover" };
    /// Vingt-cinq natures : la ligne donne la stat favorisée (+10 %), la colonne la stat délaissée (-10 %) ; la diagonale ne change rien.
    public static readonly string[] Natures = { "franche", "martelée", "rustique", "fonceuse", "pesante", "feutrée", "égale", "terrienne", "têtue", "solennelle", "rêveuse", "lyrique", "simple", "exaltée", "contemplative", "paisible", "attentive", "gardienne", "mesurée", "patiente", "légère", "haletante", "espiègle", "distraite", "juste" };
    /// Place dans Base de chaque stat touchée par les natures, et son nom.
    public static readonly int[] StatN = { 1, 2, 4, 5, 3 }; public static readonly string[] StatNom = { "Attaque", "Défense", "Att. spé.", "Déf. spé.", "Vitesse" };
    public static string DescNature(int n) { return n / 5 == n % 5 ? "sans préférence" : "+ " + StatNom[n / 5] + ", − " + StatNom[n % 5]; }
    static readonly int[] Pui = { 38, 46, 62, 0, 82, 106 }, PPs = { 30, 20, 16, 10, 10, 6 }, Pre = { 100, 95, 95, 100, 88, 78 };
    /// Jouée quand il ne reste aucun PP : faible, sans type, et fatigante.
    public static readonly Note Secours = new Note { Id = -1, Type = 8, Puiss = 30, PP = 1, Prec = 100, Nom = "Dernier souffle", Effet = "", Tempo = .95f };
    public static string DescEffet(string e) { switch (e) { case "lent": return "ralentit"; case "brule": case "ronce": return "blesse chaque tour"; case "etourdi": return "fait sauter un tour"; case "perce": return "baisse la défense"; case "trouble": return "affaiblit les notes"; case "soin": return "soigne"; case "force": return "augmente l'attaque"; case "garde": return "augmente la défense"; case "vol": return "rend la moitié des dégâts"; case "recul": return "blesse aussi qui la joue"; case "double": return "frappe deux fois"; case "elan": return "donne du rythme"; case "casse": return "baisse l'attaque"; case "sur": return "ne rate jamais"; case "purge": return "guérit et dissipe"; default: return ""; } }

    public static void Charger(string f) {
        L.Clear(); Notes.Clear(); for (int t = 0; t < 9; t++) { string[] n = NomsNotes[t].Split(' '); for (int i = 0; i < 6; i++) { Note o = new Note(); o.Id = t * 6 + i; o.Type = t; o.Nom = n[i].Replace('·', ' '); o.Puiss = Pui[i]; o.PP = PPs[i]; o.Prec = Pre[i]; o.Effet = i == 1 ? Eff2[t] : i == 3 ? Eff4[t] : ""; o.Tempo = i == 5 ? 1.35f : i == 4 ? 1.15f : i == 0 ? .8f : .95f; o.Style = Styles[t][i]; Notes.Add(o); } }
        for (int i = 0; i < Rares.Length; i++) { string[] n = Rares[i].Split(','); Note o = new Note(); o.Id = 54 + i; o.Type = i / 2; o.Nom = n[0]; o.Puiss = int.Parse(n[1]); o.PP = int.Parse(n[2]); o.Prec = int.Parse(n[3]); o.Effet = n[4]; o.Tempo = o.Effet == "recul" ? 1.4f : o.Effet == "double" ? 1.1f : .95f; o.Style = Styles[i / 2][6 + i % 2]; Notes.Add(o); }
        int ln = 0; foreach (string brut in File.ReadAllLines(f, Encoding.UTF8)) {
            ln++; string s = brut.Trim(); if (s == "" || s[0] == '#') continue; string[] c = s.Split('|'); try {
                Espece e = new Espece(); e.Num = L.Count; e.Nom = c[0]; string[] t = c[1].Split('/'); e.T1 = Array.IndexOf(Types, t[0]); e.T2 = t.Length > 1 ? Array.IndexOf(Types, t[1]) : -1; if (e.T1 < 0 || t.Length > 1 && e.T2 < 0) throw new Exception("type inconnu " + c[1]);
                e.Corps = c[2]; string[] k = c[3].Split(' '); e.C1 = ColorTranslator.FromHtml("#" + k[0]); e.C2 = ColorTranslator.FromHtml("#" + k[1]); e.C3 = ColorTranslator.FromHtml("#" + k[2]); e.Traits = c[4]; e.Profil = c[5]; e.Evo = int.Parse(c[6]); e.Rarete = float.Parse(c[7], CultureInfo.InvariantCulture); if (e.Rarete >= 2) { e.Cache = true; e.Rarete = 1; } e.Texte = c[8]; L.Add(e);
            } catch (Exception x) { throw new Exception("creatures.txt, ligne " + ln + " : " + x.Message); }
        }
        if (L.Count < 10) throw new Exception("creatures.txt : trop peu de créatures"); L[L.Count - 1].Evo = 0; N = L.FindAll(delegate(Espece e) { return !e.Cache; }).Count; for (int i = N; i < L.Count; i++) if (!L[i].Cache) throw new Exception("creatures.txt : les créatures secrètes (rareté 2) vont à la fin");
        for (int i = 0; i < L.Count; i++) { Espece e = L[i]; bool suite = i > 0 && L[i - 1].Evo > 0; e.Stade = suite ? L[i - 1].Stade + 1 : 0; e.Origine = suite ? L[i - 1].Origine : i; }
        foreach (Espece e in L) { // le total dépend du stade, de l'existence d'une évolution et de la rareté ; le profil le répartit
            float tot = e.Evo > 0 ? 210 + e.Stade * 65 : e.Stade > 0 ? 335 + e.Stade * 18 : 350; tot += e.Rarete * 40; float[] p = e.Profil == "fo" ? new float[] { .24f, .32f, .21f, .23f } : e.Profil == "ra" ? new float[] { .22f, .25f, .2f, .33f } : e.Profil == "so" ? new float[] { .27f, .23f, .33f, .17f } : e.Profil == "vi" ? new float[] { .34f, .22f, .25f, .19f } : new float[] { .26f, .25f, .24f, .25f }; for (int i = 0; i < 4; i++) e.Base[i] = (int)(tot * p[i]);
            // le type et le corps de la première forme disent si la lignée joue au contact ou à distance
            Espece q = L[e.Origine]; float k = TypeP[q.T1] * .75f + (q.T2 >= 0 ? TypeP[q.T2] * .35f : 0); switch (q.Corps) { case "quad": case "tortue": k -= .3f; break; case "golem": k -= .5f; break; case "bipede": case "cerf": case "araignee": case "insecte": case "serpent": k -= .15f; break; case "papillon": case "flottant": k += .5f; break; case "goutte": case "poisson": case "arbre": k += .25f; break; } if (q.Profil == "fo") k -= .15f; k += (e.Origine * 37 % 11 - 5) * .06f; e.Penchant = k = Math.Max(-1, Math.Min(1, k));
            float s = (k < 0 ? -1 : 1) * (.08f + .16f * Math.Abs(k)), h = (e.Origine * 53 % 13 - 6) * .02f + (q.Corps == "golem" || q.Corps == "tortue" || q.Corps == "escargot" ? -.08f : q.Corps == "papillon" || q.Corps == "flottant" ? .08f : 0);
            e.Base[1] = (int)(tot * p[1] * (1 - s)); e.Base[4] = (int)(tot * p[1] * (1 + s)); e.Base[2] = (int)(tot * p[2] * (1 - h)); e.Base[5] = (int)(tot * p[2] * (1 + h)); }
    }
    static readonly float[] TypeP = { .5f, .2f, -.3f, -1, -.5f, 1, 0, .4f, .3f };
    /// Notes apprises : (niveau, identifiant)
    public static List<int[]> Appris(Espece e) {
        List<int[]> l = new List<int[]>(); int a = e.T1, b = e.T2 >= 0 ? e.T2 : (e.T1 + 2 + e.Origine % 3) % 8; int[] nv = { 1, 6, 11, 18, 27, 39 }, nb = { 4, 14, 22, 24, 34, 46 };
        for (int i = 0; i < 6; i++) { l.Add(new int[] { nv[i], a * 6 + i }); if (e.T2 >= 0 || i == 0 || i == 2) l.Add(new int[] { nb[i], b * 6 + i }); } l.Add(new int[] { 15, 54 + a * 2 }); l.Add(new int[] { 33, 55 + a * 2 }); if (e.T2 >= 0) l.Add(new int[] { 30, 54 + b * 2 }); l.Sort(delegate(int[] x, int[] y) { return x[0].CompareTo(y[0]); }); return l;
    }
}

public class Sonelle {
    public int Sp, Niv, Xp, Pv; public List<int> Notes = new List<int>(), Pp = new List<int>(); public string Surnom = ""; /* timbre rare : couleurs différentes */ public bool Rare; /* prête à évoluer, notes en attente de choix */ public bool Mue; public readonly List<int> Attente = new List<int>(); public int Forme { get { return Sp + (Rare ? 1000 : Inv ? 2000 : 0); } }
    /// Voix : hauteur de 0 (grave) à 99 (aiguë), plus 100 pour l'oreille absolue, 200 pour celle qui chante à l'envers.
    public int Voix = 50; public int Don { get { return Voix / 100; } } /* couleurs inversées, rencontrée sur la cassette */ public bool Inv; /* note laissée en perdant sa voix, -1 une fois transmise */ public int Legs = -1; /* notes reçues d'une autre */ public readonly List<int> Herit = new List<int>();
    public static int TirerVoix(Random r) { int v = r.Next(100), d = r.Next(120); return v + (d == 0 ? 100 : d == 1 ? 200 : 0); }
    public string VoixNom { get { int v = Voix % 100; return (v < 10 ? "très grave" : v < 35 ? "grave" : v < 65 ? "posée" : v < 90 ? "claire" : "très aiguë") + (Don == 1 ? ", oreille absolue" : Don == 2 ? ", chante à l'envers" : ""); } }
    /// Reçoit une note qui n'est pas la sienne ; elle la joue tout de suite s'il reste de la place.
    public void Heriter(int id) { if (!Herit.Contains(id)) Herit.Add(id); if (!Notes.Contains(id) && Notes.Count < 4) { Notes.Add(id); Pp.Add(Bestiaire.Notes[id].PP); } }
    // État de combat
    public string Etat = ""; public int TourEtat; public float ModA = 1, ModD = 1;
    /// Nature, de 0 à 24 (Bestiaire.Natures). Alea est semé par le jeu : les essais restent rejouables.
    public int Nature; public static Random Alea = new Random();
    /// Nature d'une Sonelle venue d'une ancienne sauvegarde : toujours la même pour les mêmes valeurs.
    public void NatureStable() { int h = 17; h = h * 31 + E.Origine; h = h * 31 + Niv; h = h * 31 + Xp; foreach (int n in Notes) h = h * 31 + n; Nature = (h & 0x7fffffff) % 25; } public void VoixStable() { int h = E.Origine * 7919 + Nature * 31 + Notes.Count * 17; foreach (int n in Notes) h = h * 31 + n; Voix = (h & 0x7fffffff) % 100; }
    public Sonelle() { }
    public Sonelle(int sp, int niv) { Sp = sp; Niv = niv; Nature = Alea.Next(25); Voix = TirerVoix(Alea); foreach (int[] n in Bestiaire.Appris(E)) if (n[0] <= niv) Apprendre(n[1]); Pv = Max; }
    public Espece E { get { return Bestiaire.L[Sp]; } } public string Nom { get { return Surnom != "" ? Surnom : E.Nom; } } public bool Ko { get { return Pv <= 0; } }
    public int Max { get { return 12 + Niv + E.Base[0] * Niv * 2 / 100; } } int St(int i) { int v = 5 + E.Base[i] * Niv * 2 / 100, a = Bestiaire.StatN[Nature / 5], b = Bestiaire.StatN[Nature % 5]; return a == b ? v : i == a ? (int)Math.Ceiling(v * 1.1f) : i == b ? (int)(v * .9f) : v; }
    public int Att { get { return St(1); } } public int Def { get { return St(2); } } public int Vit { get { return St(3); } } public int AttS { get { return St(4); } } public int DefS { get { return St(5); } }
    /// La stat qui sert à jouer cette note, et celle qui l'encaisse.
    public int AttDe(Note n) { return n.Physique ? Att : AttS; } public int DefDe(Note n) { return n.Physique ? Def : DefS; }
    /// Ce que vaut sa stat pour cette note, comparée à sa moyenne.
    public float Aise(Note n) { return n.Puiss == 0 ? 1 : 2f * AttDe(n) / (Att + AttS); }
    public static int Total(int n) { return (int)(n * n * n * .8f); } public int Besoin { get { return Total(Niv + 1) - Total(Niv); } }
    public void RendrePp() { Pp.Clear(); foreach (int n in Notes) Pp.Add(Bestiaire.Notes[n].PP); }
    /// Part des PP restants, de 0 à 1.
    public float PartPp { get { int a = 0, b = 0; for (int i = 0; i < Notes.Count; i++) { a += Pp[i]; b += Bestiaire.Notes[Notes[i]].PP; } return b == 0 ? 1 : a / (float)b; } }
    /// Garde quatre notes : la moins utile cède sa place.
    public int Apprendre(int id) {
        if (Notes.Contains(id)) return -1; if (Notes.Count < 4) { Notes.Add(id); Pp.Add(Bestiaire.Notes[id].PP); return -1; }
        List<int> t = new List<int>(Notes); t.Add(id); int pire = -1; float pv = 9e9f; foreach (int k in t) { Note n = Bestiaire.Notes[k]; float v = n.Puiss == 0 ? n.Effet == "purge" ? 48 : 60 : n.Force * Aise(n) + (n.Effet != "" ? 12 : 0) + (n.Type == E.T1 || n.Type == E.T2 ? 18 : 0); foreach (int q in t) if (q != k && Bestiaire.Notes[q].Type == n.Type && Bestiaire.Notes[q].Puiss > n.Puiss && n.Puiss > 0) v -= 30; if (n.Puiss == 0) foreach (int q in t) if (q != k && Bestiaire.Notes[q].Puiss == 0) v -= q < k ? 30 : 0; if (v < pv) { pv = v; pire = k; } }
        if (pire == id) return id; int ou = Notes.IndexOf(pire); Notes[ou] = id; Pp[ou] = Bestiaire.Notes[id].PP; return pire;
    }
    /// Toutes les notes que cette Sonelle peut jouer à son niveau (menu Équipe).
    public List<int> Connues() { List<int> l = new List<int>(Notes); foreach (int[] n in Bestiaire.Appris(E)) if (n[0] <= Niv && !l.Contains(n[1])) l.Add(n[1]); foreach (int n in Herit) if (!l.Contains(n)) l.Add(n); l.Sort(delegate(int a, int b) { Note x = Bestiaire.Notes[a], y = Bestiaire.Notes[b]; return x.Type != y.Type ? x.Type.CompareTo(y.Type) : x.Puiss != y.Puiss ? x.Puiss.CompareTo(y.Puiss) : a.CompareTo(b); }); return l; }
    /// Prend ou laisse une note ; la nouvelle garde la même fatigue que les autres.
    public bool Basculer(int id) { int i = Notes.IndexOf(id); if (i >= 0) { if (Notes.Count < 2) return false; Notes.RemoveAt(i); Pp.RemoveAt(i); return true; } if (Notes.Count >= 4) return false; float k = PartPp; Notes.Add(id); Pp.Add((int)(Bestiaire.Notes[id].PP * k)); return true; }
    public string Muer() { string v = Nom; float k = Pv / (float)Max; Mue = false; Sp++; Pv = Ko ? 0 : Math.Max(1, (int)(k * Max)); foreach (int[] n in Bestiaire.Appris(E)) if (n[0] <= Niv && n[0] >= Niv - 6 && Notes.Count < 4) Apprendre(n[1]); return v; }
    /// demander : les notes qui en chasseraient une autre attendent le choix du joueur.
    public List<string> Gagner(int xp, bool demander) {
        List<string> m = new List<string>(); if (Niv >= 70) return m; Xp += xp;
        while (Niv < 70 && Xp >= Besoin) {
            Xp -= Besoin; int a = Max; Niv++; if (!Ko) Pv += Max - a; m.Add(Nom + " passe au niveau " + Niv + " !");
            foreach (int[] n in Bestiaire.Appris(E)) if (n[0] == Niv && !Notes.Contains(n[1])) { if (demander && Notes.Count >= 4) { Attente.Add(n[1]); continue; } int r = Apprendre(n[1]); if (r != n[1]) m.Add(Nom + " apprend « " + Bestiaire.Notes[n[1]].Nom + " »" + (r >= 0 ? " et laisse « " + Bestiaire.Notes[r].Nom + " »." : ".")); }
            if (E.Evo > 0 && Niv >= E.Evo) Mue = true;
        }
        return m;
    }
}
