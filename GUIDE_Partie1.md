# Partie 1 : base de données, employés et sécurité

Guide pas à pas pour la Personne 1 du projet « Gestion d'un Magasin » (App_Magasin, ASP.NET Core MVC .NET 10).

Le dossier `App_Magasin` du zip a la même structure que ton projet Visual Studio : chaque fichier se copie au même endroit. Suis les étapes dans l'ordre, car chaque étape a besoin de la précédente pour compiler.

## Ce que tu livres

| Tâche | Fichiers | Atelier |
|---|---|---|
| Base BD_Magasin (13 tables + données de test) | `Database/BD_Magasin.sql` | 3 (Database First), 4 |
| Connexion du projet à la base | `appsettings.json`, `Program.cs`, `Models/` généré par Scaffold-DbContext | 4 |
| Comptes des employés (Code First) | `Data/ApplicationUser.cs`, `Data/MagasinIdentityContext.cs`, migration InitIdentity | 3 (Code First), 5 |
| Inscription, connexion, déconnexion | Pages Identity, `Views/Shared/_LoginPartial.cshtml` | 5 |
| Rôles Admin, Vendeur, Magasinier | `Data/RolesMagasin.cs`, `Data/DonneesInitiales.cs`, menu dans `_Layout.cshtml` | 5 |
| Gestion des employés | `Controllers/EmployesController.cs`, `ViewModels/`, `Views/Employes/` | 2 (GET/POST écrits à la main), 5 |
| Accueil avec tableau de bord par rôle | `Controllers/HomeController.cs`, `Views/Home/Index.cshtml` | 4 |

Les noms suivent le document de répartition : `MagasinContext` pour le métier, `MagasinIdentityContext` pour Identity, et `ApplicationUser` avec Nom, Prénom, Poste et DateEmbauche. Le téléphone utilise `PhoneNumber`, qui existe déjà dans Identity.

## Étape 1 : créer le projet

Dans Visual Studio : **Créer un projet → Application web ASP.NET Core (Modèle-Vue-Contrôleur)**.

- Nom : `App_Magasin`
- Framework : **.NET 10**
- Type d'authentification : **Aucun** (Identity est ajouté à l'étape 6, comme à l'atelier 5)
- Configurer pour HTTPS : coché

## Étape 2 : installer les packages

**Outils → Gestionnaire de package NuGet → Console du Gestionnaire de package**, puis :

```
Install-Package Microsoft.EntityFrameworkCore.SqlServer
Install-Package Microsoft.EntityFrameworkCore.Tools
Install-Package Microsoft.EntityFrameworkCore.Design
Install-Package Microsoft.AspNetCore.Identity.EntityFrameworkCore
Install-Package Microsoft.AspNetCore.Identity.UI
Install-Package Microsoft.VisualStudio.Web.CodeGeneration.Design
```

Ouvre ensuite le `.csproj` (double-clic sur le projet) : toutes les versions doivent commencer par **10.** Si une version est différente, corrige-la dans **Gérer les packages NuGet**.

## Étape 3 : créer la base (Database First)

1. Dans l'Explorateur de fichiers, copie le dossier `Database` du zip dans le dossier de ton projet, à côté de `Program.cs`. Le script sera ainsi dans GitHub.
2. Ouvre **SSMS** et connecte-toi au serveur `(localdb)\MSSQLLocalDB`.
3. **Fichier → Ouvrir → Fichier** : choisis `BD_Magasin.sql`, puis clique sur **Exécuter** (F5).
4. Deux résultats s'affichent : le nombre de lignes par table et 5 produits en alerte (2 en rupture, 3 en stock faible).

Le script peut être relancé autant de fois que nécessaire : il recrée seulement les tables métier et ne touche pas aux comptes Identity.

## Étape 4 : générer les modèles (Scaffold-DbContext)

Dans la Console du Gestionnaire de package, colle cette commande en **une seule ligne** :

