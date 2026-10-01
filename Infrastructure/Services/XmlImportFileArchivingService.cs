using EDIImportSOR.Core.Interfaces;

namespace EDIImportSOR.Infrastructure.Services;

/// <summary>
/// Archiving operations specific to the dossier-import flow, composed on
/// top of the generic <see cref="IFileArchiveService"/>.
/// </summary>
public sealed class XmlImportFileArchivingService : IXmlImportFileArchivingService
{
    private readonly ILogService _logService;
    private readonly IFileArchiveService _fileArchiveService;

    public XmlImportFileArchivingService(ILogService logService, IFileArchiveService fileArchiveService)
    {
        _logService = logService;
        _fileArchiveService = fileArchiveService;
    }

    public bool ArchiverFichierCourant(string fileFullName)
    {
        var segments = fileFullName.Split('\\');
        var cheminSource = string.Join("", segments.Take(segments.Length - 1).Select(s => s + "\\"));
        var nomFichier = segments[^1];
        return Archiver(cheminSource, cheminSource, nomFichier);
    }

    public bool Archiver(string cheminSource, string cheminDestination, string nomFichierAArchiver)
    {
        if (!_fileArchiveService.CreateFinalDirectory(cheminDestination, out var cheminRepDest, true))
        {
            _logService.WriteLog("Erreur sur Archiver à l'appel de IFileArchiveService.CreateFinalDirectory");
            return false;
        }

        return _fileArchiveService.MoveFile(cheminSource + nomFichierAArchiver, cheminRepDest + nomFichierAArchiver);
    }

    public bool ArchiverFichierEtablissement(string cheminSource, string cheminDestination, string nomFichierAArchiver)
    {
        if (!Directory.Exists(cheminDestination))
        {
            Directory.CreateDirectory(cheminDestination);
        }

        return _fileArchiveService.MoveFile(cheminSource + nomFichierAArchiver, cheminDestination + nomFichierAArchiver);
    }
}
