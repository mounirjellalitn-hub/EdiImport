using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EDIImportSOR.Model.Contexts.EdiImport;

[Table("TRANSCODAGE_MODALITEPEDAGOGIQUE")]
public partial class TranscodageModalitepedagogique
{
    [Key]
    public int Id { get; set; }

    public int? IdEnum { get; set; }

    [MaxLength(80)]
    [Column(TypeName = "varchar(80)")]
    public string? LibelleEnum { get; set; }

    [Column("IdTT")]
    public int? IdTt { get; set; }

    [MaxLength(80)]
    [Column("LibelleTT", TypeName = "varchar(80)")]
    public string? LibelleTt { get; set; }
}