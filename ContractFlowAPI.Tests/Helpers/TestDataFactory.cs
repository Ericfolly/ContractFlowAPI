using BCrypt.Net;
using ContractFlowAPI.FrontServices.DTOs;
using ContractFlowAPI.Models;

namespace ContractFlowAPI.Tests.Helpers
{
    public static class TestDataFactory
    {
        public static Client CreateClient(int id = 1, string email = "client@test.com")
        {
            return new Client
            {
                Id = id,
                Nom = "Dupont",
                Prenom = "Jean",
                Email = email,
                Telephone = "0123456789",
                DateNaissance = new DateTime(1980, 1, 1),
                Adresse = "1 rue de Paris",
                CodePostal = "75001",
                Ville = "Paris",
                DateCreation = DateTime.Now,
                Statut = "ACTIF"
            };
        }

        public static Contrat CreateContrat(int id = 1, int clientId = 1, string statut = "ACTIF")
        {
            return new Contrat
            {
                Id = id,
                ClientId = clientId,
                NumeroContrat = $"CTR-{DateTime.Now:yyyyMMdd}-{id}",
                TypeContratId = 1,
                ProduitId = 1,
                MontantPrime = 1000,
                FrequencePaiement = "ANNUEL",
                DateSouscription = DateTime.Now,
                DateEffet = DateTime.Now.AddDays(30),
                Statut = statut,
                DateCreation = DateTime.Now
            };
        }

        public static Utilisateur CreateUtilisateur(int id = 1, string email = "admin@test.com", string role = "ADMIN")
        {
            return new Utilisateur
            {
                Id = id,
                Email = email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123!"),
                Nom = "Admin",
                Prenom = "Super",
                Role = role,
                Actif = true,
                DateCreation = DateTime.Now
            };
        }

        public static Paiement CreatePaiement(int id = 1, int contratId = 1, decimal montant = 1000)
        {
            return new Paiement
            {
                Id = id,
                ContratId = contratId,
                DatePaiement = DateTime.Now,
                Montant = montant,
                ModePaiement = "CB",
                Reference = $"REF-{id}",
                Statut = "VALIDE",
                DateValidation = DateTime.Now
            };
        }

        public static List<Client> CreateClients(int count)
        {
            var clients = new List<Client>();
            for (int i = 1; i <= count; i++)
            {
                clients.Add(CreateClient(i, $"client{i}@test.com"));
            }
            return clients;
        }

        internal static ContratDto CreateContratDto(int v)
        {
            throw new NotImplementedException();
        }

        // Ajouter ces méthodes à la classe TestDataFactory existante

        public static ContratDto CreateContratDto(int id = 1, int clientId = 1, string statut = "ACTIF")
        {
            return new ContratDto
            {
                Id = id,
                ClientId = clientId,
                ClientNom = "Jean Dupont",
                NumeroContrat = $"CTR-{DateTime.Now:yyyyMMdd}-{id}",
                TypeContrat = "Assurance Vie",
                Produit = "Épargne Sérénité",
                MontantPrime = 1000,
                FrequencePaiement = "ANNUEL",
                DateSouscription = DateTime.Now,
                DateEffet = DateTime.Now.AddDays(30),
                DateEcheance = null,
                Statut = statut
            };
        }

        public static TypeContrat CreateTypeContrat(int id = 1, string code = "VIE", string libelle = "Assurance Vie")
        {
            return new TypeContrat
            {
                Id = id,
                Code = code,
                Libelle = libelle,
                Actif = true
            };
        }

        public static Produit CreateProduit(int id = 1, int typeContratId = 1, string nom = "Épargne Sérénité")
        {
            return new Produit
            {
                Id = id,
                TypeContratId = typeContratId,
                Nom = nom,
                MontantPrimeBase = 500,
                Actif = true
            };
        }
    }
}
