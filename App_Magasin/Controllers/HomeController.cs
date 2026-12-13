using System.Diagnostics;
using App_Magasin.Data;
using App_Magasin.Models;
using App_Magasin.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace App_Magasin.Controllers
{
    // Accueil ouvert à tous : présentation si non connecté,
    // tableau de bord selon le rôle si connecté.
    public class HomeController : Controller
    {
        private readonly MagasinContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public HomeController(MagasinContext db, UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var vm = new TableauDeBordViewModel
            {
                Connecte = User.Identity?.IsAuthenticated == true
            };

            if (!vm.Connecte) return View(vm);

            var utilisateur = await _userManager.GetUserAsync(User);
            vm.Prenom = utilisateur?.Prenom ?? User.Identity?.Name;
            vm.Role = RolesMagasin.Tous.FirstOrDefault(r => User.IsInRole(r));

            if (vm.Role == null) return View(vm);   // compte inscrit, en attente d'un rôle

            var debutJournee = DateTime.Today;

            vm.NbProduits = await _db.Produits.CountAsync();
            vm.NbAlertes = await _db.Produits.CountAsync(p => p.Quantite <= p.SeuilAlerte);
            vm.NbClients = await _db.Clients.CountAsync();
            vm.NbVentesJour = await _db.Ventes.CountAsync(v => v.DateVente >= debutJournee);
            vm.ChiffreAffairesJour = await _db.Ventes
                .Where(v => v.DateVente >= debutJournee)
                .SumAsync(v => (decimal?)v.MontantTotal) ?? 0m;

            if (vm.Role == RolesMagasin.Admin)
            {
                vm.NbEmployes = await _userManager.Users.CountAsync();

                var avecRole = new HashSet<string>();
                foreach (var role in RolesMagasin.Tous)
                {
                    foreach (var u in await _userManager.GetUsersInRoleAsync(role))
                    {
                        avecRole.Add(u.Id);
                    }
                }
                vm.NbSansRole = vm.NbEmployes - avecRole.Count;
            }

            return View(vm);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
