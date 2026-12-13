using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace App_Magasin.Data
{
    // Un employé du magasin = un compte Identity (table AspNetUsers).
    // Code First : ces propriétés deviennent des colonnes de AspNetUsers
    // grâce à la migration InitIdentity.
    // Email, PhoneNumber (téléphone) et le mot de passe viennent déjà de IdentityUser.
    public class ApplicationUser : IdentityUser
    {
        [StringLength(50)]
        public string? Nom { get; set; }

        [StringLength(50)]
        public string? Prenom { get; set; }

        [StringLength(50)]
        public string? Poste { get; set; }

        [Column(TypeName = "date")]
        public DateTime? DateEmbauche { get; set; }

        // Calculée, pas enregistrée en base.
        [NotMapped]
        public string NomComplet =>
            string.IsNullOrWhiteSpace(Nom) && string.IsNullOrWhiteSpace(Prenom)
                ? (Email ?? UserName ?? "")
                : $"{Prenom} {Nom}".Trim();
    }
}
