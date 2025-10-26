namespace WorkTrackAPI.Models
{
    public class Apprenant
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }

        public Filiere Filiere { get; set; }
        public int FiliereId { get; set; }

        public int? ParentId { get; set; }
        public Parent Parent { get; set; }

        public ICollection<Presence> Presences { get; set; }
    }
}