```
Scaffold-DbContext "Server=(localdb)\MSSQLLocalDB;Database=BD_Magasin;Trusted_Connection=True;TrustServerCertificate=True;" Microsoft.EntityFrameworkCore.SqlServer -OutputDir Models -Context MagasinContext -DataAnnotations -NoOnConfiguring -Force -Tables Categorie,Produit,Fournisseur,CommandeFournisseur,LigneCommandeFournisseur,Reception,Retour,Client,Vente,LigneVente,Facture,CommandeClient,LigneCommandeClient
```

Résultat : 13 classes et `MagasinContext.cs` dans `Models/`.

- `-NoOnConfiguring` : la chaîne de connexion n'est pas écrite en dur dans le contexte. Elle vient d'`appsettings.json` via `Program.cs`.
- `-Tables` : la liste empêche les tables `AspNet*` d'Identity d'entrer dans `MagasinContext` lors des prochains scaffolds.
- `-DataAnnotations` : ajoute `[StringLength]` et d'autres attributs, ce qui donne une validation automatique dans les formulaires générés.

## Étape 5 : connexion et Identity

Copie depuis le zip, en remplaçant les fichiers existants :

- `appsettings.json`
- `Program.cs`
- le dossier `Data/` complet (5 fichiers)

Ensuite, lance **Générer → Générer la solution** (Ctrl+Maj+B). Il doit y avoir **0 erreur**.

## Étape 6 : pages Identity (atelier 5)

Clic droit sur le projet → **Ajouter → Nouvel élément généré automatiquement → Identité → Ajouter**.

- Page de disposition : `~/Views/Shared/_Layout.cshtml`
- Fichiers à cocher : `Account\AccessDenied`, `Account\Lockout`, `Account\Login`, `Account\Logout`, `Account\Register`
- Classe DbContext : choisis **MagasinIdentityContext** dans la liste. Ne clique **pas** sur le bouton + : le contexte existe déjà.
- Clique sur **Ajouter**.

Après la génération :

1. **Contrôle `Program.cs` et `appsettings.json`.** Si Visual Studio a ajouté un deuxième `AddDbContext`, un deuxième `AddDefaultIdentity` ou une deuxième chaîne de connexion, recopie mes deux fichiers.
2. **Remplace** les fichiers `Login.cshtml`, `Register.cshtml`, `AccessDenied.cshtml` et `Lockout.cshtml` de `Areas/Identity/Pages/Account/` par ceux du zip (versions en français). Ne touche pas aux fichiers `.cshtml.cs`.
3. Facultatif : dans `Login.cshtml.cs`, remplace `"Invalid login attempt."` par `"Email ou mot de passe incorrect."`.
4. Si un fichier `.cshtml.cs` généré contient `IdentityUser` au lieu d'`ApplicationUser`, remplace-le partout dans `Areas/Identity` et ajoute `using App_Magasin.Data;`. Sinon, la page plante au chargement.

## Étape 7 : migration Identity (Code First)

```
Add-Migration InitIdentity -Context MagasinIdentityContext
Update-Database -Context MagasinIdentityContext
```

Dans SSMS, rafraîchis BD_Magasin : les tables `AspNetUsers`, `AspNetRoles`, `AspNetUserRoles` (etc.) apparaissent. `AspNetUsers` contient les colonnes **Nom, Prenom, Poste, DateEmbauche** : c'est la partie Code First.

## Étape 8 : copier le reste du code

Depuis le zip, en remplaçant les fichiers existants :

- `Controllers/HomeController.cs` et `Controllers/EmployesController.cs`
- le dossier `ViewModels/` (3 fichiers)
- `Views/_ViewImports.cshtml`
- `Views/Shared/_Layout.cshtml`, `Views/Shared/_LoginPartial.cshtml` et `Views/Shared/_Messages.cshtml`
- `Views/Home/Index.cshtml`
- le dossier `Views/Employes/` (5 fichiers)

Lance ensuite **Générer la solution** : il doit y avoir 0 erreur.

## Étape 9 : tester (F5)

Au premier démarrage, l'application crée les 3 rôles et un compte de test par rôle. Le mot de passe est le même pour les trois : **Magasin@2026**.

