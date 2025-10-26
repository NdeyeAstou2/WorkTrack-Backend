namespace WorkTrackAPI.Models
{
    public class Seance
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public string HeureDebut { get; set; }
        public string HeureFin { get; set; }
        public Filiere Filiere { get; set; }
        public int FiliereId { get; set; }

        public int EnseignantId { get; set; }
        public Enseignant Enseignant { get; set; }

        public ICollection<Presence> Presences { get; set; }
    }
}
