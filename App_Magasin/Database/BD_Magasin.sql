/* =====================================================================
   BD_Magasin : script de création (Personne 1)
   Projet « Gestion d'un Magasin » : App_Magasin, ASP.NET Core MVC .NET 10
   ---------------------------------------------------------------------
   À exécuter dans SSMS, connecté à (localdb)\MSSQLLocalDB.

   - Crée la base si elle n'existe pas.
   - Supprime puis recrée UNIQUEMENT les tables métier : les tables
     AspNet* d'Identity (comptes, rôles) ne sont pas touchées.
   - Remet des données de test (les Id repartent de 1).

   Conventions pour toute l'équipe :
   - Les prix sont HORS TAXE (HT). TVA = 20 %.
   - Vente.MontantTotal = total HT de la vente (somme des lignes).
   - Facture : MontantHT = Vente.MontantTotal, TVA = 20 % du HT,
     MontantTTC = MontantHT + TVA.
   - Vente.Vendeur = User.Identity.Name (email du vendeur connecté).
   - Produit en alerte : Quantite <= SeuilAlerte (rupture si Quantite = 0).
   - Une table ou une colonne en plus ? On modifie CE script (Personne 1),
     on le relance, puis on relance Scaffold-DbContext.
   ===================================================================== */

USE master;
GO

IF DB_ID(N'BD_Magasin') IS NULL
    CREATE DATABASE BD_Magasin;
GO

USE BD_Magasin;
GO

/* ---------- Suppression des tables métier (ordre inverse des clés) --- */
DROP TABLE IF EXISTS Retour;
DROP TABLE IF EXISTS Reception;
DROP TABLE IF EXISTS LigneCommandeFournisseur;
DROP TABLE IF EXISTS CommandeFournisseur;
DROP TABLE IF EXISTS LigneCommandeClient;
DROP TABLE IF EXISTS CommandeClient;
DROP TABLE IF EXISTS Facture;
DROP TABLE IF EXISTS LigneVente;
DROP TABLE IF EXISTS Vente;
DROP TABLE IF EXISTS Client;
DROP TABLE IF EXISTS Produit;
DROP TABLE IF EXISTS Fournisseur;
DROP TABLE IF EXISTS Categorie;
GO

/* =====================================================================
   1. STOCKS (Personne 3)
   ===================================================================== */

CREATE TABLE Categorie (
    IdCategorie  INT IDENTITY(1,1) CONSTRAINT PK_Categorie PRIMARY KEY,
    Libelle      NVARCHAR(50) NOT NULL CONSTRAINT UQ_Categorie_Libelle UNIQUE
);

CREATE TABLE Produit (
    IdProduit    INT IDENTITY(1,1) CONSTRAINT PK_Produit PRIMARY KEY,
    Code         NVARCHAR(20)  NOT NULL CONSTRAINT UQ_Produit_Code UNIQUE,
    Nom          NVARCHAR(100) NOT NULL,
    Description  NVARCHAR(500) NULL,
    PrixAchat    DECIMAL(10,2) NOT NULL CONSTRAINT CK_Produit_PrixAchat   CHECK (PrixAchat >= 0),
    PrixVente    DECIMAL(10,2) NOT NULL CONSTRAINT CK_Produit_PrixVente   CHECK (PrixVente >= 0),
    Quantite     INT           NOT NULL CONSTRAINT CK_Produit_Quantite    CHECK (Quantite >= 0),
    SeuilAlerte  INT           NOT NULL CONSTRAINT CK_Produit_SeuilAlerte CHECK (SeuilAlerte >= 0),
    IdCategorie  INT           NOT NULL
        CONSTRAINT FK_Produit_Categorie REFERENCES Categorie(IdCategorie)
);

/* =====================================================================
   2. ACHATS (Personne 3)
   ===================================================================== */

