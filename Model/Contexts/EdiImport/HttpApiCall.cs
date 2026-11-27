using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EDIImportSOR.Model.Contexts.EdiImport;

[Table("http_api_call")]
public partial class HttpApiCall
{
    [Key]
    public int Id { get; set; }

    [MaxLength(100)]
    [Column(TypeName = "varchar(100)")]
    public string? RequestUri { get; set; }

    [MaxLength(50)]
    [Column(TypeName = "varchar(50)")]
    public string? RequestMethod { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? RequestDate { get; set; }

    public string? RequestContent { get; set; }

    [MaxLength(50)]
    [Column(TypeName = "varchar(50)")]
    public string? ResponseStatusCode { get; set; }

    public string? ResponseContent { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ResponseDate { get; set; }
}