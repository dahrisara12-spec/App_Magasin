namespace App_Magasin.ViewModels
{
    // Page d'accueil : chiffres affichés selon le rôle de l'utilisateur connecté.
    public class TableauDeBordViewModel
    {
        public bool Connecte { get; set; }
        public string? Prenom { get; set; }
        public string? Role { get; set; }          // null = connecté mais sans rôle

        public int NbProduits { get; set; }
        public int NbAlertes { get; set; }
        public int NbClients { get; set; }
        public int NbVentesJour { get; set; }
        public decimal ChiffreAffairesJour { get; set; }

        // Admin seulement
        public int NbEmployes { get; set; }
        public int NbSansRole { get; set; }
    }
}
