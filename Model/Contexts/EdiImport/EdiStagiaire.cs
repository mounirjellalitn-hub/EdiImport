using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EDIImportSOR.Model.Contexts.EdiImport;

[Table("EDI_STAGIAIRE")]
public partial class EdiStagiaire
{
    [Key]
    public int Id { get; set; }

    [ForeignKey(nameof(IdDossierNavigation))]
    public int? IdDossier { get; set; }

    [MaxLength(50)]
    [Column(TypeName = "varchar(50)")]
    public string? RefStagiaireEtt { get; set; }

    public int? IdIndividuAdhEtablissement { get; set; }

    public virtual EdiDossier? IdDossierNavigation { get; set; }
}