using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ContractFlowAPI.Migrations
{
    /// <inheritdoc />
    public partial class CreateMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Clients",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nom = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Prenom = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Telephone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    DateNaissance = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Adresse = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CodePostal = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    Ville = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    DateCreation = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Statut = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Observation = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clients", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TypesContrat",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Libelle = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    TauxPrimeMin = table.Column<decimal>(type: "decimal(5,2)", nullable: true),
                    TauxPrimeMax = table.Column<decimal>(type: "decimal(5,2)", nullable: true),
                    Actif = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TypesContrat", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AdressesLivraison",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    Adresse = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    CodePostal = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Ville = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Type = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Actif = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdressesLivraison", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AdressesLivraison_Clients_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Clients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Utilisateurs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Email = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Nom = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Prenom = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Role = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ClientId = table.Column<int>(type: "int", nullable: true),
                    Actif = table.Column<bool>(type: "bit", nullable: false),
                    DateCreation = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateDerniereConnexion = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Utilisateurs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Utilisateurs_Clients_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Clients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Produits",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TypeContratId = table.Column<int>(type: "int", nullable: false),
                    Nom = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    MontantPrimeBase = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TauxFraisGestion = table.Column<decimal>(type: "decimal(5,2)", nullable: true),
                    Garanties = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    Actif = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Produits", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Produits_TypesContrat_TypeContratId",
                        column: x => x.TypeContratId,
                        principalTable: "TypesContrat",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Contrats",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    NumeroContrat = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TypeContratId = table.Column<int>(type: "int", nullable: false),
                    ProduitId = table.Column<int>(type: "int", nullable: false),
                    MontantPrime = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MontantCapital = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    FrequencePaiement = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    DateSouscription = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateEffet = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateEcheance = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Statut = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    DateResiliation = table.Column<DateTime>(type: "datetime2", nullable: true),
                    MotifResiliation = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    TauxFraisGestion = table.Column<decimal>(type: "decimal(5,2)", nullable: true),
                    Beneficiaire = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Observations = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    DateCreation = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateModification = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Contrats", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Contrats_Clients_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Clients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Contrats_Produits_ProduitId",
                        column: x => x.ProduitId,
                        principalTable: "Produits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Contrats_TypesContrat_TypeContratId",
                        column: x => x.TypeContratId,
                        principalTable: "TypesContrat",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Avenants",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ContratId = table.Column<int>(type: "int", nullable: false),
                    DateAvenant = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NouveauMontantPrime = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    NouvelleDateEffet = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Motif = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    DocumentUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Statut = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    DateValidation = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ValidePar = table.Column<int>(type: "int", nullable: true),
                    Observations = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Avenants", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Avenants_Contrats_ContratId",
                        column: x => x.ContratId,
                        principalTable: "Contrats",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Avenants_Utilisateurs_ValidePar",
                        column: x => x.ValidePar,
                        principalTable: "Utilisateurs",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "EcheancesHistorique",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ContratId = table.Column<int>(type: "int", nullable: false),
                    DateEcheancePrevue = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateEcheanceReelle = table.Column<DateTime>(type: "datetime2", nullable: true),
                    StatutAvant = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    StatutApres = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    MontantDu = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MontantPaye = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    DateTraitement = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Observations = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EcheancesHistorique", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EcheancesHistorique_Contrats_ContratId",
                        column: x => x.ContratId,
                        principalTable: "Contrats",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Paiements",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ContratId = table.Column<int>(type: "int", nullable: false),
                    DatePaiement = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Montant = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ModePaiement = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Reference = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Statut = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    DateValidation = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Observations = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Paiements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Paiements_Contrats_ContratId",
                        column: x => x.ContratId,
                        principalTable: "Contrats",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "TypesContrat",
                columns: new[] { "Id", "Actif", "Code", "Description", "Libelle", "TauxPrimeMax", "TauxPrimeMin" },
                values: new object[,]
                {
                    { 1, true, "VIE", "Contrats d'assurance vie", "Assurance Vie", null, null },
                    { 2, true, "SANTE", "Contrats de complémentaire santé", "Assurance Santé", null, null },
                    { 3, true, "PREVOYANCE", "Contrats de prévoyance", "Assurance Prévoyance", null, null },
                    { 4, true, "AUTO", "Contrats d'assurance auto", "Assurance Automobile", null, null },
                    { 5, true, "HABITATION", "Contrats d'assurance habitation", "Assurance Habitation", null, null }
                });

            migrationBuilder.InsertData(
                table: "Utilisateurs",
                columns: new[] { "Id", "Actif", "ClientId", "DateCreation", "DateDerniereConnexion", "Email", "Nom", "PasswordHash", "Prenom", "Role" },
                values: new object[] { 1, true, null, new DateTime(2026, 4, 3, 17, 28, 15, 646, DateTimeKind.Local).AddTicks(5453), null, "admin@insureapi.com", "Admin", "$2a$11$X5nCqQxNt5x5x5x5x5x5uQx5x5x5x5x5x5x5x5x5x5x5x5", "Super", "ADMIN" });

            migrationBuilder.InsertData(
                table: "Produits",
                columns: new[] { "Id", "Actif", "Description", "Garanties", "MontantPrimeBase", "Nom", "TauxFraisGestion", "TypeContratId" },
                values: new object[,]
                {
                    { 1, true, "Solution d'épargne sécurisée", null, 500m, "Épargne Sérénité", null, 1 },
                    { 2, true, "Solution d'épargne dynamique", null, 1000m, "Croissance Plus", null, 1 },
                    { 3, true, "Mutuelle santé de base", null, 600m, "Santé Confort", null, 2 },
                    { 4, true, "Mutuelle santé haut de gamme", null, 1200m, "Santé Premium", null, 2 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AdressesLivraison_ClientId",
                table: "AdressesLivraison",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_Avenants_ContratId",
                table: "Avenants",
                column: "ContratId");

            migrationBuilder.CreateIndex(
                name: "IX_Avenants_ValidePar",
                table: "Avenants",
                column: "ValidePar");

            migrationBuilder.CreateIndex(
                name: "IX_Clients_Email",
                table: "Clients",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Clients_Statut",
                table: "Clients",
                column: "Statut");

            migrationBuilder.CreateIndex(
                name: "IX_Contrats_ClientId",
                table: "Contrats",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_Contrats_ClientId_Statut",
                table: "Contrats",
                columns: new[] { "ClientId", "Statut" })
                .Annotation("SqlServer:Include", new[] { "NumeroContrat", "MontantPrime" });

            migrationBuilder.CreateIndex(
                name: "IX_Contrats_NumeroContrat",
                table: "Contrats",
                column: "NumeroContrat",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Contrats_ProduitId",
                table: "Contrats",
                column: "ProduitId");

            migrationBuilder.CreateIndex(
                name: "IX_Contrats_Statut",
                table: "Contrats",
                column: "Statut");

            migrationBuilder.CreateIndex(
                name: "IX_Contrats_TypeContratId",
                table: "Contrats",
                column: "TypeContratId");

            migrationBuilder.CreateIndex(
                name: "IX_EcheancesHistorique_ContratId",
                table: "EcheancesHistorique",
                column: "ContratId");

            migrationBuilder.CreateIndex(
                name: "IX_Paiements_ContratId",
                table: "Paiements",
                column: "ContratId");

            migrationBuilder.CreateIndex(
                name: "IX_Paiements_DatePaiement",
                table: "Paiements",
                column: "DatePaiement");

            migrationBuilder.CreateIndex(
                name: "IX_Produits_TypeContratId",
                table: "Produits",
                column: "TypeContratId");

            migrationBuilder.CreateIndex(
                name: "IX_TypesContrat_Code",
                table: "TypesContrat",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Utilisateurs_ClientId",
                table: "Utilisateurs",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_Utilisateurs_Email",
                table: "Utilisateurs",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AdressesLivraison");

            migrationBuilder.DropTable(
                name: "Avenants");

            migrationBuilder.DropTable(
                name: "EcheancesHistorique");

            migrationBuilder.DropTable(
                name: "Paiements");

            migrationBuilder.DropTable(
                name: "Utilisateurs");

            migrationBuilder.DropTable(
                name: "Contrats");

            migrationBuilder.DropTable(
                name: "Clients");

            migrationBuilder.DropTable(
                name: "Produits");

            migrationBuilder.DropTable(
                name: "TypesContrat");
        }
    }
}
