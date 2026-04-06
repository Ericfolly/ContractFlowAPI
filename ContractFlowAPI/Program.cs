using ContractFlowAPI.Data;
using ContractFlowAPI.FrontServices.Interfaces;
using ContractFlowAPI.FrontServices;
using ContractFlowAPI;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;
using System.Text;

// ==========================================
// 2. CRÉATION DU BUILDER
// ==========================================

// Builder = constructeur qui va configurer l'application
var builder = WebApplication.CreateBuilder(args);

// ==========================================
// 3. CONFIGURATION SERILOG (LOGS)
// ==========================================

// Créer une configuration de logging
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)  // ? Lire appsettings.json
    .Enrich.FromLogContext()                        // ? Ajouter le contexte (nom fichier, etc.)
    .WriteTo.Console()                              // ? Écrire les logs dans la console
    .WriteTo.File("logs/contractFlowAPI-.txt",            // ? Écrire dans un fichier
        rollingInterval: RollingInterval.Day)       // ? Nouveau fichier chaque jour
    .CreateLogger();

// Remplacer le logging par défaut par Serilog
builder.Host.UseSerilog();

// ==========================================
// 4. CONFIGURATION BASE DE DONNÉES (DbContext)
// ==========================================

// Ajouter le DbContext au conteneur d'injection de dépendances
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    // Configurer SQL Server avec la chaîne de connexion
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"),
        sqlOptions => sqlOptions.EnableRetryOnFailure()));  // ? En cas d'échec, réessayer

// ==========================================
// 5. CONFIGURATION AUTHENTIFICATION JWT
// ==========================================

// Lire la section JwtSettings du fichier appsettings.json
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
// Récupérer la clé secrète et la convertir en bytes
var secretKey = Encoding.UTF8.GetBytes(jwtSettings["Secret"]!);

// Ajouter le service d'authentification
builder.Services.AddAuthentication(options =>
{
    // Définir le schéma par défaut pour l'authentification
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    // Désactiver HTTPS pour le développement (à mettre true en production)
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;  // ? Sauvegarder le token pour l'utiliser plus tard

    // Paramètres de validation du token
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,  // ? Vérifier la signature
        IssuerSigningKey = new SymmetricSecurityKey(secretKey),  // ? La clé secrète
        ValidateIssuer = true,            // ? Vérifier l'émetteur
        ValidIssuer = jwtSettings["Issuer"],  // ? L'émetteur attendu
        ValidateAudience = true,          // ? Vérifier le public cible
        ValidAudience = jwtSettings["Audience"],  // ? Le public attendu
        ValidateLifetime = true,          // ? Vérifier la date d'expiration
        ClockSkew = TimeSpan.Zero         // ? Pas de tolérance de temps
    };
});

// ==========================================
// 6. CONFIGURATION AUTHORISATION (RÔLES)
// ==========================================

// Ajouter les politiques d'autorisation
builder.Services.AddAuthorization(options =>
{
    // Politique "AdminOnly" : seul le rôle ADMIN peut accéder
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("ADMIN"));

    // Politique "GestionnaireOnly" : ADMIN ou GESTIONNAIRE peuvent accéder
    options.AddPolicy("GestionnaireOnly", policy => policy.RequireRole("ADMIN", "GESTIONNAIRE"));
});

// ==========================================
// 7. ENREGISTREMENT DES SERVICES (Dependency Injection)
// ==========================================

// Chaque service est enregistré avec sa durée de vie
// Scoped = une instance par requête HTTP
builder.Services.AddScoped<IAuthService, AuthService>();      // ? Auth
builder.Services.AddScoped<IContratService, ContratService>(); // ? Contrats
builder.Services.AddScoped<IBatchService, BatchService>();     // ? Batchs

// ==========================================
// 8. CONFIGURATION DES CONTROLLERS
// ==========================================

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Formater le JSON avec indentation (plus lisible)
        options.JsonSerializerOptions.WriteIndented = true;

        // Utiliser camelCase pour les noms de propriétés (ex: "nomClient" au lieu de "NomClient")
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
    });

// ==========================================
// 9. CONFIGURATION SWAGGER (DOCUMENTATION API)
// ==========================================

builder.Services.AddEndpointsApiExplorer();  // ? Nécessaire pour Swagger
builder.Services.AddSwaggerGen(c =>
{
    // Informations générales sur l'API
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "ContractFlowAPI - Gestion de Contrats d'Assurance",
        Version = "v1",
        Description = "API REST sécurisée pour la gestion de contrats d'assurance.",
        Contact = new OpenApiContact
        {
            Name = "Votre Nom",
            Email = "votre.email@example.com"
        }
    });

    // Configuration de l'authentification JWT dans Swagger
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Enter 'Bearer' [space] and then your token",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    // Exiger l'authentification pour tous les endpoints
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// ==========================================
// 10. CONFIGURATION CORS
// ==========================================

// CORS = Autoriser d'autres domaines à appeler l'API
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()   // ? N'importe quel domaine
              .AllowAnyMethod()   // ? GET, POST, PUT, DELETE, etc.
              .AllowAnyHeader();  // ? N'importe quel en-tête
    });
});

// ==========================================
// 11. HEALTH CHECKS
// ==========================================

// Permet de vérifier que l'API est vivante (ex: /health)
builder.Services.AddHealthChecks();

// ==========================================
// 12. CONSTRUCTION DE L'APPLICATION
// ==========================================

// Après avoir tout configuré, on construit l'application
var app = builder.Build();

// ==========================================
// 13. CONFIGURATION DU PIPELINE HTTP
// ==========================================

// ?? L'ORDRE EST TRÈS IMPORTANT ! ??

// 13a. Middleware de gestion des erreurs (TOUT EN PREMIER)
app.UseMiddleware<ErrorHandlingMiddleware>();

// 13b. Redirection HTTPS (en production uniquement)
if (app.Environment.IsProduction())
{
    app.UseHttpsRedirection();
}

// 13c. Swagger 
if (app.Environment.IsDevelopment())
{ 
    app.UseDeveloperExceptionPage();
}

app.UseSwagger();                              // ? Génère le fichier swagger.json
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "ContractFlowAPI V1");
    c.RoutePrefix = "swagger";              // ? Swagger à la racine (https://localhost:5001/)
    c.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.List);
});

// 13d. Health check endpoint
app.MapHealthChecks("/health");

// 13e. CORS (doit être avant l'authentification)
app.UseCors("AllowAll");

// 13f. Authentification (doit être AVANT l'autorisation)
app.UseAuthentication();

// 13g. Autorisation (doit être APRÈS l'authentification)
app.UseAuthorization();

// 13h. Mapping des contrôleurs (les endpoints de l'API)
app.MapControllers();

// ==========================================
// 14. MIGRATION AUTOMATIQUE AU DÉMARRAGE
// ==========================================

// Créer un scope pour résoudre les services
using (var scope = app.Services.CreateScope())
{
    // Récupérer le DbContext
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    try
    {
        // Appliquer automatiquement les migrations non appliquées
        dbContext.Database.Migrate();
        Log.Information("Migration de la base de données réussie");
    }
    catch (Exception ex)
    {
        Log.Error(ex, "Erreur lors de la migration de la base de données");
    }
}

// ==========================================
// 15. DÉMARRAGE DE L'APPLICATION
// ==========================================

Log.Information("Démarrage de l'application ContractFlowAPI");
app.Run();  // ? Boucle infinie qui attend les requêtes HTTP
