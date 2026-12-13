namespace App_Magasin.Data
{
    // Noms des rôles, à utiliser partout au lieu d'écrire "Admin" à la main.
    // Exemple : [Authorize(Roles = RolesMagasin.AdminVendeur)]
    public static class RolesMagasin
    {
        public const string Admin = "Admin";
        public const string Vendeur = "Vendeur";
        public const string Magasinier = "Magasinier";

        // Combinaisons pour [Authorize(Roles = ...)] : la virgule veut dire « ou ».
        public const string AdminVendeur = Admin + "," + Vendeur;
        public const string AdminMagasinier = Admin + "," + Magasinier;
        public const string Personnel = Admin + "," + Vendeur + "," + Magasinier;

        public static readonly string[] Tous = { Admin, Vendeur, Magasinier };
    }
}
