namespace WorkTrackAPI.Models
{
    public class Enseignant
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string Email { get; set; }
        public string Matiere { get; set; }

        public ICollection<Seance> Seances { get; set; }
    }
}
