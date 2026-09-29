namespace EDIImportSOR.Core.Interfaces;

/// <summary>
/// Exposes the "CheminReseau" file-path configuration used by the XML
/// import/export services as strongly named properties, so that those
/// services no longer need to read <c>IConfiguration</c> directly.
/// </summary>
public interface IXmlPathsProvider
{
    string CheminFichiersXMLImport { get; }
    string CheminFichiersXMLExport { get; }
    string CheminFichiersXMLCrees { get; }
    string CheminFichiersZip { get; }
    string CheminFichiersOfInactif { get; }
    string CheminFichiersXMLArchive { get; }
    string CheminXSD { get; }
    string CheminXSDEntrant { get; }
    string CheminFichiersExport { get; }
    string CheminFichiersXMLExportSignature { get; }
    string CheminRepRetourFTP { get; }
    string FinChemin { get; }
}