CREATE TABLE Fournisseur (
    IdFournisseur INT IDENTITY(1,1) CONSTRAINT PK_Fournisseur PRIMARY KEY,
    Nom           NVARCHAR(100) NOT NULL,
    Telephone     NVARCHAR(20)  NULL,
    Email         NVARCHAR(100) NULL,
    Adresse       NVARCHAR(200) NULL
);

CREATE TABLE CommandeFournisseur (
    IdCommande    INT IDENTITY(1,1) CONSTRAINT PK_CommandeFournisseur PRIMARY KEY,
    DateCommande  DATETIME2     NOT NULL,
    IdFournisseur INT           NOT NULL
        CONSTRAINT FK_CommandeFournisseur_Fournisseur REFERENCES Fournisseur(IdFournisseur),
    Statut        NVARCHAR(20)  NOT NULL
        CONSTRAINT CK_CommandeFournisseur_Statut
        CHECK (Statut IN (N'En attente', N'Partiellement reçue', N'Reçue', N'Annulée'))
);

CREATE TABLE LigneCommandeFournisseur (
    IdLigne           INT IDENTITY(1,1) CONSTRAINT PK_LigneCommandeFournisseur PRIMARY KEY,
    IdCommande        INT           NOT NULL
        CONSTRAINT FK_LigneCommandeFournisseur_Commande
        REFERENCES CommandeFournisseur(IdCommande) ON DELETE CASCADE,
    IdProduit         INT           NOT NULL
        CONSTRAINT FK_LigneCommandeFournisseur_Produit REFERENCES Produit(IdProduit),
    QuantiteCommandee INT           NOT NULL CONSTRAINT CK_LCF_QuantiteCommandee CHECK (QuantiteCommandee > 0),
    QuantiteRecue     INT           NOT NULL CONSTRAINT CK_LCF_QuantiteRecue     CHECK (QuantiteRecue >= 0),
    PrixUnitaire      DECIMAL(10,2) NOT NULL CONSTRAINT CK_LCF_PrixUnitaire      CHECK (PrixUnitaire >= 0),
    CONSTRAINT CK_LCF_RecuInferieurCommande CHECK (QuantiteRecue <= QuantiteCommandee)
);

CREATE TABLE Reception (
    IdReception   INT IDENTITY(1,1) CONSTRAINT PK_Reception PRIMARY KEY,
    IdCommande    INT           NOT NULL
        CONSTRAINT FK_Reception_Commande REFERENCES CommandeFournisseur(IdCommande),
    DateReception DATETIME2     NOT NULL,
    Remarque      NVARCHAR(300) NULL
);

CREATE TABLE Retour (
    IdRetour         INT IDENTITY(1,1) CONSTRAINT PK_Retour PRIMARY KEY,
    IdCommande       INT           NOT NULL
        CONSTRAINT FK_Retour_Commande REFERENCES CommandeFournisseur(IdCommande),
    IdProduit        INT           NOT NULL
        CONSTRAINT FK_Retour_Produit REFERENCES Produit(IdProduit),
    Quantite         INT           NOT NULL CONSTRAINT CK_Retour_Quantite CHECK (Quantite > 0),
    Motif            NVARCHAR(300) NOT NULL,
    DateRetour       DATETIME2     NOT NULL,
    MontantRembourse DECIMAL(10,2) NULL CONSTRAINT CK_Retour_Montant CHECK (MontantRembourse >= 0),
    Statut           NVARCHAR(20)  NOT NULL
        CONSTRAINT CK_Retour_Statut CHECK (Statut IN (N'Demandé', N'Remboursé'))
);

/* =====================================================================
   3. VENTES (Personne 2)
   ===================================================================== */

CREATE TABLE Client (
    IdClient   INT IDENTITY(1,1) CONSTRAINT PK_Client PRIMARY KEY,
    Nom        NVARCHAR(50)  NOT NULL,
    Prenom     NVARCHAR(50)  NOT NULL,
    Telephone  NVARCHAR(20)  NULL,
    Email      NVARCHAR(100) NULL,
    Adresse    NVARCHAR(200) NULL
);

