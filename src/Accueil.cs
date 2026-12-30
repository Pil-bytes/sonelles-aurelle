// Écran titre : reprendre, trois places de partie, mise à jour.
using System; using System.Collections.Generic; using System.Drawing; using System.IO;
public partial class Jeu {
    // ---- les trois places
    public const int Places = 3; public readonly Partie[] Parties = new Partie[Places]; public int NoPartie; string baseF; public string Fichier; /* dans un navigateur : pas de bouton Quitter */ public bool Web; public Action Rangee;
    /// La première place garde le nom d'origine (partie.txt), les autres ajoutent leur numéro.
    public string FichierDe(int k) { return baseF == null ? null : k == 0 ? baseF : Path.Combine(Path.GetDirectoryName(baseF) ?? "", Path.GetFileNameWithoutExtension(baseF) + (k + 1) + Path.GetExtension(baseF)); }
    void LireParties() { int m = -1; for (int i = 0; i < Places; i++) { Parties[i] = Partie.Charger(FichierDe(i)); if (Parties[i] != null && (m < 0 || Parties[i].Ob("_quand") > Parties[m].Ob("_quand"))) m = i; } Prendre(Math.Max(0, m)); }
    void Prendre(int k) { NoPartie = k; Fichier = FichierDe(k); Sauvee = Parties[k]; }
    static int Minutes() { return (int)(DateTime.UtcNow - new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalMinutes; }
    int Libre0() { return Array.IndexOf(Parties, null); }
    /// Retour à l'affiche sans fermer le jeu.
    public void VersTitre() {
        Sauver(false); Transition(delegate { sc = null; Cb = null; Envers = false; Au.Envers = false; Au.Silence = false; Etage = 0; Regle = ""; Voile = 0; CodeOk = false; Confirme = false; frappe = ""; Faune.Clear(); Gens.Clear(); Cn.Clear(); Toasts.Clear(); Bandeau = ""; BandeauT = 0; attendus.Clear(); camOk = false; P = new Partie(); Look = 0; Saisie = "Alix"; ChoixRq = false; Decor("jardin"); Au.Air = 13; Au.Renfort = 0; LireParties(); Tp = 0; CurT = 0; E = Et.Titre; });
    }
    // ---- commandes
    /// Page de l'affiche : 0 accueil, 1 toutes les parties, 2 laquelle effacer, 3 mise à jour.
    public int Tp; public bool Confirme, ChoixRq;
    List<string[]> Options() {
        List<string[]> o = new List<string[]>(); if (Tp == 3) { switch (MiseAJour.E) { case MiseAJour.Etat.Dispo: o.Add(new[] { "installer", Web ? "Recharger le jeu" : "Installer et relancer" }); o.Add(new[] { "accueil", "Plus tard" }); break; case MiseAJour.Etat.Echec: o.Add(new[] { "chercher", "Réessayer" }); if (!Web) o.Add(new[] { "site", "Ouvrir la page du jeu" }); o.Add(new[] { "accueil", "Retour" }); break; case MiseAJour.Etat.Ajour: o.Add(new[] { "accueil", "Retour" }); break; } return o; }
        if (Sauvee != null) o.Add(new[] { "reprendre", "Reprendre avec " + Sauvee.Nom }); o.Add(new[] { "nouvelle", "Nouvelle partie" }); if (Sauvee != null) o.Add(new[] { "parties", "Toutes les parties" }); o.Add(new[] { "maj", "Mises à jour" }); if (!Web) o.Add(new[] { "quitter", "Quitter" }); return o;
    }
    void Page(int p, int cur) { Tp = p; CurT = cur; Confirme = false; Bip(660); }
    void MajTitre() {
        if (Tp == 1 || Tp == 2) {
            int av = CurT; CurT = Curseur(CurT, Places, 1); if (av != CurT) Confirme = false; if (Ap("retour")) { if (Confirme) Confirme = false; else Page(0, 0); return; } if (!Ap("ok")) return;
            if (Tp == 1 && Parties[CurT] != null) { Prendre(CurT); Bip(660); Reprendre(); return; } if (Parties[CurT] != null && !Confirme) { Confirme = true; Bip(330); return; } Prendre(CurT); Confirme = false; Bip(660); E = Et.Nom; return;
        }
        if (Tp == 0) Frapper(); List<string[]> o = Options(); CurT = Curseur(Math.Min(CurT, Math.Max(0, o.Count - 1)), o.Count, 1); if (Ap("retour")) { if (Tp == 3 && MiseAJour.E != MiseAJour.Etat.Installe) Page(0, 0); return; } if (!Ap("ok") || o.Count == 0) return;
        switch (o[CurT][0]) {
            case "reprendre": Bip(660); Reprendre(); break; case "parties": Page(1, NoPartie); break; case "accueil": Page(0, 0); break; case "quitter": Quitter = true; break;
            case "nouvelle": { int k = Libre0(); if (k < 0) { Page(2, 0); break; } Prendre(k); Bip(660); E = Et.Nom; break; }
            case "maj": Page(3, 0); MiseAJour.Chercher(); break; case "chercher": Bip(660); MiseAJour.Chercher(); break; case "installer": Bip(660); CurT = 0; MiseAJour.Installer(); break; case "site": Bip(660); if (MiseAJour.Site != null) MiseAJour.Site(); break;
        }
    }
    // ---- affichage : une affiche à gauche, le pays à droite
    void UiTitre(Graphics g) {
        U.Aplat(g, U.Encre, 0, 0, 480, 720); if (Tp == 1 || Tp == 2) { UiParties(g); return; } if (Tp == 3) { UiMaj(g); return; }
        U.Tx(g, "Les Sonelles", U.T(88), U.Papier, 52, 84); U.Tx(g, "d'Aurelle", U.T(88), U.Papier, 52, 168); U.Corde(g, "titre", CurT, 0, 480, 296, U.Corail, 3); U.Tx(g, "Ce qui reste d'une voix", U.F(26), U.Corail, 56, 318); if (CodeOk) U.Tx(g, "On frappe, et quelqu'un ouvre au fond. Une clé tombe.", U.F(17), U.Papier, new RectangleF(56, 354, 400, 48)); Liste(g, 684); U.Tx(g, MiseAJour.Version, U.F(16), U.Pale, 56, 690);
    }
    void Liste(Graphics g, float bas) { List<string[]> o = Options(); for (int i = 0; i < o.Count; i++) { float y = bas - (o.Count - i) * 56; U.Zo(i, 0, y, 480, 56); if (i == CurT) U.Aplat(g, U.Corail, 0, y, 480, 56); U.Tx(g, o[i][1], U.T(32), i == CurT ? U.Encre : U.Papier, 56, y + 8); } }
    void UiParties(Graphics g) {
        U.Tx(g, Tp == 1 ? "Parties" : "Plus de place", U.T(64), U.Papier, 52, 52); U.Corde(g, "titre", CurT, 0, 480, 150, U.Corail, 3); U.Tx(g, Tp == 1 ? "Trois places, trois histoires" : "Laquelle faut-il recommencer ?", U.F(20), U.Pale, 56, 164);
        for (int i = 0; i < Places; i++) { float y = 224 + i * 128; Partie p = Parties[i]; bool o = i == CurT; U.Zo(i, 0, y, 480, 128); if (o) U.Aplat(g, U.Corail, 0, y, 480, 128); else U.Aplat(g, Color.FromArgb(58, 74, 116), 56, y + 127, 368, 1); if (p == null) { U.Tx(g, "Place libre", U.T(32), o ? U.Encre : U.Pale, 56, y + 26); U.Tx(g, "Commencer ici", U.F(19), o ? U.Encre : U.Pale, 56, y + 72); continue; }
            int v = 0; for (int k = 1; k < 9; k++) if (p.Drap.Contains("voix" + k)) v++; U.Tx(g, p.Nom, U.T(36), o ? U.Encre : U.Papier, 56, y + 14); U.Dr(g, Duree(p.Temps), U.F(19), o ? U.Encre : U.Pale, 424, y + 28); U.Tx(g, o && Confirme ? "Effacer et recommencer ?" : Atlas.Par(p.Lieu).Nom, U.F(20), o ? U.Encre : U.Papier, 56, y + 62); U.Tx(g, v + " Voix, " + p.NbPris + (p.NbPris > 1 ? " Sonelles accordées" : " Sonelle accordée"), U.F(18), o ? U.Encre : U.Pale, 56, y + 90); }
        U.Aide(g, Tp == 1 ? "Entrée : jouer     Échap : retour" : "Entrée : effacer     Échap : retour", 56, 662, U.Pale);
    }
    void UiMaj(Graphics g) {
        U.Tx(g, "Mises à jour", U.T(64), U.Papier, 52, 52); U.Corde(g, "titre", (int)MiseAJour.E, 0, 480, 150, U.Corail, 3); U.Tx(g, "Tu joues à la version " + MiseAJour.Version, U.F(20), U.Pale, 56, 164); string t = "", d = "";
        switch (MiseAJour.E) { case MiseAJour.Etat.Cherche: t = "Je tends l'oreille"; d = "Recherche d'une version plus récente."; break; case MiseAJour.Etat.Ajour: t = "Rien de plus récent"; d = "Tu as la dernière version du jeu."; break; case MiseAJour.Etat.Dispo: t = "La version " + MiseAJour.Neuve + " est là"; d = MiseAJour.Notes; break; case MiseAJour.Etat.Installe: t = MiseAJour.Part < 1 ? "Téléchargement" : "Installation"; d = "Le jeu se relancera tout seul. Tes parties ne sont pas touchées."; break; case MiseAJour.Etat.Echec: t = "Ça n'a pas marché"; d = MiseAJour.Message; break; }
        U.Tx(g, t, U.T(36), U.Corail, 56, 214); U.Tx(g, d, U.F(19), U.Papier, new RectangleF(56, 270, 376, 270)); if (MiseAJour.E == MiseAJour.Etat.Cherche) U.Vibre(g, 56, 424, 330, U.Papier, 3, Fr(Temps * 1.2) / 1.2); if (MiseAJour.E == MiseAJour.Etat.Installe) { U.Aplat(g, U.Gris, 56, 352, 368, 8); U.Aplat(g, U.Corail, 56, 352, 368 * Math.Max(.01f, MiseAJour.Part), 8); } Liste(g, 684);
    }
}
