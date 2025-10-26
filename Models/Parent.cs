namespace WorkTrackAPI.Models
{
    public class Parent
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string Email { get; set; }
        public string Telephone { get; set; }

        public ICollection<Apprenant> Enfants { get; set; }
        public Utilisateur Utilisateur { get; set; }
    }
}