CREATE TABLE Vente (
    IdVente      INT IDENTITY(1,1) CONSTRAINT PK_Vente PRIMARY KEY,
    DateVente    DATETIME2     NOT NULL,
    IdClient     INT           NULL      -- NULL = client de passage
        CONSTRAINT FK_Vente_Client REFERENCES Client(IdClient),
    Vendeur      NVARCHAR(256) NOT NULL, -- User.Identity.Name
    MontantTotal DECIMAL(10,2) NOT NULL CONSTRAINT CK_Vente_MontantTotal CHECK (MontantTotal >= 0)
);

CREATE TABLE LigneVente (
    IdLigne      INT IDENTITY(1,1) CONSTRAINT PK_LigneVente PRIMARY KEY,
    IdVente      INT           NOT NULL
        CONSTRAINT FK_LigneVente_Vente REFERENCES Vente(IdVente) ON DELETE CASCADE,
    IdProduit    INT           NOT NULL
        CONSTRAINT FK_LigneVente_Produit REFERENCES Produit(IdProduit),
    Quantite     INT           NOT NULL CONSTRAINT CK_LigneVente_Quantite     CHECK (Quantite > 0),
    PrixUnitaire DECIMAL(10,2) NOT NULL CONSTRAINT CK_LigneVente_PrixUnitaire CHECK (PrixUnitaire >= 0)
);

CREATE TABLE Facture (
    IdFacture     INT IDENTITY(1,1) CONSTRAINT PK_Facture PRIMARY KEY,
    NumeroFacture NVARCHAR(20)  NOT NULL CONSTRAINT UQ_Facture_Numero UNIQUE,  -- FAC-2026-0001
    DateFacture   DATETIME2     NOT NULL,
    IdVente       INT           NOT NULL
        CONSTRAINT FK_Facture_Vente REFERENCES Vente(IdVente) ON DELETE CASCADE,
    MontantHT     DECIMAL(10,2) NOT NULL,
    TVA           DECIMAL(10,2) NOT NULL,  -- montant de la TVA (20 % du HT)
    MontantTTC    DECIMAL(10,2) NOT NULL,
    CONSTRAINT UQ_Facture_Vente UNIQUE (IdVente)  -- une facture par vente
);

CREATE TABLE CommandeClient (
    IdCommandeClient INT IDENTITY(1,1) CONSTRAINT PK_CommandeClient PRIMARY KEY,
    DateCommande     DATETIME2     NOT NULL,
    IdClient         INT           NOT NULL
        CONSTRAINT FK_CommandeClient_Client REFERENCES Client(IdClient),
    Statut           NVARCHAR(20)  NOT NULL
        CONSTRAINT CK_CommandeClient_Statut CHECK (Statut IN (N'En attente', N'Validée', N'Annulée')),
    MontantTotal     DECIMAL(10,2) NOT NULL CONSTRAINT CK_CommandeClient_MontantTotal CHECK (MontantTotal >= 0),
    IdVente          INT           NULL      -- rempli quand un vendeur valide la commande
        CONSTRAINT FK_CommandeClient_Vente REFERENCES Vente(IdVente) ON DELETE SET NULL
);

CREATE TABLE LigneCommandeClient (
    IdLigne          INT IDENTITY(1,1) CONSTRAINT PK_LigneCommandeClient PRIMARY KEY,
    IdCommandeClient INT           NOT NULL
        CONSTRAINT FK_LigneCommandeClient_Commande
        REFERENCES CommandeClient(IdCommandeClient) ON DELETE CASCADE,
    IdProduit        INT           NOT NULL
        CONSTRAINT FK_LigneCommandeClient_Produit REFERENCES Produit(IdProduit),
    Quantite         INT           NOT NULL CONSTRAINT CK_LCC_Quantite     CHECK (Quantite > 0),
    PrixUnitaire     DECIMAL(10,2) NOT NULL CONSTRAINT CK_LCC_PrixUnitaire CHECK (PrixUnitaire >= 0)
);
GO

