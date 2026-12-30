// Tout ce qui se vend, se trouve et s'utilise.
using System; using System.Collections.Generic; using System.Drawing; using System.Drawing.Drawing2D;
public class Article { public string Id, Nom, Desc; public int Prix, Rayon, Voix; public bool Unique; }
public static class Objets {
    public static readonly string[] Rayons = { "Grelots", "Soins", "Combat", "Route", "Tenues" }; public static readonly List<Article> L = new List<Article>();
    static void A(string id, string nom, int rayon, int prix, int voix, bool unique, string desc) { Article a = new Article(); a.Id = id; a.Nom = nom; a.Rayon = rayon; a.Prix = prix; a.Voix = voix; a.Unique = unique; a.Desc = desc; L.Add(a); }
    static Objets() {
        A("grelot", "Grelot de cuivre", 0, 30, 0, false, "Pour s'accorder à une Sonelle sauvage. Il sonne juste, sans plus.");
        A("grelot2", "Grelot d'argent", 0, 110, 1, false, "Un son plus clair : l'accord vient plus vite et pardonne mieux.");
        A("grelot3", "Grelot d'or", 0, 380, 3, false, "Une Sonelle têtue finit par l'écouter. L'accord est bien plus simple.");
        A("grelot4", "Grelot de cristal", 0, 1100, 5, false, "L'onde se pose presque toute seule, même sur les plus rares.");
        A("grelot5", "Grelot du premier chant", 0, 0, 99, false, "Aucune Sonelle sauvage ne lui résiste. Il ne se vend pas.");
        A("miel", "Miel sonore", 1, 40, 0, false, "Rend 60 points de vie.");
        A("grandmiel", "Grand miel", 1, 140, 0, false, "Rend 200 points de vie.");
        A("nectar", "Nectar de ruche", 1, 420, 4, false, "Rend tous ses points de vie à une Sonelle.");
        A("tisane", "Tisane de la troupe", 1, 300, 2, false, "Rend 120 points de vie à toute l'équipe.");
        A("baume", "Baume des chœurs", 1, 160, 0, false, "Ranime une Sonelle à bout de souffle.");
        A("partition", "Partition neuve", 1, 60, 0, false, "Rend tous les PP d'une Sonelle.");
        A("partition2", "Partition d'orchestre", 1, 320, 3, false, "Rend tous les PP de l'équipe.");
        A("metronome", "Métronome de poche", 2, 120, 0, false, "En combat : le rythme est plein, le Grand accord est prêt.");
        A("colophane", "Colophane", 2, 90, 0, false, "En combat : augmente l'attaque.");
        A("cire", "Cire d'abeille", 2, 90, 0, false, "En combat : augmente la défense.");
        A("menthe", "Feuilles de menthe", 2, 50, 0, false, "En combat : dissipe brûlure, ronces, vertige et le reste.");
        A("voile", "Voile feutré", 3, 90, 0, false, "Les Sonelles sauvages t'ignorent pendant deux minutes.");
        A("appeau", "Appeau", 3, 250, 1, false, "Fait venir la Sonelle la plus rare des environs.");
        A("rappel", "Écho de rappel", 3, 120, 0, false, "Te ramène aussitôt à la dernière fontaine.");
        A("etude", "Cahier d'études", 3, 1400, 4, false, "Une Sonelle au choix gagne un niveau en une soirée de lecture.");
        A("cassette", "Cassette sans étiquette", 3, 0, 99, false, "Rejoue l'endroit où tu es, à l'envers. L'utiliser encore l'arrête.");
        A("derniere", "Dernière note", 3, 0, 99, false, "Ce qu'une Sonelle laisse en perdant sa voix. À transmettre à une autre.");
        A("bottines", "Bottines à ressort", 3, 1500, 2, true, "Tu marches et tu cours plus vite, pour toujours.");
        A("bourse", "Bourse brodée", 3, 2500, 3, true, "Un quart d'éclats en plus à chaque combat, pour toujours.");
        A("t_chapeau", "Chapeau de paille", 4, 400, 0, true, "Une tenue. Se met et s'enlève depuis le sac.");
        A("t_bonnet", "Bonnet de laine", 4, 400, 0, true, "Une tenue. Tricoté à Hautécho, trop grand exprès.");
        A("t_lunettes", "Lunettes rondes", 4, 600, 1, true, "Une tenue. On n'entend pas mieux, mais on a l'air d'écouter.");
        A("t_cape", "Cape de voyage", 4, 1800, 3, true, "Une tenue. Elle claque au vent quand tu cours.");
        A("t_nuit", "Habit de minuit", 4, 2600, 5, true, "Une tenue bleu nuit à boutons d'or, comme aux grands concerts.");
        A("t_aube", "Habit d'aurore", 4, 5200, 7, true, "Une tenue rose et or, cousue pour la fête du Beffroi.");
    }
    public static Article Par(string id) { return L.Find(delegate(Article a) { return a.Id == id; }); }
    public static readonly string[] Grelots = { "grelot", "grelot2", "grelot3", "grelot4", "grelot5" };
    /// Utilise un objet de soin ou de combat. moi = la Sonelle en scène, ou null hors combat.
    public static bool Appliquer(Partie p, string k, Sonelle moi, out string msg) {
        msg = ""; List<Sonelle> e = p.Equipe; Sonelle c = moi; switch (k) {
            case "miel": case "grandmiel": case "nectar": if (c == null) foreach (Sonelle s in e) if (!s.Ko && s.Pv < s.Max && (c == null || s.Pv * c.Max < c.Pv * s.Max)) c = s; if (c == null || c.Ko || c.Pv >= c.Max) return false; c.Pv = k == "nectar" ? c.Max : Math.Min(c.Max, c.Pv + (k == "miel" ? 60 : 200)); msg = c.Nom + " retrouve son souffle."; break;
            case "tisane": { bool b = false; foreach (Sonelle s in e) if (!s.Ko && s.Pv < s.Max) { s.Pv = Math.Min(s.Max, s.Pv + 120); b = true; } if (!b) return false; msg = "Toute l'équipe boit une gorgée."; break; }
            case "baume": if (c == null || !c.Ko) c = e.Find(delegate(Sonelle s) { return s.Ko; }); if (c == null) return false; c.Pv = c.Max / 2; msg = c.Nom + " rouvre les yeux."; break;
            case "partition": if (c == null || c.PartPp >= 1) { c = null; foreach (Sonelle s in e) if (s.PartPp < 1 && (c == null || s.PartPp < c.PartPp)) c = s; } if (c == null) return false; c.RendrePp(); msg = c.Nom + " retrouve toutes ses notes."; break;
            case "partition2": { bool b = false; foreach (Sonelle s in e) if (s.PartPp < 1) { s.RendrePp(); b = true; } if (!b) return false; msg = "Toute l'équipe retrouve ses notes."; break; }
            case "colophane": if (c == null || c.ModA >= 1.75f) return false; c.ModA = Math.Min(1.75f, c.ModA + .4f); msg = c.Nom + " joue plus fort."; break;
            case "cire": if (c == null || c.ModD >= 1.75f) return false; c.ModD = Math.Min(1.75f, c.ModD + .4f); msg = c.Nom + " se tient plus droit."; break;
            case "etude": if (c == null || c.Niv >= 70) return false; { int x = c.Besoin - c.Xp; c.Gagner(x, false); msg = c.Nom + " passe au niveau " + c.Niv + "."; break; }
            case "derniere": { Sonelle m = p.Muettes.FindLast(delegate(Sonelle s) { return s.Legs >= 0; }); if (c == null || m == null || c.Connues().Contains(m.Legs)) return false; c.Heriter(m.Legs); msg = c.Nom + " reçoit « " + Bestiaire.Notes[m.Legs].Nom + " » de " + m.Nom + "."; m.Legs = -1; break; }
            case "menthe": if (c == null || c.Etat == "") return false; c.Etat = ""; msg = c.Nom + " reprend ses esprits."; break;
            default: return false;
        } p.Donner(k, -1); return true;
    }
    static readonly Color[] cg = { Color.FromArgb(200, 120, 74), Color.FromArgb(206, 212, 226), Color.FromArgb(238, 186, 62), Color.FromArgb(140, 214, 244), Color.FromArgb(255, 244, 214) };
    public static Color Teinte(int k) { return cg[k]; }
    public static void Dessin(Graphics g, int k, float x, float y, float r, bool actif) { Color c = actif ? cg[k] : Color.FromArgb(196, 186, 168); using (Pen p = new Pen(U.Encre, 2.5f)) { g.DrawEllipse(p, x - r * .24f, y - r * 1.42f, r * .48f, r * .48f); using (SolidBrush b = new SolidBrush(c)) g.FillEllipse(b, x - r, y - r, r * 2, r * 2); using (SolidBrush b = new SolidBrush(Color.FromArgb(110, 255, 255, 255))) g.FillEllipse(b, x - r * .62f, y - r * .7f, r * .6f, r * .42f); g.DrawEllipse(p, x - r, y - r, r * 2, r * 2); g.DrawLine(p, x - r, y, x + r, y); } using (Pen p = new Pen(U.Encre, r * .2f)) { p.StartCap = p.EndCap = LineCap.Round; g.DrawLine(p, x - r * .42f, y + r * .48f, x + r * .42f, y + r * .48f); } }
}
