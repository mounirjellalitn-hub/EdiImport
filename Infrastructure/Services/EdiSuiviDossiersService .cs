using EDIImportSOR.Core.Interfaces;
using EDIImportSOR.Core.Xml;
using EDIImportSOR.Model.Contexts.EdiImport;
using Hangfire;
using System.Text.RegularExpressions;
using System.Xml;

namespace EDIImportSOR.Infrastructure.Services;

public sealed class EdiSuiviDossiersService : IEdiSuiviDossiersService
{
    private readonly ImportEdiContext _context;
    private readonly ILogEdiImportFichierRepository _logFichierRepository;
    private readonly ISftpService _sftpService;
    private readonly ILogService _logService;

    public EdiSuiviDossiersService(
        ImportEdiContext context,
        ISftpService sftpService,
        IXmlImportValidationService xmlValidationService,
        ILogService logService,
        ILogEdiImportFichierRepository logFichierRepository)
    {
        _context = context;
        _logFichierRepository = logFichierRepository;
        _sftpService = sftpService;
        _logService = logService;
    }

    [DisableConcurrentExecution(timeoutInSeconds: 600)]
    [AutomaticRetry(Attempts = 0)]
    public void AnalyserDossiersRestants()
    {
        var idExecution = Guid.NewGuid();
        var dateAnalyse = DateTime.Now;
        var sftp = _sftpService.CreateSession(); // si ISftpSession est IDisposable : using var
        sftp.Connect();

        // Tous les chemins, actifs ou non
        var chemins = _context.CheminSftps.ToList();

        foreach (var chemin in chemins)
        {
            var repertoire = chemin.CheminRepertoire ?? "";
            if (string.IsNullOrWhiteSpace(repertoire)) continue;

            try
            {
                var fichiers = sftp.ListDirectory(repertoire)
                    .Where(f => !f.IsDirectory
                                && f.Name.EndsWith(".xml", StringComparison.OrdinalIgnoreCase)
                                && !f.Name.Contains("Etablissement_Groupe_"))
                    .OrderBy(f => f.Name);

                foreach (var fichier in fichiers)
                {
                    var filePath = repertoire.EndsWith("/") ? repertoire + fichier.Name : repertoire + "/" + fichier.Name;
                    AnalyserFichier(sftp, filePath, idExecution, dateAnalyse);
                }
            }
            catch (Exception ex)
            {
                _logService.WriteLog($"Suivi AF : erreur sur le chemin {repertoire} - {ex.Message}");
            }
        }
        _context.SaveChanges();
    }


    private void AnalyserFichier(ISftpSession sftp, string filePath,
                                 Guid idExecution, DateTime dateAnalyse)
    {
        var fichierImport = _logFichierRepository.GetOrCreate(filePath);
        var suivi = _context.EdiSuiviFichiers.Local
            .FirstOrDefault(x => x.IdImportFichierNavigation == fichierImport);

        if (suivi is null && fichierImport.Id != 0)
        {
            suivi = _context.EdiSuiviFichiers
                .FirstOrDefault(x => x.IdImportFichier == fichierImport.Id);
        }

        suivi ??= new EdiSuiviFichier
        {
            IdImportFichierNavigation = fichierImport
        };

        suivi.IdExecution = idExecution;
        suivi.DateAnalyse = dateAnalyse;
        suivi.IndErreurLecture = false;
        suivi.MessageErreur = null;

        try
        {
            var (af, pro) = CompterDossiers(sftp, filePath);
            suivi.NombreDossiersAf = af;
            suivi.NombreDossiersPro = pro;
        }
        catch (Exception ex)
        {
            suivi.IndErreurLecture = true;
            suivi.MessageErreur = ex.Message.Length > 2000 ? ex.Message[..2000] : ex.Message;
        }

        if (suivi.Id == 0 && !_context.EdiSuiviFichiers.Local.Contains(suivi))
        {
            _context.EdiSuiviFichiers.Add(suivi);
        }
    }

    private static (int Af, int Pro) CompterDossiers(ISftpSession sftp, string filePath)
    {
        using var txt = sftp.OpenText(filePath);
        var xml = Regex.Replace(txt.ReadToEnd(),
            @"&(?!(?:amp|lt|gt|quot|apos|#\d+|#x[0-9a-fA-F]+);)", "&amp;");

        using var reader = XmlReader.Create(new StringReader(xml),
            new XmlReaderSettings { DtdProcessing = DtdProcessing.Ignore });

        var tagAf = DossierXmlTag.ReferenceEtt.ToTagName();
        const string tagPro = "ReferenceAtp"; // remplace par l'équivalent de l'enum si tu en as un

        int af = 0, pro = 0;
        while (reader.Read())
        {
            if (reader.NodeType != XmlNodeType.Element) continue;
            if (reader.Name == tagAf) af++;
            else if (reader.Name == tagPro) pro++;
        }
        return (af, pro);
    }
}