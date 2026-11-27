using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace EDIImportSOR.Model.Contexts.EdiImport;

public partial class ImportEdiContext : DbContext
{
    //IConfiguration config;
    public ImportEdiContext()
    {
    }
    //public ImportEdiContext(IConfiguration config)
    //{
    //    this.config = config;
    //}
    public ImportEdiContext(DbContextOptions<ImportEdiContext> options)
        : base(options)
    {
    }

    public virtual DbSet<CheminSftp> CheminSftps { get; set; }

    public virtual DbSet<CheminSftpExport> CheminSftpExports { get; set; }

    public virtual DbSet<EdiDossier> EdiDossiers { get; set; }

    public virtual DbSet<EdiDossierExport> EdiDossierExports { get; set; }

    public virtual DbSet<EdiStagiaire> EdiStagiaires { get; set; }

    public virtual DbSet<HttpApiCall> HttpApiCalls { get; set; }

    public virtual DbSet<LogEdiImportEtape> LogEdiImportEtapes { get; set; }

    public virtual DbSet<LogEdiImportFichier> LogEdiImportFichiers { get; set; }

    public virtual DbSet<TranscodageCsp> TranscodageCsps { get; set; }

    public virtual DbSet<TranscodageModalitepedagogique> TranscodageModalitepedagogiques { get; set; }

    public virtual DbSet<TranscodageNaturecontrat> TranscodageNaturecontrats { get; set; }

    public virtual DbSet<TranscodageNiveaucertification> TranscodageNiveaucertifications { get; set; }

    public virtual DbSet<TranscodageObjectifformation> TranscodageObjectifformations { get; set; }

    public virtual DbSet<TranscodageObjectifof> TranscodageObjectifofs { get; set; }

    public virtual DbSet<TranscodageTypeformation> TranscodageTypeformations { get; set; }
    public virtual DbSet<TranscodageTypeQualification> TranscodageTypeQualifications { get; set; }
    public virtual DbSet<TypeCout> TypeCouts { get; set; }
    public virtual DbSet<TranscodageOfInactif> TranscodageOfInactifs { get; set; }
    public virtual DbSet<EdiSuiviFichier> EdiSuiviFichiers { get; set; }

    //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    //       => optionsBuilder.UseSqlServer(config.GetValue<string>("ConnectionStrings:dbImportEDI"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Configuration is now handled by data annotations on the entity classes
        // Additional fluent API configurations can be added here if needed
        base.OnModelCreating(modelBuilder);

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}