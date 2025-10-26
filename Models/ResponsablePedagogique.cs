namespace WorkTrackAPI.Models
{
    public class ResponsablePedagogique
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string Email { get; set; }

        public ICollection<Filiere> FilieresGerees { get; set; }
        public Utilisateur Utilisateur { get; set; }
    }
}
