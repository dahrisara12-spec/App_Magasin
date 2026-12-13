using Microsoft.AspNetCore.Identity;

namespace App_Magasin.Data
{
    // Exécuté au démarrage (Program.cs) : crée les 3 rôles et un compte de test
    // par rôle s'ils n'existent pas encore. Ne recrée rien s'ils existent déjà.
    public static class DonneesInitiales
    {
        public const string MotDePasseTest = "Magasin@2026";

        public static async Task InitialiserAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            foreach (var role in RolesMagasin.Tous)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            await CreerCompteAsync(userManager, "admin@magasin.ma", "Alaoui", "Karim", "Gérant", RolesMagasin.Admin);
            await CreerCompteAsync(userManager, "vendeur@magasin.ma", "Bennani", "Salma", "Vendeuse", RolesMagasin.Vendeur);
            await CreerCompteAsync(userManager, "magasinier@magasin.ma", "Tazi", "Youssef", "Magasinier", RolesMagasin.Magasinier);
        }

        private static async Task CreerCompteAsync(UserManager<ApplicationUser> userManager,
            string email, string nom, string prenom, string poste, string role)
        {
            var utilisateur = await userManager.FindByEmailAsync(email);

            if (utilisateur == null)
            {
                utilisateur = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true,
                    Nom = nom,
                    Prenom = prenom,
                    Poste = poste,
                    DateEmbauche = new DateTime(2025, 9, 1)
                };

                var resultat = await userManager.CreateAsync(utilisateur, MotDePasseTest);
                if (!resultat.Succeeded)
                {
                    throw new InvalidOperationException($"Impossible de créer le compte {email} : "
                        + string.Join(" ", resultat.Errors.Select(e => e.Description)));
                }
            }

            if (!await userManager.IsInRoleAsync(utilisateur, role))
            {
                await userManager.AddToRoleAsync(utilisateur, role);
            }
        }
    }
}
