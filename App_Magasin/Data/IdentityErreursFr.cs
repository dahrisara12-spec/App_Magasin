using Microsoft.AspNetCore.Identity;

namespace App_Magasin.Data
{
    // Traduit en français les messages d'erreur d'Identity
    // (mot de passe trop court, email déjà utilisé...).
    // Branché dans Program.cs avec .AddErrorDescriber<IdentityErreursFr>().
    public class IdentityErreursFr : IdentityErrorDescriber
    {
        public override IdentityError DefaultError() =>
            Erreur(nameof(DefaultError), "Une erreur inconnue s'est produite.");

        public override IdentityError ConcurrencyFailure() =>
            Erreur(nameof(ConcurrencyFailure), "Ce compte a été modifié entre-temps. Rechargez la page et réessayez.");

        public override IdentityError PasswordMismatch() =>
            Erreur(nameof(PasswordMismatch), "Mot de passe incorrect.");

        public override IdentityError InvalidToken() =>
            Erreur(nameof(InvalidToken), "Jeton invalide.");

        public override IdentityError InvalidUserName(string? userName) =>
            Erreur(nameof(InvalidUserName), $"Le nom d'utilisateur « {userName} » n'est pas valide.");

        public override IdentityError InvalidEmail(string? email) =>
            Erreur(nameof(InvalidEmail), $"L'adresse email « {email} » n'est pas valide.");

        public override IdentityError DuplicateUserName(string userName) =>
            Erreur(nameof(DuplicateUserName), $"Le nom d'utilisateur « {userName} » est déjà utilisé.");

        public override IdentityError DuplicateEmail(string email) =>
            Erreur(nameof(DuplicateEmail), $"L'adresse email « {email} » est déjà utilisée.");

        public override IdentityError InvalidRoleName(string? role) =>
            Erreur(nameof(InvalidRoleName), $"Le rôle « {role} » n'est pas valide.");

        public override IdentityError DuplicateRoleName(string role) =>
            Erreur(nameof(DuplicateRoleName), $"Le rôle « {role} » existe déjà.");

        public override IdentityError UserAlreadyInRole(string role) =>
            Erreur(nameof(UserAlreadyInRole), $"L'utilisateur a déjà le rôle « {role} ».");

        public override IdentityError UserNotInRole(string role) =>
            Erreur(nameof(UserNotInRole), $"L'utilisateur n'a pas le rôle « {role} ».");

        public override IdentityError UserLockoutNotEnabled() =>
            Erreur(nameof(UserLockoutNotEnabled), "Le verrouillage n'est pas activé pour ce compte.");

        public override IdentityError PasswordTooShort(int length) =>
            Erreur(nameof(PasswordTooShort), $"Le mot de passe doit contenir au moins {length} caractères.");

        public override IdentityError PasswordRequiresUniqueChars(int uniqueChars) =>
            Erreur(nameof(PasswordRequiresUniqueChars), $"Le mot de passe doit contenir au moins {uniqueChars} caractères différents.");

        public override IdentityError PasswordRequiresNonAlphanumeric() =>
            Erreur(nameof(PasswordRequiresNonAlphanumeric), "Le mot de passe doit contenir au moins un caractère spécial (@, #, !...).");

        public override IdentityError PasswordRequiresDigit() =>
            Erreur(nameof(PasswordRequiresDigit), "Le mot de passe doit contenir au moins un chiffre.");

        public override IdentityError PasswordRequiresLower() =>
            Erreur(nameof(PasswordRequiresLower), "Le mot de passe doit contenir au moins une minuscule.");

        public override IdentityError PasswordRequiresUpper() =>
            Erreur(nameof(PasswordRequiresUpper), "Le mot de passe doit contenir au moins une majuscule.");

        private static IdentityError Erreur(string code, string description) =>
            new IdentityError { Code = code, Description = description };
    }
}
