namespace WorkTrackAPI.Models
{
    public class Presence
    {
        public int Id { get; set; }
        public string Statut { get; set; } // présent, absent, retard
        public string Justification { get; set; }

        public int ApprenantId { get; set; }
        public Apprenant Apprenant { get; set; }

        public int SeanceId { get; set; }
        public Seance Seance { get; set; }
    }
}
