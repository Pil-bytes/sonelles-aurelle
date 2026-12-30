// Mise à jour sous Windows : télécharge, contrôle, met en place, garde l'ancienne version, revient en arrière si quelque chose rate.
using System; using System.Diagnostics; using System.IO; using System.IO.Compression; using System.Net; using System.Security.Cryptography; using System.Threading;
public static class MajWindows {
    public static string Adresse = MiseAJour.Depot + "/releases/latest/download/", Dossier = AppDomain.CurrentDomain.BaseDirectory; const string Exe = "SonellesAurelle.exe"; public static volatile bool Pret;
    public static void Brancher() { MiseAJour.Chercheur = delegate { Fil(Chercher); }; MiseAJour.Poseur = delegate { Fil(delegate { Installer(); Pret = true; }); }; MiseAJour.Site = delegate { try { Process.Start(MiseAJour.Depot + "/releases/latest"); } catch (Exception) { } }; }
    static void Fil(Action a) { Thread t = new Thread(delegate() { try { a(); } catch (WebException e) { HttpWebResponse r = e.Response as HttpWebResponse; MiseAJour.Rate(r != null && (int)r.StatusCode == 404 ? "Aucune version publiée pour l'instant." : "Impossible de joindre GitHub. Vérifie ta connexion, puis réessaie."); } catch (UnauthorizedAccessException) { MiseAJour.Rate("Windows interdit d'écrire dans le dossier du jeu. Déplace-le, par exemple dans Documents, puis réessaie."); } catch (Exception e) { MiseAJour.Rate(e.Message); } }); t.IsBackground = true; t.Start(); }
    static WebResponse Demander(string f) { ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072; WebRequest q = WebRequest.Create(Adresse + f); q.Timeout = 15000; HttpWebRequest h = q as HttpWebRequest; if (h != null) { h.UserAgent = "SonellesAurelle/" + MiseAJour.Version; h.ReadWriteTimeout = 20000; h.CachePolicy = new System.Net.Cache.RequestCachePolicy(System.Net.Cache.RequestCacheLevel.NoCacheNoStore); } return q.GetResponse(); }
    public static void Chercher() { using (WebResponse r = Demander("version.txt")) using (StreamReader s = new StreamReader(r.GetResponseStream(), System.Text.Encoding.UTF8)) { char[] b = new char[20000]; int n = s.ReadBlock(b, 0, b.Length); MiseAJour.Lire(new string(b, 0, n)); } }
    public static void Installer() {
        string tmp = Path.Combine(Dossier, "maj-en-cours"), zip = Path.Combine(tmp, "jeu.zip"), neuf = Path.Combine(tmp, "neuf"); Vider(tmp); Directory.CreateDirectory(neuf);
        try {
            using (WebResponse r = Demander("SonellesAurelle.zip")) using (Stream s = r.GetResponseStream()) using (FileStream f = File.Create(zip)) { byte[] b = new byte[65536]; long fait = 0; int n; while ((n = s.Read(b, 0, b.Length)) > 0) { f.Write(b, 0, n); fait += n; if (fait > 200000000) throw new Exception("Le fichier reçu est anormalement gros."); if (MiseAJour.Taille > 0) MiseAJour.Part = Math.Min(.99f, fait / (float)MiseAJour.Taille); } }
            MiseAJour.Part = 1; if (MiseAJour.Empreinte.Length != 64 || new FileInfo(zip).Length != MiseAJour.Taille || Sha(zip) != MiseAJour.Empreinte) throw new Exception("Le fichier reçu est abîmé. Rien n'a été changé, tu peux réessayer.");
            ZipFile.ExtractToDirectory(zip, neuf); string e = Path.Combine(neuf, Exe); if (!File.Exists(e)) throw new Exception("La version reçue est incomplète. Rien n'a été changé.");
            ProcessStartInfo pi = new ProcessStartInfo(e, "--verifier"); pi.UseShellExecute = false; pi.CreateNoWindow = true; using (Process p = Process.Start(pi)) { if (!p.WaitForExit(30000)) { p.Kill(); throw new Exception("La nouvelle version ne répond pas. Rien n'a été changé."); } if (p.ExitCode != 0) throw new Exception("La nouvelle version ne démarre pas ici. Rien n'a été changé."); }
            Poser(neuf);
        } finally { try { Vider(tmp); } catch (Exception) { } }
    }
    /// Range l'ancienne version (et une copie des parties) dans « version-precedente », puis met la nouvelle à sa place.
    static void Poser(string neuf) {
        string vieux = Path.Combine(Dossier, "version-precedente"); Vider(vieux); Directory.CreateDirectory(vieux); foreach (string p in Directory.GetFiles(Dossier, "partie*.txt*")) File.Copy(p, Path.Combine(vieux, Path.GetFileName(p)));
        System.Collections.Generic.List<string> poses = new System.Collections.Generic.List<string>(), ranges = new System.Collections.Generic.List<string>();
        try { foreach (string s in Directory.GetFileSystemEntries(neuf)) { string n = Path.GetFileName(s), d = Path.Combine(Dossier, n); if (n.StartsWith("partie", StringComparison.OrdinalIgnoreCase)) continue; if (File.Exists(d) || Directory.Exists(d)) { Directory.Move(d, Path.Combine(vieux, n)); ranges.Add(n); } Directory.Move(s, d); poses.Add(n); } }
        catch (Exception e) { foreach (string n in poses) { string d = Path.Combine(Dossier, n); try { if (File.Exists(d)) File.Delete(d); else Directory.Delete(d, true); } catch (Exception) { } } foreach (string n in ranges) try { Directory.Move(Path.Combine(vieux, n), Path.Combine(Dossier, n)); } catch (Exception) { } throw new Exception("L'installation a été annulée et l'ancienne version remise en place : " + e.Message); }
    }
    static void Vider(string d) { if (Directory.Exists(d)) Directory.Delete(d, true); }
    static string Sha(string f) { using (SHA256 h = SHA256.Create()) using (FileStream s = File.OpenRead(f)) return BitConverter.ToString(h.ComputeHash(s)).Replace("-", "").ToLowerInvariant(); }
    public static void Relancer(string[] a) { string l = ""; foreach (string s in a) l += " \"" + s + "\""; Process.Start(new ProcessStartInfo(Path.Combine(Dossier, Exe), l.Trim()) { UseShellExecute = false }); }
}
