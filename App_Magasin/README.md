# App_Magasin : Gestion d'un magasin

Projet ASP.NET Core MVC (.NET 10) avec Entity Framework Core, ASP.NET Core Identity et SQL Server.

Modules : stocks (produits, alertes de rupture), ventes (factures, commandes clients), achats (commandes fournisseurs, réceptions, retours et remboursements), et employés avec niveaux d'accès selon le rôle.

## Installation après un clone

1. Ouvrir SSMS sur `(localdb)\MSSQLLocalDB` et exécuter `Database/BD_Magasin.sql`.
2. Dans Visual Studio, ouvrir la Console du Gestionnaire de package et lancer :
   ```
   Update-Database -Context MagasinIdentityContext
   ```
3. Lancer le projet (F5). Les rôles et les comptes de test sont créés au premier démarrage.

## Comptes de test

Le mot de passe est le même pour les trois comptes : `Magasin@2026`.

| Email | Rôle |
|---|---|
| admin@magasin.ma | Admin |
| vendeur@magasin.ma | Vendeur |
| magasinier@magasin.ma | Magasinier |

## Rôles et accès

| Rôle | Accès |
|---|---|
| Admin (gérant) | Tout, plus la gestion des employés |
| Vendeur | Clients, ventes, factures, commandes clients ; produits en lecture seule |
| Magasinier | Produits, catégories, alertes, fournisseurs, commandes fournisseurs, retours |

Un compte créé par la page Inscription n'a aucun rôle, donc aucun accès, tant que l'Admin ne lui en attribue pas un (menu Employés).

## Architecture

- `MagasinContext` (dossier `Models/`) : tables métier, **Database First**, généré par `Scaffold-DbContext` depuis `BD_Magasin`.
- `MagasinIdentityContext` (dossier `Data/`) : comptes et rôles, **Code First**, migrations Identity.
- Une seule base `BD_Magasin` et une seule chaîne de connexion `MagasinConnection` (`appsettings.json`).

## Règles d'équipe

- Branches : `main` reste stable ; chacun travaille sur `p1-socle`, `p2-ventes` ou `p3-stocks`, et on fusionne seulement quand le projet compile.
- `Database/BD_Magasin.sql`, `Program.cs`, `appsettings.json` et `_Layout.cshtml` appartiennent à la Personne 1 : les autres y ajoutent leur ligne dans un petit commit séparé.
- Ne pas modifier à la main les classes de `Models/` : le scaffold suivant les écrase. Mettre les ajouts dans un fichier `partial` à part.
- Commande de scaffold (toujours avec `-Tables`, sinon les tables `AspNet*` entrent dans `MagasinContext`) :
  ```
  Scaffold-DbContext "Server=(localdb)\MSSQLLocalDB;Database=BD_Magasin;Trusted_Connection=True;TrustServerCertificate=True;" Microsoft.EntityFrameworkCore.SqlServer -OutputDir Models -Context MagasinContext -DataAnnotations -NoOnConfiguring -Force -Tables Categorie,Produit,Fournisseur,CommandeFournisseur,LigneCommandeFournisseur,Reception,Retour,Client,Vente,LigneVente,Facture,CommandeClient,LigneCommandeClient
  ```
- Après un `git pull` qui modifie le script SQL : relancer le script, puis `Update-Database -Context MagasinIdentityContext`.
