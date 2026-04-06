using System.IdentityModel.Tokens.Jwt;      // ← Pour créer/manipuler les tokens JWT
using System.Security.Claims;               // ← Pour les informations utilisateur (claims)
using System.Text;                          // ← Pour encoder les clés en bytes
using BCrypt.Net;                           // ← Pour hacher les mots de passe
using ContractFlowAPI.Data;                 // ← Accès à la base de données
using ContractFlowAPI.FrontServices.DTOs;   // ← Les DTOs (RegisterDto, etc.)
using ContractFlowAPI.FrontServices.Interfaces; // ← L'interface IAuthService
using ContractFlowAPI.Models;               // ← Le modèle Utilisateur
using Microsoft.EntityFrameworkCore;         // ← Pour les opérations async sur la base
using Microsoft.IdentityModel.Tokens;       // ← Pour la création des tokens

namespace ContractFlowAPI.FrontServices
{
    public class AuthService : IAuthService
    {
        // ==========================================
        // CHAMPS PRIVÉS (Dépendances injectées)
        // ==========================================
        private readonly ApplicationDbContext _context;      // ← Pour accéder à la base
        private readonly IConfiguration _configuration;     // ← Pour lire appsettings.json

        // ==========================================
        // CONSTRUCTEUR (Injection de dépendances)
        // ==========================================
        // Le framework .NET passe automatiquement ces dépendances
        public AuthService(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;           // ← Stocke la référence à la base
            _configuration = configuration; // ← Stocke la configuration
        }

        // ==========================================
        // MÉTHODE 1 : AUTHENTIFIER (Connexion)
        // ==========================================
        public async Task<Utilisateur?> Authentifier(string email, string password)
        {
            // 1. Chercher l'utilisateur en base
            var utilisateur = await _context.Utilisateurs
                .Include(u => u.Client)              // ← Jointure avec Client (chargement)
                .FirstOrDefaultAsync(u => u.Email == email && u.Actif);
            // ↑ WHERE Email = email AND Actif = true

            // 2. Si non trouvé → retour null
            if (utilisateur == null)
                return null;

            // 3. Vérifier le mot de passe avec BCrypt
            if (!BCrypt.Net.BCrypt.Verify(password, utilisateur.PasswordHash))
                return null;

            // 4. Mettre à jour la dernière connexion
            utilisateur.DateDerniereConnexion = DateTime.Now;
            await _context.SaveChangesAsync();  // ← Sauvegarde en base

            // 5. Retourner l'utilisateur (pour générer le token ensuite)
            return utilisateur;
        }

        // ==========================================
        // MÉTHODE 2 : GENERER TOKEN JWT
        // ==========================================
        public string GenererTokenJwt(Utilisateur utilisateur)
        {
            // 1. Lire la configuration JWT (depuis appsettings.json)
            var jwtSettings = _configuration.GetSection("JwtSettings");
            var secretKey = Encoding.UTF8.GetBytes(jwtSettings["Secret"]!);
            // ↑ Exemple: "Secret": "ma-clé-secrète-très-longue-32-caractères"

            // 2. Créer les claims (informations dans le token)
            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, utilisateur.Id.ToString()), // ID utilisateur
                new Claim(JwtRegisteredClaimNames.Email, utilisateur.Email),       // Email
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()), // ID unique token
                new Claim(ClaimTypes.Name, $"{utilisateur.Prenom} {utilisateur.Nom}"), // Nom complet
                new Claim(ClaimTypes.Role, utilisateur.Role)  // Rôle (ADMIN, USER, etc.)
            };

            // 3. Si l'utilisateur est lié à un client, ajouter son ID
            if (utilisateur.ClientId.HasValue)
            {
                claims.Add(new Claim("ClientId", utilisateur.ClientId.Value.ToString()));
            }

            // 4. Créer la description du token
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),                    // ← Les claims
                Expires = DateTime.UtcNow.AddMinutes(double.Parse(jwtSettings["ExpirationMinutes"]!)), // ← Expiration
                Issuer = jwtSettings["Issuer"],                          // ← Émetteur
                Audience = jwtSettings["Audience"],                      // ← Public cible
                SigningCredentials = new SigningCredentials(            // ← Signature
                    new SymmetricSecurityKey(secretKey),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            // 5. Générer le token
            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);

            // 6. Retourner le token sous forme de string
            return tokenHandler.WriteToken(token);
        }

        // ==========================================
        // MÉTHODE 3 : CRÉER UTILISATEUR (Inscription)
        // ==========================================
        public async Task<Utilisateur?> CreerUtilisateur(RegisterDto registerDto)
        {
            // 1. Vérifier si l'email existe déjà
            var existant = await _context.Utilisateurs
                .FirstOrDefaultAsync(u => u.Email == registerDto.Email);

            if (existant != null)
                return null;  // ← Email déjà utilisé

            // 2. Créer le nouvel utilisateur
            var utilisateur = new Utilisateur
            {
                Email = registerDto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password), // ← Hash du mot de passe
                Nom = registerDto.Nom,
                Prenom = registerDto.Prenom,
                Role = registerDto.Role ?? "USER",  // ← Par défaut "USER"
                ClientId = registerDto.ClientId,
                Actif = true,
                DateCreation = DateTime.Now
            };

            // 3. Sauvegarder en base
            _context.Utilisateurs.Add(utilisateur);
            await _context.SaveChangesAsync();

            return utilisateur;
        }

        // ==========================================
        // MÉTHODE 4 : RÉCUPÉRER UTILISATEUR PAR EMAIL
        // ==========================================
        public async Task<Utilisateur?> GetUtilisateurByEmail(string email)
        {
            return await _context.Utilisateurs
                .Include(u => u.Client)  // ← Charger le client associé
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        // ==========================================
        // MÉTHODE 5 : CHANGER MOT DE PASSE
        // ==========================================
        public async Task<bool> ChangerMotDePasse(int utilisateurId, string ancienMotDePasse, string nouveauMotDePasse)
        {
            // 1. Chercher l'utilisateur
            var utilisateur = await _context.Utilisateurs.FindAsync(utilisateurId);
            if (utilisateur == null)
                return false;

            // 2. Vérifier l'ancien mot de passe
            if (!BCrypt.Net.BCrypt.Verify(ancienMotDePasse, utilisateur.PasswordHash))
                return false;

            // 3. Hacher et sauvegarder le nouveau
            utilisateur.PasswordHash = BCrypt.Net.BCrypt.HashPassword(nouveauMotDePasse);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}