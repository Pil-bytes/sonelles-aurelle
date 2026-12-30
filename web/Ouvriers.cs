// Ouvriers : d'autres exemplaires du jeu, sans image, qui taillent les volumes et peignent les matières pendant que la page reste fluide.
using System; using System.Collections.Generic; using System.Runtime.InteropServices; using System.Runtime.InteropServices.JavaScript;
public static partial class Ouvriers {
    static readonly Dictionary<string, List<Action<byte[]>>> attendus = new Dictionary<string, List<Action<byte[]>>>(); static readonly Dictionary<string, Mb> gardes = new Dictionary<string, Mb>();
    [JSImport("demander", "atelier")] internal static partial bool Demander(string k);
    [JSImport("presser", "atelier")] static partial void Avancer(string k); static readonly HashSet<string> presses = new HashSet<string>();
    /// Ce qui est attendu à l'écran passe devant ce qui est préparé d'avance.
    public static void Presser(string k) { if (attendus.ContainsKey(k) && presses.Add(k)) Avancer(k); }
    public static int EnCours { get { return attendus.Count; } }
    public static void Octets(string k, Action<byte[]> fini) { List<Action<byte[]>> l; if (attendus.TryGetValue(k, out l)) { l.Add(fini); return; } attendus[k] = new List<Action<byte[]>> { fini }; if (!Demander(k)) Recevoir(k, Faire(k)); }
    /// Le décor revient d'un lieu à l'autre : ses volumes sont gardés, les autres vont droit à la carte graphique.
    public static void Tailler(string k, Action<Mb> fini) { Mb m; if (gardes.TryGetValue(k, out m)) { fini(m); return; } Octets(k, delegate(byte[] o) { Mb b; if (!gardes.TryGetValue(k, out b)) { b = Lire(o); if (k.StartsWith("decor=")) gardes[k] = b; } fini(b); }); }
    [JSExport] internal static void Recevoir(string k, byte[] o) { List<Action<byte[]>> l; if (!attendus.TryGetValue(k, out l)) return; attendus.Remove(k); if (o == null || o.Length == 0) o = Faire(k); foreach (Action<byte[]> a in l) a(o); }
    /// Le travail lui-même, fait chez l'ouvrier (ou ici s'il n'y en a pas).
    [JSExport] internal static byte[] Faire(string k) {
        if (k.StartsWith("matiere=")) return Matieres.Une(int.Parse(k.Substring(8))); if (k.StartsWith("carte=")) return Carte(k.Substring(6).Split(',')); if (k.StartsWith("terrain=")) return Terrain.Paysage(k); if (!k.StartsWith("decor=")) return Ecrire(Jeu.Volume(k));
        string[] c = k.Substring(6).Split('|'); Props.Leger = c[0] != "0"; Props.Infime = c[0] == "2"; try { return Ecrire(Props.Creer(c[2], Atlas.Bio(c[1]))); } finally { Props.Leger = Props.Infime = false; }
    }
    static byte[] Carte(string[] c) { List<Lieu> l = new List<Lieu>(); for (int i = 4; i < c.Length; i++) l.Add(Atlas.Par(c[i])); int[] px; float[] ter, br; U.Champs(l, int.Parse(c[0]), int.Parse(c[1]), int.Parse(c[2]), int.Parse(c[3]), out px, out ter, out br); int m = px.Length * 4; byte[] o = new byte[m * 3]; Buffer.BlockCopy(px, 0, o, 0, m); Buffer.BlockCopy(ter, 0, o, m, m); Buffer.BlockCopy(br, 0, o, 2 * m, m); return o; }
    internal static byte[] Ecrire(Mb m) {
        System.IO.MemoryStream f = new System.IO.MemoryStream(m.S.Count * 48 + m.I.Count * 4 + 1024); System.IO.BinaryWriter w = new System.IO.BinaryWriter(f); w.Write(m.S.Count); w.Write(m.I.Count); w.Write(m.Sq == null ? -1 : m.Sq.Os.Count);
        if (m.Sq != null) { w.Write(m.Sq.Genre); w.Write(m.Sq.Haut); foreach (Os o in m.Sq.Os) { w.Write(o.R); w.Write(o.Pere); w.Write(o.Pivot.X); w.Write(o.Pivot.Y); w.Write(o.Pivot.Z); w.Write(o.K); w.Write(o.Ph); } }
        w.Write(MemoryMarshal.AsBytes(CollectionsMarshal.AsSpan(m.S))); w.Write(MemoryMarshal.AsBytes(CollectionsMarshal.AsSpan(m.I))); w.Flush(); return f.ToArray();
    }
    internal static Mb Lire(byte[] d) {
        System.IO.MemoryStream f = new System.IO.MemoryStream(d); System.IO.BinaryReader r = new System.IO.BinaryReader(f); Mb m = new Mb(); int s = r.ReadInt32(), i = r.ReadInt32(), o = r.ReadInt32();
        if (o >= 0) { m.Sq = new Squelette(); m.Sq.Genre = r.ReadString(); m.Sq.Haut = r.ReadSingle(); for (int k = 0; k < o; k++) { Os q = new Os(); q.R = r.ReadString(); q.Pere = r.ReadInt32(); q.Pivot = new V3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle()); q.K = r.ReadSingle(); q.Ph = r.ReadSingle(); m.Sq.Os.Add(q); } }
        int p = (int)f.Position; m.S.AddRange(MemoryMarshal.Cast<byte, Som>(new ReadOnlySpan<byte>(d, p, s * 48)).ToArray()); m.I.AddRange(MemoryMarshal.Cast<byte, int>(new ReadOnlySpan<byte>(d, p + s * 48, i * 4)).ToArray()); return m;
    }
}
/// Le son se fabrique chez un ouvrier : il reçoit les notes et l'état du jeu, et rend des morceaux prêts à jouer.
public static partial class Musique {
    [JSImport("son", "atelier")] internal static partial void Envoyer([JSMarshalAs<JSType.Array<JSType.Number>>] double[] d); [JSImport("etat", "atelier")] internal static partial void Dire(string s);
    static string dit = ""; static string N(double v) { return v.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture); }
    public static void Suivre(Audio a) {
        System.Text.StringBuilder b = new System.Text.StringBuilder(); foreach (double v in new double[] { a.Air, a.Accordage ? 1 : 0, a.Sourdine ? 1 : 0, a.F1, a.F2, a.Nuit, a.Envers ? 1 : 0, a.Silence ? 1 : 0, a.Pluie ? 1 : 0, a.VolConcert, a.Renfort, a.VolM, a.VolS }) b.Append(N(Math.Round(v, 2))).Append('|');
        b.Append(a.Fond); if (a.Orchestre != null) foreach (Audio.Musicien m in a.Orchestre) b.Append('|').Append(m.Sp).Append(',').Append(m.T).Append(',').Append(m.Graine).Append(',').Append(N(m.Haut)); string s = b.ToString(); if (s != dit) { dit = s; Dire(s); }
    }
    // ---- côté ouvrier
    static Audio au; static int prets; static readonly short[] tampon = new short[2048];
    static double L(string s) { return double.Parse(s, System.Globalization.CultureInfo.InvariantCulture); }
    [JSExport] internal static void Etat(string s) {
        if (au == null) au = new Audio(); string[] c = s.Split('|'); au.Air = (int)L(c[0]); au.Accordage = c[1] == "1"; au.Sourdine = c[2] == "1"; au.F1 = (float)L(c[3]); au.F2 = (float)L(c[4]); au.Nuit = (float)L(c[5]); au.Envers = c[6] == "1"; au.Silence = c[7] == "1"; au.Pluie = c[8] == "1"; au.VolConcert = (float)L(c[9]); au.Renfort = (int)L(c[10]); au.VolM = (int)L(c[11]); au.VolS = (int)L(c[12]); au.Fond = c[13];
        if (c.Length == 14) au.Orchestre = null; else { Audio.Musicien[] o = new Audio.Musicien[c.Length - 14]; for (int i = 0; i < o.Length; i++) { string[] m = c[14 + i].Split(','); o[i] = new Audio.Musicien(); o[i].Sp = int.Parse(m[0]); o[i].T = int.Parse(m[1]); o[i].Graine = int.Parse(m[2]); o[i].Haut = L(m[3]); } au.Orchestre = o; }
    }
    [JSExport] internal static void Son([JSMarshalAs<JSType.Array<JSType.Number>>] double[] d) { if (au == null) au = new Audio(); au.Entendre(d); }
    /// Prochain morceau : 1024 instants, gauche et droite. Entre deux, les bruits de pas se préparent un par un.
    [JSExport] internal static byte[] Morceau() { if (au == null) au = new Audio(); au.Remplir(tampon); if (prets < 16) au.Preparer(prets++); return MemoryMarshal.AsBytes(new ReadOnlySpan<short>(tampon)).ToArray(); }
}
