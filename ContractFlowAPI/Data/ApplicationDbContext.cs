using ContractFlowAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace ContractFlowAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
            public DbSet<Client> Clients { get; set; }
            public DbSet<Contrat> Contrats { get; set; }
            public DbSet<Paiement> Paiements { get; set; }
            public DbSet<Utilisateur> Utilisateurs { get; set; }
            public DbSet<TypeContrat> TypesContrat { get; set; }
            public DbSet<Produit> Produits { get; set; }
            public DbSet<Avenant> Avenants { get; set; }
            public DbSet<EcheanceHistorique> EcheancesHistorique { get; set; }
            public DbSet<AdresseLivraison> AdressesLivraison { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ============================================
            // CONFIGURATION DES RELATIONS
            // ============================================

            // Client -> Contrats (1:N)
            modelBuilder.Entity<Contrat>()
                .HasOne(c => c.Client)
                .WithMany(cl => cl.Contrats)
                .HasForeignKey(c => c.ClientId)
                .OnDelete(DeleteBehavior.Restrict);

            // Contrat -> Paiements (1:N)
            modelBuilder.Entity<Paiement>()
                .HasOne(p => p.Contrat)
                .WithMany(c => c.Paiements)
                .HasForeignKey(p => p.ContratId)
                .OnDelete(DeleteBehavior.Cascade);

            // Contrat -> Avenants (1:N)
            modelBuilder.Entity<Avenant>()
                .HasOne(a => a.Contrat)
                .WithMany(c => c.Avenants)
                .HasForeignKey(a => a.ContratId)
                .OnDelete(DeleteBehavior.Cascade);

            // Contrat -> Echeances (1:N)
            modelBuilder.Entity<EcheanceHistorique>()
                .HasOne(e => e.Contrat)
                .WithMany()
                .HasForeignKey(e => e.ContratId)
                .OnDelete(DeleteBehavior.Cascade);

            // TypeContrat -> Produits (1:N)
            modelBuilder.Entity<Produit>()
                .HasOne(p => p.TypeContrat)
                .WithMany(t => t.Produits)
                .HasForeignKey(p => p.TypeContratId)
                .OnDelete(DeleteBehavior.Restrict);

            // Produit -> Contrats (1:N)
            modelBuilder.Entity<Contrat>()
                .HasOne(c => c.Produit)
                .WithMany(p => p.Contrats)
                .HasForeignKey(c => c.ProduitId)
                .OnDelete(DeleteBehavior.Restrict);

            // TypeContrat -> Contrats (1:N)
            modelBuilder.Entity<Contrat>()
                .HasOne(c => c.TypeContrat)
                .WithMany(t => t.Contrats)
                .HasForeignKey(c => c.TypeContratId)
                .OnDelete(DeleteBehavior.Restrict);

            // Client -> Adresses (1:N)
            modelBuilder.Entity<AdresseLivraison>()
                .HasOne(a => a.Client)
                .WithMany(c => c.AdressesLivraison)
                .HasForeignKey(a => a.ClientId)
                .OnDelete(DeleteBehavior.Cascade);

            // Utilisateur -> Client (N:1, optionnel)
            modelBuilder.Entity<Utilisateur>()
                .HasOne(u => u.Client)
                .WithMany()
                .HasForeignKey(u => u.ClientId)
                .OnDelete(DeleteBehavior.SetNull);

            // ============================================
            // INDEX POUR OPTIMISATION
            // ============================================

            // Clients
            modelBuilder.Entity<Client>()
                .HasIndex(c => c.Email)
                .IsUnique();

            modelBuilder.Entity<Client>()
                .HasIndex(c => c.Statut);

            // Contrats
            modelBuilder.Entity<Contrat>()
                .HasIndex(c => c.NumeroContrat)
                .IsUnique();

            modelBuilder.Entity<Contrat>()
                .HasIndex(c => c.ClientId);

            modelBuilder.Entity<Contrat>()
                .HasIndex(c => c.Statut);

            modelBuilder.Entity<Contrat>()
                .HasIndex(c => new { c.ClientId, c.Statut })
                .IncludeProperties(c => new { c.NumeroContrat, c.MontantPrime });

            // Paiements
            modelBuilder.Entity<Paiement>()
                .HasIndex(p => p.ContratId);

            modelBuilder.Entity<Paiement>()
                .HasIndex(p => p.DatePaiement);

            // Utilisateurs
            modelBuilder.Entity<Utilisateur>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // TypesContrat
            modelBuilder.Entity<TypeContrat>()
                .HasIndex(t => t.Code)
                .IsUnique();

            // ============================================
            // DONNÉES INITIALES (SEED)
            // ============================================

            // Types de contrat
            modelBuilder.Entity<TypeContrat>().HasData(
                new TypeContrat { Id = 1, Code = "VIE", Libelle = "Assurance Vie", Description = "Contrats d'assurance vie", Actif = true },
                new TypeContrat { Id = 2, Code = "SANTE", Libelle = "Assurance Santé", Description = "Contrats de complémentaire santé", Actif = true },
                new TypeContrat { Id = 3, Code = "PREVOYANCE", Libelle = "Assurance Prévoyance", Description = "Contrats de prévoyance", Actif = true },
                new TypeContrat { Id = 4, Code = "AUTO", Libelle = "Assurance Automobile", Description = "Contrats d'assurance auto", Actif = true },
                new TypeContrat { Id = 5, Code = "HABITATION", Libelle = "Assurance Habitation", Description = "Contrats d'assurance habitation", Actif = true }
            );

            // Produits de base
            modelBuilder.Entity<Produit>().HasData(
                new Produit { Id = 1, TypeContratId = 1, Nom = "Épargne Sérénité", Description = "Solution d'épargne sécurisée", MontantPrimeBase = 500, Actif = true },
                new Produit { Id = 2, TypeContratId = 1, Nom = "Croissance Plus", Description = "Solution d'épargne dynamique", MontantPrimeBase = 1000, Actif = true },
                new Produit { Id = 3, TypeContratId = 2, Nom = "Santé Confort", Description = "Mutuelle santé de base", MontantPrimeBase = 600, Actif = true },
                new Produit { Id = 4, TypeContratId = 2, Nom = "Santé Premium", Description = "Mutuelle santé haut de gamme", MontantPrimeBase = 1200, Actif = true }
            );

            // Utilisateur Admin par défaut
            modelBuilder.Entity<Utilisateur>().HasData(
                new Utilisateur
                {
                    Id = 1,
                    Email = "admin@insureapi.com",
                    PasswordHash = "$2a$11$X5nCqQxNt5x5x5x5x5x5uQx5x5x5x5x5x5x5x5x5x5x5x5", // password: Admin123!
                    Nom = "Admin",
                    Prenom = "Super",
                    Role = "ADMIN",
                    Actif = true,
                    DateCreation = DateTime.Now
                }
            );
        }
    }
}
