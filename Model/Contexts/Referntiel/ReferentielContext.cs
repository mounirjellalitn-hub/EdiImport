using System;
using System.Collections.Generic;
using EDIImportSOR.Model.Contexts.SorAkto;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace EDIImportSOR.Model.Contexts.Referentiel;

public partial class ReferentielContext : DbContext
{   
    public ReferentielContext()
    {       
    }
    public ReferentielContext(DbContextOptions<ReferentielContext> options)
      : base(options)
    {
    }
    public virtual DbSet<InseeStockEtablissement> InseeStockEtablissements { get; set; }

    //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    //    => optionsBuilder.UseSqlServer();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<InseeStockEtablissement>(entity =>
        {
            entity.HasKey(e => e.EtbIdSiret).HasName("PK_INSEE_StockEtablissement__ETB_ID_SIRET");

            entity.ToTable("INSEE_StockEtablissement", "insee");

            entity.HasIndex(e => e.EtbIdSiren, "IX_INSEE_StockEtablissement__ETB_ID_SIREN").HasFillFactor(80);

            entity.HasIndex(e => e.CodePostalEtablissement, "IX_INSEE_StockEtablissement__codePostalEtablissement").HasFillFactor(80);

            entity.Property(e => e.EtbIdSiret)
                .HasMaxLength(14)
                .IsUnicode(false)
                .HasColumnName("ETB_ID_SIRET");
            entity.Property(e => e.ActivitePrincipaleEtablissement)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("activitePrincipaleEtablissement");
            entity.Property(e => e.ActivitePrincipaleRegistreMetiersEtablissement)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("activitePrincipaleRegistreMetiersEtablissement");
            entity.Property(e => e.AnneeEffectifsEtablissement)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("anneeEffectifsEtablissement");
            entity.Property(e => e.CaractereEmployeurEtablissement)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("caractereEmployeurEtablissement");
            entity.Property(e => e.CodeCedex2Etablissement)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("codeCedex2Etablissement");
            entity.Property(e => e.CodeCedexEtablissement)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("codeCedexEtablissement");
            entity.Property(e => e.CodeCommune2Etablissement)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("codeCommune2Etablissement");
            entity.Property(e => e.CodeCommuneEtablissement)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("codeCommuneEtablissement");
            entity.Property(e => e.CodePaysEtranger2Etablissement)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("codePaysEtranger2Etablissement");
            entity.Property(e => e.CodePaysEtrangerEtablissement)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("codePaysEtrangerEtablissement");
            entity.Property(e => e.CodePostal2Etablissement)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("codePostal2Etablissement");
            entity.Property(e => e.CodePostalEtablissement)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("codePostalEtablissement");
            entity.Property(e => e.ComplementAdresse2Etablissement)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("complementAdresse2Etablissement");
            entity.Property(e => e.ComplementAdresseEtablissement)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("complementAdresseEtablissement");
            entity.Property(e => e.DateAlimentation)
                .HasColumnType("date")
                .HasColumnName("date_alimentation");
            entity.Property(e => e.DateCreationEtablissement)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("dateCreationEtablissement");
            entity.Property(e => e.DateDebut)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("dateDebut");
            entity.Property(e => e.DateDernierTraitementEtablissement)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("dateDernierTraitementEtablissement");
            entity.Property(e => e.DenominationUsuelleEtablissement)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("denominationUsuelleEtablissement");
            entity.Property(e => e.DistributionSpeciale2Etablissement)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("distributionSpeciale2Etablissement");
            entity.Property(e => e.DistributionSpecialeEtablissement)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("distributionSpecialeEtablissement");
            entity.Property(e => e.Enseigne1Etablissement)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("enseigne1Etablissement");
            entity.Property(e => e.Enseigne2Etablissement)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("enseigne2Etablissement");
            entity.Property(e => e.Enseigne3Etablissement)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("enseigne3Etablissement");
            entity.Property(e => e.EtablissementSiege)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("etablissementSiege");
            entity.Property(e => e.EtatAdministratifEtablissement)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("etatAdministratifEtablissement");
            entity.Property(e => e.EtbIdNic)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("ETB_ID_NIC");
            entity.Property(e => e.EtbIdSiren)
                .HasMaxLength(9)
                .IsUnicode(false)
                .HasColumnName("ETB_ID_SIREN");
            entity.Property(e => e.IndiceRepetition2Etablissement)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("indiceRepetition2Etablissement");
            entity.Property(e => e.IndiceRepetitionEtablissement)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("indiceRepetitionEtablissement");
            entity.Property(e => e.LibelleCedex2Etablissement)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("libelleCedex2Etablissement");
            entity.Property(e => e.LibelleCedexEtablissement)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("libelleCedexEtablissement");
            entity.Property(e => e.LibelleCommune2Etablissement)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("libelleCommune2Etablissement");
            entity.Property(e => e.LibelleCommuneEtablissement)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("libelleCommuneEtablissement");
            entity.Property(e => e.LibelleCommuneEtranger2Etablissement)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("libelleCommuneEtranger2Etablissement");
            entity.Property(e => e.LibelleCommuneEtrangerEtablissement)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("libelleCommuneEtrangerEtablissement");
            entity.Property(e => e.LibellePaysEtranger2Etablissement)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("libellePaysEtranger2Etablissement");
            entity.Property(e => e.LibellePaysEtrangerEtablissement)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("libellePaysEtrangerEtablissement");
            entity.Property(e => e.LibelleVoie2Etablissement)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("libelleVoie2Etablissement");
            entity.Property(e => e.LibelleVoieEtablissement)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("libelleVoieEtablissement");
            entity.Property(e => e.NombrePeriodesEtablissement)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("nombrePeriodesEtablissement");
            entity.Property(e => e.NomenclatureActivitePrincipaleEtablissement)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("nomenclatureActivitePrincipaleEtablissement");
            entity.Property(e => e.NumeroVoie2Etablissement)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("numeroVoie2Etablissement");
            entity.Property(e => e.NumeroVoieEtablissement)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("numeroVoieEtablissement");
            entity.Property(e => e.StatutDiffusionEtablissement)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("statutDiffusionEtablissement");
            entity.Property(e => e.TrancheEffectifsEtablissement)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("trancheEffectifsEtablissement");
            entity.Property(e => e.TypeVoie2Etablissement)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("typeVoie2Etablissement");
            entity.Property(e => e.TypeVoieEtablissement)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("typeVoieEtablissement");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
