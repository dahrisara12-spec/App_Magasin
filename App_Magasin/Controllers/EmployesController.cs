using App_Magasin.Data;
using App_Magasin.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace App_Magasin.Controllers
{
    // Gestion des employés : réservée à l'Admin.
    // Un employé = un compte Identity (ApplicationUser) avec un seul rôle.
    // On ne supprime pas un employé : on le désactive, pour garder l'historique des ventes.
    [Authorize(Roles = RolesMagasin.Admin)]
    public class EmployesController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public EmployesController(UserManager<ApplicationUser> userManager,
                                  SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        // GET: /Employes
        // GET: /Employes?recherche=salma&role=Vendeur   (role=SansRole pour les comptes inscrits)
        public async Task<IActionResult> Index(string? recherche, string? role)
        {
            var roles = await RolesParUtilisateurAsync();

            var utilisateurs = await _userManager.Users
                .OrderBy(u => u.Nom)
                .ThenBy(u => u.Prenom)
                .ToListAsync();

            var liste = utilisateurs
                .Select(u => VersLigne(u, roles.GetValueOrDefault(u.Id)))
                .ToList();

            ViewData["NbSansRole"] = liste.Count(e => e.Role == null);

            if (!string.IsNullOrWhiteSpace(recherche))
            {
                var texte = recherche.Trim();
                liste = liste.Where(e =>
                        e.NomComplet.Contains(texte, StringComparison.OrdinalIgnoreCase) ||
                        (e.Email ?? "").Contains(texte, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            if (role == "SansRole")
            {
                liste = liste.Where(e => e.Role == null).ToList();
            }
            else if (!string.IsNullOrEmpty(role))
            {
                liste = liste.Where(e => e.Role == role).ToList();
            }

            ViewData["Recherche"] = recherche;
            ViewData["RoleFiltre"] = role;
            return View(liste);
        }

        // GET: /Employes/Details/5f1c...
        public async Task<IActionResult> Details(string? id)
        {
            if (id == null) return NotFound();

            var utilisateur = await _userManager.FindByIdAsync(id);
            if (utilisateur == null) return NotFound();

            var roles = await _userManager.GetRolesAsync(utilisateur);
            return View(VersLigne(utilisateur, roles.FirstOrDefault()));
        }

        // GET: /Employes/Create
        public IActionResult Create()
        {
            var vm = new EmployeFormViewModel
            {
                DateEmbauche = DateTime.Today,
                Role = RolesMagasin.Vendeur
            };
            return View(vm);
        }

        // POST: /Employes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EmployeFormViewModel vm)
        {
            if (string.IsNullOrWhiteSpace(vm.MotDePasse))
            {
                ModelState.AddModelError(nameof(vm.MotDePasse), "Le mot de passe est obligatoire pour un nouvel employé.");
            }
            VerifierRole(vm);
            await VerifierEmailLibreAsync(vm.Email, idActuel: null);

            if (!ModelState.IsValid) return View(vm);

            var email = vm.Email!.Trim();
            var utilisateur = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                Nom = vm.Nom?.Trim(),
                Prenom = vm.Prenom?.Trim(),
                PhoneNumber = vm.Telephone,
                Poste = vm.Poste,
                DateEmbauche = vm.DateEmbauche
            };

            var resultat = await _userManager.CreateAsync(utilisateur, vm.MotDePasse!);
            if (!resultat.Succeeded)
            {
                AjouterErreurs(resultat);
                return View(vm);
            }

            resultat = await _userManager.AddToRoleAsync(utilisateur, vm.Role!);
            if (!resultat.Succeeded)
            {
                await _userManager.DeleteAsync(utilisateur);   // on annule la création
                AjouterErreurs(resultat);
                return View(vm);
            }

            TempData["Succes"] = $"{utilisateur.NomComplet} a été ajouté(e) avec le rôle {vm.Role}.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Employes/Edit/5f1c...
        public async Task<IActionResult> Edit(string? id)
        {
            if (id == null) return NotFound();

            var utilisateur = await _userManager.FindByIdAsync(id);
            if (utilisateur == null) return NotFound();

            var roles = await _userManager.GetRolesAsync(utilisateur);
            var vm = new EmployeFormViewModel
            {
                Id = utilisateur.Id,
                Nom = utilisateur.Nom,
                Prenom = utilisateur.Prenom,
                Email = utilisateur.Email,
                Telephone = utilisateur.PhoneNumber,
                Poste = utilisateur.Poste,
                DateEmbauche = utilisateur.DateEmbauche,
                Role = roles.FirstOrDefault()   // null pour un compte inscrit sans rôle
            };
            return View(vm);
        }

        // POST: /Employes/Edit/5f1c...
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, EmployeFormViewModel vm)
        {
            if (id != vm.Id) return NotFound();

            var utilisateur = await _userManager.FindByIdAsync(id);
            if (utilisateur == null) return NotFound();

            bool estMoi = utilisateur.Id == _userManager.GetUserId(User);

            VerifierRole(vm);
            if (estMoi && vm.Role != RolesMagasin.Admin)
            {
                ModelState.AddModelError(nameof(vm.Role), "Vous ne pouvez pas retirer votre propre rôle Admin.");
            }
            await VerifierEmailLibreAsync(vm.Email, idActuel: utilisateur.Id);

            // On vérifie le nouveau mot de passe AVANT de modifier quoi que ce soit.
            bool changerMotDePasse = !string.IsNullOrWhiteSpace(vm.MotDePasse);
            if (changerMotDePasse)
            {
                foreach (var validateur in _userManager.PasswordValidators)
                {
                    var verif = await validateur.ValidateAsync(_userManager, utilisateur, vm.MotDePasse);
                    AjouterErreurs(verif, nameof(vm.MotDePasse));
                }
            }

            if (!ModelState.IsValid) return View(vm);

            // 1. Informations
            var email = vm.Email!.Trim();
            utilisateur.Nom = vm.Nom?.Trim();
            utilisateur.Prenom = vm.Prenom?.Trim();
            utilisateur.Email = email;
            utilisateur.UserName = email;
            utilisateur.PhoneNumber = vm.Telephone;
            utilisateur.Poste = vm.Poste;
            utilisateur.DateEmbauche = vm.DateEmbauche;

            var resultat = await _userManager.UpdateAsync(utilisateur);
            if (!resultat.Succeeded)
            {
                AjouterErreurs(resultat);
                return View(vm);
            }

            // 2. Mot de passe (facultatif)
            if (changerMotDePasse)
            {
                var jeton = await _userManager.GeneratePasswordResetTokenAsync(utilisateur);
                resultat = await _userManager.ResetPasswordAsync(utilisateur, jeton, vm.MotDePasse!);
                if (!resultat.Succeeded)
                {
                    AjouterErreurs(resultat, nameof(vm.MotDePasse));
                    return View(vm);
                }
            }

            // 3. Rôle
            await DefinirRoleAsync(utilisateur, vm.Role!);

            // 4. Appliquer tout de suite : l'Admin garde sa session,
            //    l'employé modifié devra se reconnecter (dans la minute).
            if (estMoi)
                await _signInManager.RefreshSignInAsync(utilisateur);
            else
                await _userManager.UpdateSecurityStampAsync(utilisateur);

            TempData["Succes"] = $"{utilisateur.NomComplet} a été modifié(e). Rôle : {vm.Role}.";
            return RedirectToAction(nameof(Index));
        }

        // POST: /Employes/BasculerActif/5f1c...
        // Désactive (ou réactive) un compte : un compte désactivé ne peut plus se connecter.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BasculerActif(string id)
        {
            var utilisateur = await _userManager.FindByIdAsync(id);
            if (utilisateur == null) return NotFound();

            if (utilisateur.Id == _userManager.GetUserId(User))
            {
                TempData["Erreur"] = "Vous ne pouvez pas désactiver votre propre compte.";
                return RedirectToAction(nameof(Index));
            }

            if (EstActif(utilisateur))
            {
                await _userManager.SetLockoutEnabledAsync(utilisateur, true);
                await _userManager.SetLockoutEndDateAsync(utilisateur, DateTimeOffset.MaxValue);
                await _userManager.UpdateSecurityStampAsync(utilisateur);   // le déconnecte
                TempData["Succes"] = $"Le compte de {utilisateur.NomComplet} est désactivé : il ne peut plus se connecter.";
            }
            else
            {
                await _userManager.SetLockoutEndDateAsync(utilisateur, null);
                await _userManager.ResetAccessFailedCountAsync(utilisateur);
                TempData["Succes"] = $"Le compte de {utilisateur.NomComplet} est réactivé.";
            }

            return RedirectToAction(nameof(Index));
        }

        // ---------------------------------------------------------------
        // Méthodes utilitaires
        // ---------------------------------------------------------------

        // Id utilisateur -> rôle, en 3 requêtes (une par rôle).
        private async Task<Dictionary<string, string>> RolesParUtilisateurAsync()
        {
            var resultat = new Dictionary<string, string>();
            foreach (var role in RolesMagasin.Tous)
            {
                foreach (var u in await _userManager.GetUsersInRoleAsync(role))
                {
                    resultat.TryAdd(u.Id, role);
                }
            }
            return resultat;
        }

        // Retire les autres rôles et donne le rôle choisi : un employé = un rôle.
        private async Task DefinirRoleAsync(ApplicationUser utilisateur, string role)
        {
            var actuels = await _userManager.GetRolesAsync(utilisateur);

            var aRetirer = actuels.Where(r => r != role).ToList();
            if (aRetirer.Count > 0)
            {
                await _userManager.RemoveFromRolesAsync(utilisateur, aRetirer);
            }

            if (!actuels.Contains(role))
            {
                await _userManager.AddToRoleAsync(utilisateur, role);
            }
        }

        private void VerifierRole(EmployeFormViewModel vm)
        {
            if (vm.Role != null && !RolesMagasin.Tous.Contains(vm.Role))
            {
                ModelState.AddModelError(nameof(vm.Role), "Rôle inconnu.");
            }
        }

        private async Task VerifierEmailLibreAsync(string? email, string? idActuel)
        {
            if (string.IsNullOrWhiteSpace(email)) return;

            var existant = await _userManager.FindByEmailAsync(email.Trim());
            if (existant != null && existant.Id != idActuel)
            {
                ModelState.AddModelError(nameof(EmployeFormViewModel.Email), "Cet email est déjà utilisé par un autre compte.");
            }
        }

        private void AjouterErreurs(IdentityResult resultat, string cle = "")
        {
            foreach (var erreur in resultat.Errors)
            {
                ModelState.AddModelError(cle, erreur.Description);
            }
        }

        private static bool EstActif(ApplicationUser u) =>
            !(u.LockoutEnd.HasValue && u.LockoutEnd.Value > DateTimeOffset.UtcNow);

        private static EmployeLigneViewModel VersLigne(ApplicationUser u, string? role) => new()
        {
            Id = u.Id,
            NomComplet = u.NomComplet,
            Email = u.Email,
            Telephone = u.PhoneNumber,
            Poste = u.Poste,
            DateEmbauche = u.DateEmbauche,
            Role = role,
            Actif = EstActif(u)
        };
    }
}