| Email | Rôle | Ce que montre le menu |
|---|---|---|
| admin@magasin.ma | Admin | Ventes, Stock, Achats, Employés |
| vendeur@magasin.ma | Vendeur | Ventes, Stock (Produits) |
| magasinier@magasin.ma | Magasinier | Stock, Achats |

Scénarios à tester (prends des captures pour le rapport) :

1. **Connexion admin** : l'accueil affiche le tableau de bord (ventes du jour, 5 produits en alerte, comptes employés) et le menu complet.
2. **Ajout d'un employé** : dans Employés → Nouvel employé, crée par exemple un magasinier. Déconnecte-toi, puis reconnecte-toi avec ce compte : seul le menu Stock/Achats apparaît.
3. **Inscription** : déconnecté, crée un compte avec Inscription. L'accueil indique « pas encore de rôle ». Reconnecte-toi en admin : un bandeau signale le compte sans rôle. Clique sur **Attribuer un rôle**, complète les informations et choisis Vendeur.
4. **Modification du rôle** : passe un employé de Vendeur à Magasinier. Dans la minute, il est déconnecté et retrouve ses nouveaux accès à la reconnexion.
5. **Désactivation** : désactive un compte. Il ne peut plus se connecter (page « Lockout »).
6. **Accès refusé** : connecté en vendeur, tape `/Employes` dans l'adresse. La page « Accès refusé » s'affiche.
7. **Protection de l'admin** : sur ta propre fiche, tu ne peux ni retirer ton rôle Admin ni te désactiver.

Les liens Ventes, Stock et Achats donnent une erreur 404 tant que les Personnes 2 et 3 n'ont pas créé leurs contrôleurs. C'est normal.

## Étape 10 : GitHub

1. Dans Visual Studio : **Git → Créer un dépôt Git → GitHub**. Connecte-toi, nomme le dépôt `App_Magasin`, coche **Privé**, puis clique sur **Créer et pousser**. Visual Studio ajoute lui-même le `.gitignore` (qui exclut `bin/`, `obj/` et `.vs/`).
2. Copie le `README.md` du zip à la racine du dépôt (le dossier qui contient le `.sln`), en remplaçant celui qui existe s'il y en a un. Fais un commit « Socle : base, Identity, rôles, employés », puis un push.
3. Sur github.com, ouvre le dépôt : **Settings → Collaborators → Add people**, puis ajoute les comptes GitHub des Personnes 2 et 3.
4. Les deux autres clonent le dépôt (**Git → Cloner un dépôt**) et créent leur branche : `p2-ventes` et `p3-stocks`.

Vérifie que le dossier `Migrations/` et `Database/BD_Magasin.sql` sont bien dans le commit : les autres en ont besoin.

## Message à envoyer aux Personnes 2 et 3