/* =====================================================================
   DONNÉES DE TEST
   ===================================================================== */

-- Catégories : Id 1 à 6
INSERT INTO Categorie (Libelle) VALUES
(N'Ordinateurs'), (N'Téléphones'), (N'Accessoires'),
(N'Stockage'), (N'Imprimantes'), (N'Réseau');

-- Produits : Id 1 à 17
-- En alerte : PRD-002, PRD-008, PRD-015 (stock faible) ; PRD-005, PRD-012 (rupture)
INSERT INTO Produit (Code, Nom, Description, PrixAchat, PrixVente, Quantite, SeuilAlerte, IdCategorie) VALUES
(N'PRD-001', N'PC portable 15,6" Core i5 16 Go',  N'SSD 512 Go, Windows 11',          5200.00, 6490.00,  8,  3, 1),
(N'PRD-002', N'PC portable 14" Core i7 16 Go',    N'SSD 1 To, écran Full HD',         7800.00, 9290.00,  2,  3, 1),
(N'PRD-003', N'PC de bureau Core i3 + écran 22"', N'8 Go de RAM, SSD 256 Go',         4100.00, 4990.00,  5,  2, 1),
(N'PRD-004', N'Smartphone 6,5" 128 Go',           N'Double SIM, 4G',                  1900.00, 2490.00, 15,  5, 2),
(N'PRD-005', N'Smartphone 6,7" 256 Go',           N'Double SIM, 5G',                  3600.00, 4390.00,  0,  3, 2),
(N'PRD-006', N'Téléphone fixe sans fil',          N'Répondeur intégré',                180.00,  290.00,  7,  2, 2),
(N'PRD-007', N'Souris sans fil',                  N'Récepteur USB',                     60.00,  119.00, 40, 10, 3),
(N'PRD-008', N'Clavier AZERTY USB',               NULL,                                 90.00,  169.00,  4,  8, 3),
(N'PRD-009', N'Casque audio Bluetooth',           N'Réduction de bruit',               250.00,  399.00, 12,  4, 3),
(N'PRD-010', N'Chargeur USB-C 65 W',              NULL,                                120.00,  229.00, 20,  5, 3),
(N'PRD-011', N'Clé USB 64 Go',                    N'USB 3.0',                           45.00,   89.00, 60, 15, 4),
(N'PRD-012', N'Disque dur externe 1 To',          N'USB 3.0, 2,5 pouces',              420.00,  599.00,  0,  4, 4),
(N'PRD-013', N'SSD interne 512 Go',               N'Format 2,5 pouces, SATA',          330.00,  489.00,  9,  4, 4),
(N'PRD-014', N'Imprimante jet d''encre couleur',  N'Wi-Fi, recto verso',               650.00,  899.00,  6,  2, 5),
(N'PRD-015', N'Cartouche d''encre noire',         NULL,                                110.00,  179.00,  3, 10, 5),
(N'PRD-016', N'Routeur Wi-Fi 6',                  N'4 ports Ethernet',                 480.00,  699.00, 10,  3, 6),
(N'PRD-017', N'Câble réseau RJ45 5 m',            N'Catégorie 6',                       25.00,   49.00, 50, 10, 6);

-- Fournisseurs : Id 1 à 4 (noms inventés)
INSERT INTO Fournisseur (Nom, Telephone, Email, Adresse) VALUES
(N'InfoDistrib Maroc',  N'0522000101', N'contact@infodistrib.exemple.ma', N'Zone industrielle Aïn Sebaâ, Casablanca'),
(N'Atlas Accessoires',  N'0537000202', N'ventes@atlas-acc.exemple.ma',    N'Avenue Hassan II, Rabat'),
(N'Stock Data SARL',    N'0539000303', N'commandes@stockdata.exemple.ma', N'Zone franche, Tanger'),
(N'Réseau Plus',        N'0524000404', N'info@reseauplus.exemple.ma',     N'Quartier industriel Sidi Ghanem, Marrakech');

