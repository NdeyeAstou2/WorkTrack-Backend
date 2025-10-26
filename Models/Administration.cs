namespace WorkTrackAPI.Models
{
    public class Administration
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public string Email { get; set; }
        public string Poste { get; set; }

        public Utilisateur Utilisateur { get; set; }
    }
}
