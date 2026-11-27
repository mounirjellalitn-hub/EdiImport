using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EDIImportSOR.Model.Contexts.EdiImport;

[Table("CHEMIN_SFTP_EXPORT")]
public partial class CheminSftpExport
{
    [Key]
    public int Id { get; set; }

    [MaxLength(50)]
    [Column(TypeName = "varchar(50)")]
    public string? Ett { get; set; }

    [MaxLength(20)]
    [Column(TypeName = "varchar(20)")]
    public string? Siren { get; set; }

    [MaxLength(50)]
    [Column(TypeName = "varchar(50)")]
    public string? GroupeFin { get; set; }

    [MaxLength(15)]
    [Column(TypeName = "varchar(15)")]
    public string? TypeFlux { get; set; }

    [MaxLength(200)]
    [Column(TypeName = "varchar(200)")]
    public string? CheminRepertoire { get; set; }

    [MaxLength(10)]
    [Column(TypeName = "varchar(10)")]
    public string? TypeFichier { get; set; }

    public bool? IndActif { get; set; }

    public int? IdGroupe { get; set; }
}