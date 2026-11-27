using Microsoft.Extensions.Configuration;

namespace EDIImportSOR.Infrastructure.Configuration;

public sealed class XmlPathsOptions
{
    public const string SectionName = "CheminReseau";

    public string CheminFichiersXMLImport { get; set; } = string.Empty;
    public string CheminFichiersXMLExport { get; set; } = string.Empty;
    public string CheminFichiersXMLCrees { get; set; } = string.Empty;
    public string CheminFichiersZip { get; set; } = string.Empty;
    public string CheminFichiersOfInactif { get; set; } = string.Empty;
    public string CheminFichiersXMLArchive { get; set; } = string.Empty;
    public string CheminXSD { get; set; } = string.Empty;

    [ConfigurationKeyName("CheminXSD_Entrant")]
    public string CheminXSDEntrant { get; set; } = string.Empty;

    public string CheminFichiersExport { get; set; } = string.Empty;
    public string CheminFichiersXMLExportSignature { get; set; } = string.Empty;

    [ConfigurationKeyName("cheminRepRetourFTP")]
    public string CheminRepRetourFTP { get; set; } = string.Empty;

    public string FinChemin { get; set; } = string.Empty;
}