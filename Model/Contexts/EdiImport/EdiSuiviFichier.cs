using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EDIImportSOR.Model.Contexts.EdiImport;

[Table("EDI_SUIVI_FICHIER")]
public partial class EdiSuiviFichier
{
    [Key]
    public int Id { get; set; }

    /// <summary>Identifiant du passage du job : permet de regrouper et comparer les photos.</summary>
    public Guid IdExecution { get; set; }
    public DateTime DateAnalyse { get; set; }

    // Origine du fichier
    public string? Ett { get; set; }
    public bool? CheminActif { get; set; }          // état du chemin au moment de l'analyse
    [ForeignKey(nameof(IdImportFichierNavigation))]
    public int IdImportFichier { get; set; }
    public virtual LogEdiImportFichier IdImportFichierNavigation { get; set; } = null!;

    // Volumétrie
    public int NombreDossiersAf { get; set; }       // balises ReferenceETT
    public int NombreDossiersPro { get; set; }      // balises ReferenceAtp
    public int NombreDossiersImportes { get; set; } // lignes EdiDossier déjà créées pour ce fichier
    public bool IndFichierTraite { get; set; }      // étape ImportDossier terminée
    public long? TailleFichier { get; set; }
    public DateTime? DateModificationFichier { get; set; } // seulement si SftpFileEntry l'expose

    // Diagnostic
    public bool IndErreurLecture { get; set; }
    public string? MessageErreur { get; set; }
}