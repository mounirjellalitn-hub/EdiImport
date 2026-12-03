using EDIImportSOR.Core.Interfaces;
using EDIImportSOR.Core.Xml;
using EDIImportSOR.Model.Contexts.EdiImport;
using EDIImportSOR.Model.Enums;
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
                    AnalyserFichier(sftp, chemin, filePath, idExecution, dateAnalyse);
                }
            }
            catch (Exception ex)
            {
                _logService.WriteLog($"Suivi AF : erreur sur le chemin {repertoire} - {ex.Message}");
            }
        }
        _context.SaveChanges();
    }


    private void AnalyserFichier(ISftpSession sftp, CheminSftp chemin, string filePath,
                                 Guid idExecution, DateTime dateAnalyse)
    {
        var suivi = new EdiSuiviFichier
        {
            IdExecution = idExecution,
            DateAnalyse = dateAnalyse,
            Ett = chemin.Ett,
            CheminActif = chemin.IndActif,
            IdImportFichierNavigation = _logFichierRepository.GetOrCreate(filePath)
        };

        try
        {
            var (af, pro) = CompterDossiers(sftp, filePath);
            suivi.NombreDossiersAf = af;
            suivi.NombreDossiersPro = pro;
            suivi.NombreDossiersImportes = _context.EdiDossiers.Count(d => d.IdImportFichierNavigation != null && d.IdImportFichierNavigation.NomFichier == filePath);
            suivi.IndFichierTraite = _context.LogEdiImportFichiers
                .Join(_context.LogEdiImportEtapes, f => f.Id, e => e.IdImportFichier, (f, e) => new { f, e })
                .Any(x => x.f.NomFichier == filePath
                          && x.e.NomEtape == NomEtapeEnum.ImportDossier.ToString()
                          && x.e.StatutEtape == StatutEtapeEnum.Completed.ToString());
        }
        catch (Exception ex)
        {
            suivi.IndErreurLecture = true;
            suivi.MessageErreur = ex.Message.Length > 2000 ? ex.Message[..2000] : ex.Message;
        }

        _context.EdiSuiviFichiers.Add(suivi);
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