> Le socle est sur GitHub. Après le clone :
> 1. Exécutez `Database/BD_Magasin.sql` dans SSMS sur `(localdb)\MSSQLLocalDB`.
> 2. Dans la Console du Gestionnaire de package, lancez `Update-Database -Context MagasinIdentityContext`.
> 3. Lancez le projet (F5). Comptes de test : admin@, vendeur@ et magasinier@magasin.ma, mot de passe `Magasin@2026`.
>
> Règles :
> - Le contexte s'appelle `MagasinContext` et les modèles sont dans `Models/`. Ne modifiez pas ces classes à la main : le prochain scaffold les écrase. Pour une table ou une colonne en plus, demandez-moi : je modifie le script et je relance le scaffold.
> - Les propriétés de navigation s'appellent `IdCategorieNavigation`, `IdClientNavigation`, etc. (les colonnes commencent par `Id`).
> - Si `ModelState.IsValid` est faux avec « The IdCategorieNavigation field is required » dans un Create ou Edit généré, ajoutez `ModelState.Remove("IdCategorieNavigation");` avant le test.
> - Protégez vos contrôleurs avec `using App_Magasin.Data;` et `using Microsoft.AspNetCore.Authorization;` :
>   - Clients, Ventes, Factures, CommandesClients : `[Authorize(Roles = RolesMagasin.AdminVendeur)]`
>   - Produits : `[Authorize(Roles = RolesMagasin.Personnel)]` sur la classe, et `[Authorize(Roles = RolesMagasin.AdminMagasinier)]` sur Create, Edit, Delete et Alertes (le vendeur voit les produits sans les modifier)
>   - Categories, Fournisseurs, CommandesFournisseurs, Retours : `[Authorize(Roles = RolesMagasin.AdminMagasinier)]`
> - Le menu pointe déjà vers ces contrôleurs : gardez ces noms, ou dites-moi d'adapter le menu.
> - Vente.Vendeur = `User.Identity!.Name` (l'email du vendeur connecté).
> - Les prix sont HT, avec une TVA de 20 %. Vente.MontantTotal est le total HT. La facture contient MontantHT, TVA (le montant) et MontantTTC.
> - Pour afficher un message après une action : `TempData["Succes"] = "..."` (ou `TempData["Erreur"]`) dans le contrôleur et `<partial name="_Messages" />` dans la vue.
> - `Program.cs`, `appsettings.json` et `_Layout.cshtml` sont à moi : pour y ajouter une ligne (le StockService, la route `produit/{code}`, le badge d'alertes), faites un petit commit séparé. J'ai laissé un commentaire à l'endroit prévu.

## Dépannage

| Message | Cause et solution |
|---|---|
| `Invalid object name 'AspNetRoles'` au démarrage | La migration n'a pas été appliquée : lance `Update-Database -Context MagasinIdentityContext`. |
| `Cannot open database "BD_Magasin"` | Le script SQL n'a pas été exécuté, ou pas sur `(localdb)\MSSQLLocalDB`. |
| `Build failed` pendant Scaffold-DbContext ou Add-Migration | Le projet doit compiler avant ces commandes : corrige d'abord les erreurs de la liste. |
| Warning NuGet (vulnérabilité) qui bloque la migration | Comme dans Atelier4 : ajoute `<NuGetAudit>false</NuGetAudit>` dans le `<PropertyGroup>` du `.csproj`. |
| `Unable to resolve service for type SignInManager<IdentityUser>` | Une page Identity utilise encore `IdentityUser` : remplace-le par `ApplicationUser` (étape 6, point 4). |
| `Scheme already exists: Identity.Application` | Identity est enregistré deux fois dans `Program.cs` : recopie mon `Program.cs`. |
| `More than one DbContext was found` | Ajoute `-Context MagasinIdentityContext` à la commande. |
| Les tables `AspNet*` apparaissent dans `Models/` | Le scaffold a été lancé sans `-Tables` : supprime ces classes et relance la commande de l'étape 4. |

## Pour ta partie du rapport

- **Database First (atelier 3)** : script SQL avec clés étrangères et contraintes CHECK (stock jamais négatif, statuts limités), puis génération des classes par `Scaffold-DbContext`.
- **Code First (atelier 3)** : la classe `ApplicationUser` étend `IdentityUser`, et la migration `InitIdentity` crée ses colonnes dans `AspNetUsers`.
- **Deux contextes, une base (ateliers 4 et 5)** : `MagasinContext` et `MagasinIdentityContext` partagent la chaîne `MagasinConnection` d'`appsettings.json` et sont injectés dans les contrôleurs.
- **Identity (atelier 5)** : Register, Login, Logout, `_LoginPartial` (« Bonjour [prénom] » et le rôle).
- **Niveaux d'accès** : `[Authorize(Roles = ...)]` côté serveur, et un menu filtré avec `User.IsInRole` côté affichage. Cacher un lien ne suffit pas, c'est l'attribut qui protège la page.
- **Employés** : un employé est un compte avec un seul rôle. On le désactive (verrouillage du compte) au lieu de le supprimer, pour garder l'historique des ventes. Un changement de rôle s'applique en moins d'une minute grâce au security stamp.