-- Commandes fournisseurs : Id 1 à 4
INSERT INTO CommandeFournisseur (DateCommande, IdFournisseur, Statut) VALUES
('2026-11-20T09:30:00', 1, N'Reçue'),
('2026-12-02T10:00:00', 2, N'Partiellement reçue'),
('2026-12-12T14:15:00', 1, N'En attente'),
('2026-12-05T11:45:00', 4, N'Annulée');

INSERT INTO LigneCommandeFournisseur (IdCommande, IdProduit, QuantiteCommandee, QuantiteRecue, PrixUnitaire) VALUES
(1,  1,  5,  5, 5200.00),
(1,  3,  3,  3, 4100.00),
(2,  7, 30, 30,   60.00),
(2,  8, 20,  0,   90.00),   -- claviers pas encore livrés
(2, 10, 10, 10,  120.00),
(3,  5, 10,  0, 3600.00),
(3,  2,  5,  0, 7800.00),
(4, 16,  5,  0,  480.00);

INSERT INTO Reception (IdCommande, DateReception, Remarque) VALUES
(1, '2026-11-25T15:00:00', N'Livraison complète'),
(2, '2026-12-06T09:20:00', N'Claviers en rupture chez le fournisseur, livraison plus tard');

INSERT INTO Retour (IdCommande, IdProduit, Quantite, Motif, DateRetour, MontantRembourse, Statut) VALUES
(1, 1, 1, N'Écran défectueux à la réception',     '2026-11-27T10:00:00', 5200.00, N'Remboursé'),
(2, 7, 2, N'Souris qui ne fonctionnent pas',       '2026-12-08T16:30:00', NULL,    N'Demandé');

-- Clients : Id 1 à 6 (personnes inventées)
INSERT INTO Client (Nom, Prenom, Telephone, Email, Adresse) VALUES
(N'Amrani',   N'Youssef', N'0600000001', N'youssef.amrani@exemple.com', N'Agdal, Rabat'),
(N'El Idrissi', N'Salma', N'0600000002', N'salma.elidrissi@exemple.com', N'Hay Riad, Rabat'),
(N'Bennis',   N'Omar',    N'0600000003', N'omar.bennis@exemple.com',    N'Tabriquet, Salé'),
(N'Chraibi',  N'Imane',   N'0600000004', NULL,                          N'Centre-ville, Témara'),
(N'Lahlou',   N'Mehdi',   N'0600000005', N'mehdi.lahlou@exemple.com',   N'Hassan, Rabat'),
(N'Ziani',    N'Kenza',   N'0600000006', N'kenza.ziani@exemple.com',    NULL);

-- Ventes : Id 1 à 5 (le total est calculé juste après à partir des lignes)
-- La vente 5 est datée d'aujourd'hui pour le tableau de bord.
INSERT INTO Vente (DateVente, IdClient, Vendeur, MontantTotal) VALUES
('2026-12-01T10:15:00', 1,    N'vendeur@magasin.ma', 0),
('2026-12-03T16:40:00', 2,    N'vendeur@magasin.ma', 0),
('2026-12-07T11:05:00', NULL, N'admin@magasin.ma',   0),
('2026-12-10T15:20:00', 3,    N'vendeur@magasin.ma', 0),
(DATEADD(HOUR, 10, CAST(CAST(GETDATE() AS DATE) AS DATETIME2)), 4, N'vendeur@magasin.ma', 0);

