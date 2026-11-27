using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EDIImportSOR.Model.Contexts.EdiImport;

[Table("EDI_DOSSIER_EXPORT")]
public partial class EdiDossierExport
{
    [Key]
    public int Id { get; set; }

    [MaxLength(50)]
    [Column(TypeName = "varchar(50)")]
    public string? CodeDossierSor { get; set; }

    [MaxLength(50)]
    [Column(TypeName = "varchar(50)")]
    public string? RefDossierEtt { get; set; }

    [MaxLength(50)]
    [Column("ReferenceATP", TypeName = "varchar(50)")]
    public string? ReferenceAtp { get; set; }

    [MaxLength(50)]
    [Column(TypeName = "varchar(50)")]
    public string? ReferenceStagiaire { get; set; }

    [MaxLength(100)]
    [Column(TypeName = "varchar(100)")]
    public string? NomFichier { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateRemboursement { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal? MontantRemb { get; set; }

    [MaxLength(50)]
    [Column(TypeName = "varchar(50)")]
    public string? NumVirement { get; set; }

    [MaxLength(50)]
    [Column(TypeName = "varchar(50)")]
    public string? NomStagiaire { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateDeb { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateFin { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateEnvoi { get; set; }

    [MaxLength(200)]
    [Column(TypeName = "varchar(200)")]
    public string? IntituleFormation { get; set; }

    public string? CommentRemb { get; set; }

    public string? Anomalie { get; set; }

    [MaxLength(50)]
    [Column(TypeName = "varchar(50)")]
    public string? Siren { get; set; }

    [MaxLength(50)]
    [Column(TypeName = "varchar(50)")]
    public string? TypeDossier { get; set; }
    [NotMapped]
    public int IdEntreprise { get; set; }
    [NotMapped]
    public int? IdSupport { get; set; }
    [NotMapped]
    public int? IdNatureModule { get; set; }
    [NotMapped]
    public int? IdIndividuAdhEtablissement { get; set; }
    [NotMapped]
    public string LibelleDRSor { get; set; } = "";
    public decimal? Duree { get; set; }
    public int? IdGroupe { get; set; }

}