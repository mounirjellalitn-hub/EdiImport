using EDIImportSOR.Core.Interfaces;
using Microsoft.Extensions.Configuration;

namespace EDIImportSOR.Infrastructure.Services;

public sealed class XmlPathsProvider : IXmlPathsProvider
{
    private readonly IConfiguration _configuration;

    public XmlPathsProvider(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string CheminFichiersXMLImport => _configuration.GetValue<string>("CheminReseau:CheminFichiersXMLImport") ?? string.Empty;

    public string CheminFichiersXMLExport => _configuration.GetValue<string>("CheminReseau:CheminFichiersXMLExport") ?? string.Empty;

    public string CheminFichiersXMLCrees => _configuration.GetValue<string>("CheminReseau:CheminFichiersXMLCrees") ?? string.Empty;

    public string CheminFichiersZip => _configuration.GetValue<string>("CheminReseau:CheminFichiersZip") ?? string.Empty;

    public string CheminFichiersOfInactif => _configuration.GetValue<string>("CheminReseau:CheminFichiersOfInactif") ?? string.Empty;

    public string CheminFichiersXMLArchive => _configuration.GetValue<string>("CheminReseau:CheminFichiersXMLArchive") ?? string.Empty;

    public string CheminXSD => _configuration.GetValue<string>("CheminReseau:CheminXSD") ?? string.Empty;

    public string CheminXSDEntrant => _configuration.GetValue<string>("CheminReseau:CheminXSD_Entrant") ?? string.Empty;

    public string CheminFichiersExport => _configuration.GetValue<string>("CheminReseau:CheminFichiersExport") ?? string.Empty;

    public string CheminFichiersXMLExportSignature => _configuration.GetValue<string>("CheminReseau:CheminFichiersXMLExportSignature") ?? string.Empty;

    public string CheminRepRetourFTP => _configuration.GetValue<string>("CheminReseau:cheminRepRetourFTP") ?? string.Empty;

    public string FinChemin => _configuration.GetValue<string>("CheminReseau:FinChemin") ?? string.Empty;
}
