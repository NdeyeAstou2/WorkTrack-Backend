namespace WorkTrackAPI.Models
{
    public class Filiere

    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public string Niveau { get; set; }
        public string Domaine { get; set; }

        public ICollection<Apprenant> Apprenants { get; set; }
        public ICollection<Seance> Seances { get; set; }
        public ResponsablePedagogique ResponsablePedagogique { get; set; }
    }
}
