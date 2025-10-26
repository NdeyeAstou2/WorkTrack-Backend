using System.ComponentModel.DataAnnotations;


namespace WorkTrackAPI.Dtos
{
    public class ApprenantDto
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public int FiliereId { get; set; }
    }

    public class FiliereDto
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public string Niveau { get; set; }
        public string Domaine { get; set; }
    }

    public class SeanceDto
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public string HeureDebut { get; set; }
        public string HeureFin { get; set; }
        public int FiliereId { get; set; }
        public int EnseignantId { get; set; }
    }

    public class EnseignantDto
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string Email { get; set; }
    }

    public class PresenceDto
    {
        public int Id { get; set; }
        public int ApprenantId { get; set; }
        public int SeanceId { get; set; }
        public bool EstPresent { get; set; }
    }

    public class ParentDto
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string Email { get; set; }
        public string Telephone { get; set; }
    }

    public class ResponsablePedagogiqueDto
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string Email { get; set; }
    }

    public class AdministrationDto
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public string Email { get; set; }
        public string Poste { get; set; }
    }

    public class NotificationDto
    {
        public int Id { get; set; }
        public string Message { get; set; }
        public DateTime DateEnvoi { get; set; }
        public bool EstLu { get; set; }
        public int UtilisateurId { get; set; }
    }


    public class UtilisateurDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom d'utilisateur est obligatoire")]
        [StringLength(50, ErrorMessage = "Le nom ne doit pas dépasser 50 caractères")]
        public string NomUtilisateur { get; set; }

        [Required(ErrorMessage = "L'email est obligatoire")]
        [EmailAddress(ErrorMessage = "Format d'email invalide")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Le rôle est obligatoire")]
        public string Role { get; set; }

        [Required(ErrorMessage = "Le mot de passe est obligatoire")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Le mot de passe doit contenir au moins 6 caractères")]
        public string MotDePasse { get; set; }
    }

}
