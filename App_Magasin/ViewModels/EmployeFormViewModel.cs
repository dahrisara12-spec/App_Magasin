using System.ComponentModel.DataAnnotations;

namespace App_Magasin.ViewModels
{
    // Formulaire d'ajout et de modification d'un employé.
    // Id vide = ajout ; Id rempli = modification.
    public class EmployeFormViewModel
    {
        public string? Id { get; set; }

        [Required(ErrorMessage = "Le nom est obligatoire.")]
        [StringLength(50, ErrorMessage = "50 caractères maximum.")]
        [Display(Name = "Nom")]
        public string? Nom { get; set; }

        [Required(ErrorMessage = "Le prénom est obligatoire.")]
        [StringLength(50, ErrorMessage = "50 caractères maximum.")]
        [Display(Name = "Prénom")]
        public string? Prenom { get; set; }

        [Required(ErrorMessage = "L'email est obligatoire.")]
        [EmailAddress(ErrorMessage = "Email non valide.")]
        [StringLength(256)]
        [Display(Name = "Email (sert d'identifiant)")]
        public string? Email { get; set; }

        [Phone(ErrorMessage = "Numéro de téléphone non valide.")]
        [StringLength(20)]
        [Display(Name = "Téléphone")]
        public string? Telephone { get; set; }

        [StringLength(50, ErrorMessage = "50 caractères maximum.")]
        [Display(Name = "Poste")]
        public string? Poste { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Date d'embauche")]
        public DateTime? DateEmbauche { get; set; }

        [Required(ErrorMessage = "Choisissez un rôle.")]
        [Display(Name = "Rôle (niveau d'accès)")]
        public string? Role { get; set; }

        // Obligatoire à l'ajout, facultatif en modification (vide = inchangé).
        [DataType(DataType.Password)]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Au moins 6 caractères.")]
        [Display(Name = "Mot de passe")]
        public string? MotDePasse { get; set; }

        [DataType(DataType.Password)]
        [Compare(nameof(MotDePasse), ErrorMessage = "Les deux mots de passe ne correspondent pas.")]
        [Display(Name = "Confirmer le mot de passe")]
        public string? ConfirmationMotDePasse { get; set; }
    }
}
