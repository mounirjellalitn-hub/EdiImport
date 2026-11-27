using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EDIImportSOR.Model.Contexts.EdiImport;

[Table("LOG_EDI_IMPORT_ETAPE")]
public partial class LogEdiImportEtape
{
    [Key]
    public int Id { get; set; }

    [ForeignKey(nameof(IdImportFichierNavigation))]
    public int? IdImportFichier { get; set; }

    [MaxLength(50)]
    [Column(TypeName = "varchar(50)")]
    public string? NomEtape { get; set; }

    [MaxLength(50)]
    [Column(TypeName = "varchar(50)")]
    public string? StatutEtape { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateCreation { get; set; }

    public virtual LogEdiImportFichier? IdImportFichierNavigation { get; set; }
}