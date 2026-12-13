using App_Magasin.Data;
using App_Magasin.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------------
// 1. Chaîne de connexion (appsettings.json), la même pour les 2 contextes
// ---------------------------------------------------------------
var chaineConnexion = builder.Configuration.GetConnectionString("MagasinConnection")
    ?? throw new InvalidOperationException("Chaîne de connexion « MagasinConnection » introuvable dans appsettings.json.");

// 2. Contexte métier : Database First, généré par Scaffold-DbContext
builder.Services.AddDbContext<MagasinContext>(options =>
    options.UseSqlServer(chaineConnexion));

// 3. Contexte Identity : Code First, tables AspNet* créées par migration
builder.Services.AddDbContext<MagasinIdentityContext>(options =>
    options.UseSqlServer(chaineConnexion));

// ---------------------------------------------------------------
// 4. Identity : inscription, connexion, déconnexion + rôles
// ---------------------------------------------------------------
builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
    {
        options.SignIn.RequireConfirmedAccount = false;   // pas d'email de confirmation
        options.User.RequireUniqueEmail = true;
        options.Password.RequiredLength = 6;
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireNonAlphanumeric = false;
    })
    .AddRoles<IdentityRole>()                              // Admin, Vendeur, Magasinier
    .AddEntityFrameworkStores<MagasinIdentityContext>()
    .AddErrorDescriber<IdentityErreursFr>();               // messages d'erreur en français

// Un changement de rôle ou une désactivation s'applique en moins d'une minute
// (l'employé concerné est déconnecté et doit se reconnecter).
builder.Services.Configure<SecurityStampValidatorOptions>(options =>
    options.ValidationInterval = TimeSpan.FromMinutes(1));

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Identity/Account/Login";
    options.LogoutPath = "/Identity/Account/Logout";
    options.AccessDeniedPath = "/Identity/Account/AccessDenied";
});

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();   // pages Identity (Login, Register, Logout)

// Personne 3 : enregistrer le service de stock ici, par exemple
// builder.Services.AddScoped<StockService>();

var app = builder.Build();

// ---------------------------------------------------------------
// 5. Création des rôles et des comptes de test au démarrage
// ---------------------------------------------------------------
try
{
    await DonneesInitiales.InitialiserAsync(app.Services);
}
catch (Exception ex)
{
    throw new InvalidOperationException(
        "Initialisation des rôles impossible. Vérifiez que BD_Magasin.sql a été exécuté "
        + "et lancez « Update-Database -Context MagasinIdentityContext » dans la console du Gestionnaire de package.", ex);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();   // qui est connecté ?
app.UseAuthorization();    // a-t-il le droit ?

app.MapStaticAssets();

// Personne 3 : la route personnalisée produit/{code} se met ici, AVANT la route par défaut.

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages()
   .WithStaticAssets();

app.Run();
