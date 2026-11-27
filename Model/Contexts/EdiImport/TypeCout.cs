using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EDIImportSOR.Model.Contexts.EdiImport;

[Table("TYPE_COUT")]
public partial class TypeCout
{
    [Key]
    public int Id { get; set; }
    
    public int IdTypeCoutSor { get; set; }

    [MaxLength(30)]
    [Column(TypeName = "varchar(30)")]
    public required string TypeCoutGlobal { get; set; }
   
}