using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EDIImportSOR.Model.Contexts.EdiImport;

[Table("TRANSCODAGE_NIVEAUCERTIFICATION")]
public partial class TranscodageNiveaucertification
{
    [Key]
    public int Id { get; set; }

    public int? IdEnum { get; set; }

    [MaxLength(80)]
    [Column(TypeName = "varchar(80)")]
    public string? LibelleEnum { get; set; }

    [Column("IdTT")]
    public int? IdTt { get; set; }

    [MaxLength(120)]
    [Column("LibelleTT", TypeName = "varchar(120)")]
    public string? LibelleTt { get; set; }
}