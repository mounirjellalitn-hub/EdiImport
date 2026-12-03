using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EDIImportSOR.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CHEMIN_SFTP",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ett = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true),
                    Emetteur = table.Column<string>(type: "varchar(15)", maxLength: 15, nullable: true),
                    CheminRepertoire = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true),
                    TypeFichier = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: true),
                    CheminRetour = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true),
                    IndActif = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CHEMIN_SFTP", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CHEMIN_SFTP_EXPORT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ett = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true),
                    Siren = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true),
                    GroupeFin = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true),
                    TypeFlux = table.Column<string>(type: "varchar(15)", maxLength: 15, nullable: true),
                    CheminRepertoire = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true),
                    TypeFichier = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: true),
                    IndActif = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CHEMIN_SFTP_EXPORT", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EDI_DOSSIER",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UidCode = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true),
                    UidCodeDR = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true),
                    RefDossierEtt = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true),
                    TypeDossier = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true),
                    NomFichier = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true),
                    CodeDossierSor = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true),
                    IndTraite = table.Column<bool>(type: "bit", nullable: true),
                    IndTraiteDR = table.Column<bool>(type: "bit", nullable: true),
                    CodeDRSor = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true),
                    DateEnvoi = table.Column<DateTime>(type: "datetime", nullable: true),
                    DateEnvoiDR = table.Column<DateTime>(type: "datetime", nullable: true),
                    Anomalie = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: true),
                    DateCreation = table.Column<DateTime>(type: "datetime", nullable: true),
                    JSonDossierEnvoye = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    JSonDREnvoye = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EDI_DOSSIER", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EDI_DOSSIER_EXPORT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CodeDossierSor = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true),
                    RefDossierEtt = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true),
                    ReferenceATP = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true),
                    ReferenceStagiaire = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true),
                    NomFichier = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true),
                    DateRemboursement = table.Column<DateTime>(type: "datetime", nullable: true),
                    MontantRemb = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    NumVirement = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true),
                    NomStagiaire = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true),
                    DateDeb = table.Column<DateTime>(type: "datetime", nullable: true),
                    DateFin = table.Column<DateTime>(type: "datetime", nullable: true),
                    DateEnvoi = table.Column<DateTime>(type: "datetime", nullable: true),
                    IntituleFormation = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true),
                    CommentRemb = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Anomalie = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Siren = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true),
                    TypeDossier = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EDI_DOSSIER_EXPORT", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "http_api_call",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RequestUri = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true),
                    RequestMethod = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true),
                    RequestDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    RequestContent = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ResponseStatusCode = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true),
                    ResponseContent = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ResponseDate = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_http_api_call", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LOG_EDI_IMPORT_FICHIER",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NomFichier = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true),
                    DateCreation = table.Column<DateTime>(type: "datetime", nullable: true),
                    IndFichierValide = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LOG_EDI_IMPORT_FICHIER", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TRANSCODAGE_CSP",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdEnum = table.Column<int>(type: "int", nullable: true),
                    LibelleEnum = table.Column<string>(type: "varchar(80)", maxLength: 80, nullable: true),
                    IdTT = table.Column<int>(type: "int", nullable: true),
                    LibelleTT = table.Column<string>(type: "varchar(80)", maxLength: 80, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TRANSCODAGE_CSP", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TRANSCODAGE_MODALITEPEDAGOGIQUE",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdEnum = table.Column<int>(type: "int", nullable: true),
                    LibelleEnum = table.Column<string>(type: "varchar(80)", maxLength: 80, nullable: true),
                    IdTT = table.Column<int>(type: "int", nullable: true),
                    LibelleTT = table.Column<string>(type: "varchar(80)", maxLength: 80, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TRANSCODAGE_MODALITEPEDAGOGIQUE", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TRANSCODAGE_NATURECONTRAT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdEnum = table.Column<int>(type: "int", nullable: true),
                    LibelleEnum = table.Column<string>(type: "varchar(80)", maxLength: 80, nullable: true),
                    IdTT = table.Column<int>(type: "int", nullable: true),
                    LibelleTT = table.Column<string>(type: "varchar(80)", maxLength: 80, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TRANSCODAGE_NATURECONTRAT", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TRANSCODAGE_NIVEAUCERTIFICATION",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdEnum = table.Column<int>(type: "int", nullable: true),
                    LibelleEnum = table.Column<string>(type: "varchar(80)", maxLength: 80, nullable: true),
                    IdTT = table.Column<int>(type: "int", nullable: true),
                    LibelleTT = table.Column<string>(type: "varchar(120)", maxLength: 120, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TRANSCODAGE_NIVEAUCERTIFICATION", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TRANSCODAGE_OBJECTIFFORMATION",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdEnum = table.Column<int>(type: "int", nullable: true),
                    LibelleEnum = table.Column<string>(type: "varchar(80)", maxLength: 80, nullable: true),
                    IdTT = table.Column<int>(type: "int", nullable: true),
                    LibelleTT = table.Column<string>(type: "varchar(120)", maxLength: 120, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TRANSCODAGE_OBJECTIFFORMATION", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TRANSCODAGE_OBJECTIFOF",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdEnum = table.Column<int>(type: "int", nullable: true),
                    LibelleEnum = table.Column<string>(type: "varchar(80)", maxLength: 80, nullable: true),
                    IdTT = table.Column<int>(type: "int", nullable: true),
                    LibelleTT = table.Column<string>(type: "varchar(120)", maxLength: 120, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TRANSCODAGE_OBJECTIFOF", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TRANSCODAGE_TYPEFORMATION",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdEnum = table.Column<int>(type: "int", nullable: true),
                    LibelleEnum = table.Column<string>(type: "varchar(80)", maxLength: 80, nullable: true),
                    IdTT = table.Column<int>(type: "int", nullable: true),
                    LibelleTT = table.Column<string>(type: "varchar(80)", maxLength: 80, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TRANSCODAGE_TYPEFORMATION", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TranscoSiretStart",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AncienSiret = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true),
                    NouveauSiret = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TranscoSiretStart", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EDI_STAGIAIRE",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdDossier = table.Column<int>(type: "int", nullable: true),
                    RefStagiaireEtt = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EDI_STAGIAIRE", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EDI_STAGIAIRE_EDI_DOSSIER_IdDossier",
                        column: x => x.IdDossier,
                        principalTable: "EDI_DOSSIER",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "LOG_EDI_IMPORT_ETAPE",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdImportFichier = table.Column<int>(type: "int", nullable: true),
                    NomEtape = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true),
                    StatutEtape = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true),
                    DateCreation = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LOG_EDI_IMPORT_ETAPE", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LOG_EDI_IMPORT_ETAPE_LOG_EDI_IMPORT_FICHIER_IdImportFichier",
                        column: x => x.IdImportFichier,
                        principalTable: "LOG_EDI_IMPORT_FICHIER",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_EDI_STAGIAIRE_IdDossier",
                table: "EDI_STAGIAIRE",
                column: "IdDossier");

            migrationBuilder.CreateIndex(
                name: "IX_LOG_EDI_IMPORT_ETAPE_IdImportFichier",
                table: "LOG_EDI_IMPORT_ETAPE",
                column: "IdImportFichier");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CHEMIN_SFTP");

            migrationBuilder.DropTable(
                name: "CHEMIN_SFTP_EXPORT");

            migrationBuilder.DropTable(
                name: "EDI_DOSSIER_EXPORT");

            migrationBuilder.DropTable(
                name: "EDI_STAGIAIRE");

            migrationBuilder.DropTable(
                name: "http_api_call");

            migrationBuilder.DropTable(
                name: "LOG_EDI_IMPORT_ETAPE");

            migrationBuilder.DropTable(
                name: "TRANSCODAGE_CSP");

            migrationBuilder.DropTable(
                name: "TRANSCODAGE_MODALITEPEDAGOGIQUE");

            migrationBuilder.DropTable(
                name: "TRANSCODAGE_NATURECONTRAT");

            migrationBuilder.DropTable(
                name: "TRANSCODAGE_NIVEAUCERTIFICATION");

            migrationBuilder.DropTable(
                name: "TRANSCODAGE_OBJECTIFFORMATION");

            migrationBuilder.DropTable(
                name: "TRANSCODAGE_OBJECTIFOF");

            migrationBuilder.DropTable(
                name: "TRANSCODAGE_TYPEFORMATION");

            migrationBuilder.DropTable(
                name: "TranscoSiretStart");

            migrationBuilder.DropTable(
                name: "EDI_DOSSIER");

            migrationBuilder.DropTable(
                name: "LOG_EDI_IMPORT_FICHIER");
        }
    }
}
