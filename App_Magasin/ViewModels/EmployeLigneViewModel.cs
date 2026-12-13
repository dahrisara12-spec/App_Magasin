namespace App_Magasin.ViewModels
{
    // Une ligne de la liste des employés (et la page Détails).
    public class EmployeLigneViewModel
    {
        public string Id { get; set; } = "";
        public string NomComplet { get; set; } = "";
        public string? Email { get; set; }
        public string? Telephone { get; set; }
        public string? Poste { get; set; }
        public DateTime? DateEmbauche { get; set; }
        public string? Role { get; set; }      // null = compte inscrit sans rôle
        public bool Actif { get; set; }
    }
}
