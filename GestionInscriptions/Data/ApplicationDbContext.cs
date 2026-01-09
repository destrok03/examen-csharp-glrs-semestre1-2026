using Microsoft.EntityFrameworkCore;
using GestionInscriptions.Models;

namespace GestionInscriptions.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Etudiant> Etudiants { get; set; }
        public DbSet<Classe> Classes { get; set; }
        public DbSet<AnneeScolaire> AnneesScolaires { get; set; }
        public DbSet<Inscription> Inscriptions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            
            modelBuilder.Entity<Inscription>()
                .HasOne(i => i.Etudiant)
                .WithMany(e => e.Inscriptions)
                .HasForeignKey(i => i.MatriculeEtudiant)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Inscription>()
                .HasOne(i => i.Classe)
                .WithMany(c => c.Inscriptions)
                .HasForeignKey(i => i.CodeClasse)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Inscription>()
                .HasOne(i => i.AnneeScolaire)
                .WithMany(a => a.Inscriptions)
                .HasForeignKey(i => i.CodeAnneeScolaire)
                .OnDelete(DeleteBehavior.Cascade);

            
            modelBuilder.Entity<Etudiant>().HasData(
                new Etudiant { Matricule = "ETU001", Nom = "DIOP", Prenom = "Fatou" },
                new Etudiant { Matricule = "ETU002", Nom = "NDIAYE", Prenom = "Moussa" },
                new Etudiant { Matricule = "ETU003", Nom = "FALL", Prenom = "Aminata" },
                new Etudiant { Matricule = "ETU004", Nom = "SARR", Prenom = "Ousmane" },
                new Etudiant { Matricule = "ETU005", Nom = "SY", Prenom = "Khady" }
                
            );

            
            modelBuilder.Entity<Classe>().HasData(
                new Classe { Code = "L3GLRS", Libelle = "Licence 3 Génie Logiciel et Réseaux" },
                new Classe { Code = "L2INFO", Libelle = "Licence 2 Informatique" },
                new Classe { Code = "M1MIAGE", Libelle = "Master 1 MIAGE" },
                new Classe { Code = "L1INFO", Libelle = "Licence 1 Informatique" }
            );

            
            modelBuilder.Entity<AnneeScolaire>().HasData(
                new AnneeScolaire { Code = "2023-2024", Libelle = "Année Scolaire 2023-2024" },
                new AnneeScolaire { Code = "2024-2025", Libelle = "Année Scolaire 2024-2025" },
                new AnneeScolaire { Code = "2025-2026", Libelle = "Année Scolaire 2025-2026" }
            );
        }
    }
}