INSERT INTO LigneVente (IdVente, IdProduit, Quantite, PrixUnitaire) VALUES
(1,  1, 1, 6490.00),
(1,  7, 1,  119.00),
(2,  4, 2, 2490.00),
(2, 10, 2,  229.00),
(3, 11, 3,   89.00),
(3, 17, 2,   49.00),
(4, 14, 1,  899.00),
(4, 15, 2,  179.00),
(5,  9, 1,  399.00),
(5, 13, 1,  489.00);

UPDATE v SET MontantTotal = t.Total
FROM Vente v
JOIN (SELECT IdVente, SUM(Quantite * PrixUnitaire) AS Total
      FROM LigneVente GROUP BY IdVente) t ON t.IdVente = v.IdVente;

-- Une facture par vente : FAC-2026-0001 ...
INSERT INTO Facture (NumeroFacture, DateFacture, IdVente, MontantHT, TVA, MontantTTC)
SELECT CONCAT(N'FAC-2026-', RIGHT(CONCAT(N'000', IdVente), 4)),
       DateVente,
       IdVente,
       MontantTotal,
       ROUND(MontantTotal * 0.20, 2),
       MontantTotal + ROUND(MontantTotal * 0.20, 2)
FROM Vente
ORDER BY IdVente;

-- Commandes clients : Id 1 à 3 (la 3 a été validée et a donné la vente 4)
INSERT INTO CommandeClient (DateCommande, IdClient, Statut, MontantTotal, IdVente) VALUES
('2026-12-11T18:00:00', 5, N'En attente', 0, NULL),
('2026-12-09T12:30:00', 6, N'Annulée',    0, NULL),
('2026-12-10T09:00:00', 3, N'Validée',    0, 4);

INSERT INTO LigneCommandeClient (IdCommandeClient, IdProduit, Quantite, PrixUnitaire) VALUES
(1, 16, 1, 699.00),
(1, 17, 1,  49.00),
(2,  6, 1, 290.00),
(3, 14, 1, 899.00),
(3, 15, 2, 179.00);

UPDATE c SET MontantTotal = t.Total
FROM CommandeClient c
JOIN (SELECT IdCommandeClient, SUM(Quantite * PrixUnitaire) AS Total
      FROM LigneCommandeClient GROUP BY IdCommandeClient) t ON t.IdCommandeClient = c.IdCommandeClient;
GO

/* ---------- Vérification : nombre de lignes par table --------------- */
SELECT 'Categorie' AS TableMetier, COUNT(*) AS NbLignes FROM Categorie
UNION ALL SELECT 'Produit',                  COUNT(*) FROM Produit
UNION ALL SELECT 'Fournisseur',              COUNT(*) FROM Fournisseur
UNION ALL SELECT 'CommandeFournisseur',      COUNT(*) FROM CommandeFournisseur
UNION ALL SELECT 'LigneCommandeFournisseur', COUNT(*) FROM LigneCommandeFournisseur
UNION ALL SELECT 'Reception',                COUNT(*) FROM Reception
UNION ALL SELECT 'Retour',                   COUNT(*) FROM Retour
UNION ALL SELECT 'Client',                   COUNT(*) FROM Client
UNION ALL SELECT 'Vente',                    COUNT(*) FROM Vente
UNION ALL SELECT 'LigneVente',               COUNT(*) FROM LigneVente
UNION ALL SELECT 'Facture',                  COUNT(*) FROM Facture
UNION ALL SELECT 'CommandeClient',           COUNT(*) FROM CommandeClient
UNION ALL SELECT 'LigneCommandeClient',      COUNT(*) FROM LigneCommandeClient;

-- Produits en alerte (doit renvoyer 5 lignes)
SELECT Code, Nom, Quantite, SeuilAlerte,
       CASE WHEN Quantite = 0 THEN N'Rupture' ELSE N'Stock faible' END AS Alerte
FROM Produit
WHERE Quantite <= SeuilAlerte
ORDER BY Quantite;
GO
