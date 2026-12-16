using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace EDIImportSOR.Model.Contexts.EdiImport;

[Table("EDI_SUIVI_FICHIER")]
[Index(nameof(IdImportFichier), IsUnique = true)]
public partial class EdiSuiviFichier
{
    [Key]
    public int Id { get; set; }

    /// <summary>Identifiant du passage du job : permet de regrouper et comparer les photos.</summary>
    public Guid IdExecution { get; set; }
    public DateTime DateAnalyse { get; set; }

    [ForeignKey(nameof(IdImportFichierNavigation))]
    public int IdImportFichier { get; set; }
    public virtual LogEdiImportFichier IdImportFichierNavigation { get; set; } = null!;

    // Volumétrie
    public int NombreDossiersAf { get; set; }       // balises ReferenceETT
    public int NombreDossiersPro { get; set; }      // balises ReferenceAtp
    public bool IndFichierImporte { get; set; }
    public long? TailleFichier { get; set; }
    public DateTime? DateModificationFichier { get; set; } // seulement si SftpFileEntry l'expose

    // Diagnostic
    public bool IndErreurLecture { get; set; }
    public string? MessageErreur { get; set; }
}