using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EDIImportSOR.Model.Contexts.EdiImport;

[Table("CHEMIN_SFTP")]
public partial class CheminSftp
{
    [Key]
    public int Id { get; set; }

    [MaxLength(20)]
    [Column(TypeName = "varchar(20)")]
    public string? Ett { get; set; }

    [MaxLength(15)]
    [Column(TypeName = "varchar(15)")]
    public string? Emetteur { get; set; }

    [MaxLength(200)]
    [Column(TypeName = "varchar(200)")]
    public string? CheminRepertoire { get; set; }

    [MaxLength(10)]
    [Column(TypeName = "varchar(10)")]
    public string? TypeFichier { get; set; }

    [MaxLength(200)]
    [Column(TypeName = "varchar(200)")]
    public string? CheminRetour { get; set; }

    public bool? IndActif { get; set; }

    public virtual ICollection<LogEdiImportFichier> LogEdiImportFichiers { get; set; } = new List<LogEdiImportFichier>();
}
