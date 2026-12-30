// Le sol, l'eau, le lointain et l'herbe d'un lieu, calculés par un ouvrier à partir de sa seule fiche : même graine, même pays.
using System; using System.Collections.Generic; using System.Runtime.InteropServices;
public partial class Terrain {
    Mb volSol, volMer; List<float> brins;
    string Fiche() { string s = "terrain=" + L.Id + "~" + L.Biome + "~" + L.Genre + "~" + L.L + "~" + L.H + "~"; foreach (Sortie x in L.Sorties) s += x.Dir; return s; }
    internal static byte[] Paysage(string fiche) {
        string[] c = fiche.Substring(8).Split('~'); Lieu l = new Lieu(); l.Id = c[0]; l.Nom = ""; l.Biome = c[1]; l.Genre = c[2]; l.L = int.Parse(c[3]); l.H = int.Parse(c[4]); foreach (char d in c[5]) { Sortie s = new Sortie(); s.Dir = d; s.Vers = ""; l.Sorties.Add(s); }
        Terrain t = new Terrain(l, false); t.Lointain(t.pose); t.Maillage(); t.Gazon();
        System.IO.MemoryStream f = new System.IO.MemoryStream(); System.IO.BinaryWriter w = new System.IO.BinaryWriter(f); Bloc1(w, Ouvriers.Ecrire(t.volSol)); Bloc1(w, t.volMer == null ? new byte[0] : Ouvriers.Ecrire(t.volMer)); Nombres(w, t.brins ?? new List<float>());
        w.Write(t.hameau.Count); foreach (V3 p in t.hameau) { w.Write(p.X); w.Write(p.Y); w.Write(p.Z); } w.Write(t.pose.Count); foreach (KeyValuePair<string, List<float>> k in t.pose) { w.Write(k.Key); Nombres(w, k.Value); } w.Flush(); return f.ToArray();
    }
    void Poser(byte[] o) {
        System.IO.BinaryReader r = new System.IO.BinaryReader(new System.IO.MemoryStream(o)); Sol = new Mesh(Ouvriers.Lire(r.ReadBytes(r.ReadInt32()))); int n = r.ReadInt32(); if (n > 0) Mer = new Mesh(Ouvriers.Lire(r.ReadBytes(n))); List<float> h = Nombres(r); if (h.Count > 0) Semer(h);
        n = r.ReadInt32(); while (n-- > 0) hameau.Add(new V3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle())); n = r.ReadInt32(); Dictionary<string, List<float>> d = new Dictionary<string, List<float>>(); while (n-- > 0) { string k = r.ReadString(); d[k] = Nombres(r); } Garnir(d);
    }
    static void Bloc1(System.IO.BinaryWriter w, byte[] b) { w.Write(b.Length); w.Write(b); }
    static void Nombres(System.IO.BinaryWriter w, List<float> l) { w.Write(l.Count); w.Write(MemoryMarshal.AsBytes(CollectionsMarshal.AsSpan(l))); }
    static List<float> Nombres(System.IO.BinaryReader r) { int n = r.ReadInt32(); return new List<float>(MemoryMarshal.Cast<byte, float>(r.ReadBytes(n * 4)).ToArray()); }
}
