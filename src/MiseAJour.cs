// Mise à jour : ce que l'écran en montre. La recherche ne part que si le joueur la demande, et rien ne s'installe sans son accord.
using System; using System.Collections.Generic;
public static class MiseAJour {
    public const string Version = "1.1.0"; public const string Depot = "https://github.com/Pil-bytes/sonelles-aurelle";
    public enum Etat { Rien, Cherche, Ajour, Dispo, Installe, Echec }
    public static volatile Etat E = Etat.Rien; public static volatile string Neuve = "", Notes = "", Message = "", Empreinte = ""; public static long Taille; public static volatile float Part;
    /// Branchés par la fenêtre (ou par la page web).
    public static Action Chercheur, Poseur, Site;
    public static void Chercher() { if (E == Etat.Cherche || E == Etat.Installe) return; Message = ""; E = Etat.Cherche; if (Chercheur != null) Chercheur(); else Rate("La recherche n'est pas disponible ici."); }
    public static void Installer() { if (E != Etat.Dispo) return; Part = 0; E = Etat.Installe; if (Poseur != null) Poseur(); else Rate("L'installation n'est pas disponible ici."); }
    public static void Rate(string m) { Message = m; E = Etat.Echec; }
    /// Compare deux versions « 1.10.2 » nombre par nombre ; vrai si a est plus récente que b.
    public static bool Plus(string a, string b) { string[] x = a.Split('.'), y = b.Split('.'); for (int i = 0; i < Math.Max(x.Length, y.Length); i++) { int p = 0, q = 0; if (i < x.Length) int.TryParse(x[i], out p); if (i < y.Length) int.TryParse(y[i], out q); if (p != q) return p > q; } return false; }
    /// Fiche publiée avec chaque version : une ligne par renseignement, puis les nouveautés.
    public static void Lire(string fiche) {
        string v = "", n = ""; Taille = 0; Empreinte = ""; foreach (string l0 in fiche.Replace("\r", "").Split('\n')) { string l = l0.Trim(); int k = l.IndexOf('='); string a = k > 0 ? l.Substring(0, k) : "", b = l.Substring(k + 1).Trim(); if (a == "version") v = b; else if (a == "taille") { long t; if (long.TryParse(b, out t)) Taille = t; } else if (a == "sha256") Empreinte = b.ToLowerInvariant(); else if (a == "nouveau") n += (n == "" ? "" : "\n") + b; }
        if (v == "" || v.Length > 20) { Rate("La réponse reçue est illisible."); return; } Neuve = v; Notes = n; E = Plus(v, Version) ? Etat.Dispo : Etat.Ajour;
    }
}
