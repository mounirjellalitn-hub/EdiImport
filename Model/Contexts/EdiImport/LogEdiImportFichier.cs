using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EDIImportSOR.Model.Contexts.EdiImport;

[Table("LOG_EDI_IMPORT_FICHIER")]
public partial class LogEdiImportFichier
{
    [Key]
    public int Id { get; set; }

    [MaxLength(100)]
    [Column(TypeName = "varchar(100)")]
    public string? NomFichier { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateCreation { get; set; }

    public bool? IndFichierValide { get; set; }

    public int? IdCheminSftp { get; set; }

    [ForeignKey(nameof(IdCheminSftp))]
    public virtual CheminSftp? IdCheminSftpNavigation { get; set; }

    public virtual ICollection<LogEdiImportEtape> LogEdiImportEtapes { get; set; } = new List<LogEdiImportEtape>();
}
