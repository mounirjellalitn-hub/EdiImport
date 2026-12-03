using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EDIImportSOR.Model.Contexts.EdiImport;

[Table("EDI_DOSSIER")]
public partial class EdiDossier
{
    [Key]
    public int Id { get; set; }

    [MaxLength(50)]
    [Column(TypeName = "varchar(50)")]
    public string? UidCode { get; set; }

    [MaxLength(50)]
    [Column("UidCodeDR", TypeName = "varchar(50)")]
    public string? UidCodeDr { get; set; }

    [MaxLength(50)]
    [Column(TypeName = "varchar(50)")]
    public string? RefDossierEtt { get; set; }

    [MaxLength(20)]
    [Column(TypeName = "varchar(20)")]
    public string? TypeDossier { get; set; }

    [ForeignKey(nameof(IdImportFichierNavigation))]
    public int? IdImportFichier { get; set; }

    public virtual LogEdiImportFichier? IdImportFichierNavigation { get; set; }

    [MaxLength(50)]
    [Column(TypeName = "varchar(50)")]
    public string? CodeDossierSor { get; set; }

    public bool? IndTraite { get; set; }

    [Column("IndTraiteDR")]
    public bool? IndTraiteDr { get; set; }

    [MaxLength(50)]
    [Column("CodeDRSor", TypeName = "varchar(50)")]
    public string? CodeDrsor { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateEnvoi { get; set; }

    [Column("DateEnvoiDR", TypeName = "datetime")]
    public DateTime? DateEnvoiDr { get; set; }

    [MaxLength(1000)]
    [Column(TypeName = "varchar(1000)")]
    public string? Anomalie { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateCreation { get; set; }

    [Column("JSonDossierEnvoye")]
    public string? JsonDossierEnvoye { get; set; }

    [Column("JSonDREnvoye")]
    public string? JsonDrenvoye { get; set; }

    public virtual ICollection<EdiStagiaire> EdiStagiaires { get; set; } = new List<EdiStagiaire>();
}