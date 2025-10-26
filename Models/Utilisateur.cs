namespace WorkTrackAPI.Models
{
    public class Utilisateur
    {
        public int Id { get; set; }

        public string NomUtilisateur { get; set; }
        public string Email { get; set; }
        public string MotDePasseHash { get; set; } // Stockage sécurisé du mot de passe
        public string Roles { get; set; } // Exemple : "Parent,Apprenant"
        // Relations optionnelles vers les profils
        public int? ParentId { get; set; }
        public Parent Parent { get; set; }

        public int? EnseignantId { get; set; }
        public Enseignant Enseignant { get; set; }

        public int? ResponsablePedagogiqueId { get; set; }
        public ResponsablePedagogique ResponsablePedagogique { get; set; }

        public int? AdministrationId { get; set; }
        public Administration Administration { get; set; }
    }
}
