using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EDIImportSOR.Model.Contexts.EdiImport;

[Table("TRANSCODAGE_OF_INACTIF")]
public partial class TranscodageOfInactif
{
    [Key]
    public int Id { get; set; }
    
    public required string OfInactif { get; set; }

    public required string OfRemplacement { get; set; }
}