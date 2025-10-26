using Microsoft.EntityFrameworkCore;
using WorkTrackAPI.Models;

namespace WorkTrackAPI.Data
{
    public class WorkTrackContext : DbContext
    {
        public WorkTrackContext(DbContextOptions<WorkTrackContext> options) : base(options) { }

        public DbSet<Apprenant> Apprenants { get; set; }
        public DbSet<Filiere> Filieres { get; set; }
        public DbSet<Seance> Seances { get; set; }
        public DbSet<Enseignant> Enseignants { get; set; }
        public DbSet<Presence> Presences { get; set; }
        public DbSet<Utilisateur> Utilisateurs { get; set; }
        public DbSet<Parent> Parents { get; set; }
        public DbSet<ResponsablePedagogique> ResponsablesPedagogiques { get; set; }
        public DbSet<Administration> Administrations { get; set; }
        public DbSet<Notification> Notifications { get; set; }

        // ✅ Ajout de la table Donnees
        public DbSet<Donnee> Donnees { get; set; }
    }
}
