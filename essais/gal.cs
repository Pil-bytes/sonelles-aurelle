using System; using System.IO; using System.Windows.Forms;
static class G { [STAThread] static int Main(string[] a) { try { Bestiaire.Charger(a[0]); Form f = new Form(); GL.Creer(f.Handle); Galerie.Lancer(a[1], new Rendu()); return 0; } catch (Exception e) { File.WriteAllText(a[1] + "\\erreur.txt", e.ToString()); Console.WriteLine(e); return 1; } } }
