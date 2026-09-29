using EDIImportSOR.Core.Interfaces;
using Renci.SshNet;
using Renci.SshNet.Sftp;

namespace EDIImportSOR.Services
{
    /// <summary>
    /// Legacy application-facing utility service. Business callers keep using
    /// <see cref="IUtilsService"/> unchanged; the actual file-system, ZIP and
    /// SFTP work has been moved to dedicated Infrastructure adapters so that
    /// this class no longer constructs <see cref="SftpClient"/> instances or
    /// reads configuration directly.
    /// </summary>
    public class UtilsService : IUtilsService
    {
        private readonly ILogService _logService;
        private readonly IFileArchiveService _fileArchiveService;
        private readonly ISftpTransferService _sftpTransferService;
        private readonly ISftpClientOperations _sftpClientOperations;
        private readonly ITextEncodingService _textEncodingService;

        public UtilsService(
            ILogService logService,
            IFileArchiveService fileArchiveService,
            ISftpTransferService sftpTransferService,
            ISftpClientOperations sftpClientOperations,
            ITextEncodingService textEncodingService)
        {
            _logService = logService;
            _fileArchiveService = fileArchiveService;
            _sftpTransferService = sftpTransferService;
            _sftpClientOperations = sftpClientOperations;
            _textEncodingService = textEncodingService;
        }

        /// <summary>
        /// Calcule le nombre de jours ouvrés entre deux dates en excluant les weekends et les jours fériés
        /// </summary>
        /// <param name="dateDebut">Date de début</param>
        /// <param name="dateFin">Date de fin</param>
        /// <returns>Nombre de jours ouvrés</returns>
        public int GetNombreJoursOuvres(DateTime dateDebut, DateTime dateFin)
        {
            try
            {
                List<DateTime> joursFeries = GetHolidays(dateDebut.Year);
                if (dateFin.Year != dateDebut.Year)
                    joursFeries.AddRange(GetHolidays(dateFin.Year));

                int nbJoursOuvres = 0;
                DateTime dateActuelle = dateDebut;

                while (dateActuelle <= dateFin)
                {
                    if (dateActuelle.DayOfWeek != DayOfWeek.Sunday)
                    {
                        if (!joursFeries.Any(j => j.Date == dateActuelle.Date))
                        {
                            nbJoursOuvres++;
                        }
                    }

                    dateActuelle = dateActuelle.AddDays(1);
                }

                return nbJoursOuvres;
            }
            catch (Exception exc)
            {
                _logService.WriteLog(exc);
                return 0;
            }
        }

        public bool CreateFinalDir(string sCheminInitial, ref string r_sCheminFinal, bool archiver)
        {
            var result = _fileArchiveService.CreateFinalDirectory(sCheminInitial, out var finalPath, archiver);
            r_sCheminFinal = finalPath;
            return result;
        }

        public bool GenFilesEttFtp(SftpClient sftpClient, string sCheminFTP, string msFichierGenere)
        {
            return _sftpClientOperations.UploadAndArchive(sftpClient, sCheminFTP, msFichierGenere);
        }

        public void ListDirectory(SftpClient client, string dirName, bool indFilesInSubDirectory, ref List<ISftpFile> files)
        {
            files.AddRange(_sftpClientOperations.ListDirectory(client, dirName, indFilesInSubDirectory));
        }

        public StringReader readFileAsUtf8Text(StreamReader text)
        {
            return _textEncodingService.ConvertToUtf8(text);
        }

        /// <summary>
        /// Converti le texte du fichier dont le nom est en paramètre en UTF-8
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public StringReader readFileAsUtf8(string fileName)
        {
            return _textEncodingService.ConvertToUtf8(fileName);
        }

        public string? ToUpperWithoutAccents(string? text)
        {
            return _textEncodingService.RemoveAccents(text);
        }

        /// <summary>
        /// Fait un backup d'un fichier
        /// </summary>
        /// <param name="sFileFullName"></param>
        /// <param name="cheminDestination"></param>
        /// <returns></returns>
        public bool BackUp(string sFileFullName, string? cheminDestination)
        {
            return _fileArchiveService.BackupFile(sFileFullName, cheminDestination);
        }

        public bool CreateFinalDirectory(string initialPath, out string finalPath, bool archiveMode)
        {
            return _fileArchiveService.CreateFinalDirectory(initialPath, out finalPath, archiveMode);
        }

        public bool GetFormattedDate(out string date)
        {
            try
            {
                date = DateTime.Now.ToString("yyyyMMdd");
                return true;
            }
            catch (Exception exc)
            {
                _logService.WriteLog(exc);
                date = string.Empty;
                return false;
            }
        }

        public bool BackupFile(string fileFullName, string? destinationPath)
        {
            return _fileArchiveService.BackupFile(fileFullName, destinationPath);
        }

        public StringReader ReadFileAsUtf8(string fileName)
        {
            return _textEncodingService.ConvertToUtf8(fileName);
        }

        public async Task<bool> UploadFileViaSftpAsync(
            string localFilePath,
            string remotePath,
            Renci.SshNet.ConnectionInfo connectionInfo,
            CancellationToken cancellationToken = default)
        {
            return await _sftpTransferService.UploadFileAsync(localFilePath, remotePath, connectionInfo, cancellationToken);
        }

        public async Task<bool> UploadZippedFileViaSftpAsync(
            string localFilePath,
            string remotePath,
            Renci.SshNet.ConnectionInfo connectionInfo,
            CancellationToken cancellationToken = default)
        {
            return await _sftpTransferService.UploadZipFileAsync(localFilePath, remotePath, connectionInfo, cancellationToken);
        }

        public bool CreateZipFile(ref string fileFullName)
        {
            return _sftpTransferService.CreateZipArchive(ref fileFullName);
        }

        public bool GenFilesEttFtp(string sCheminFTP, string msFichierGenere, Renci.SshNet.ConnectionInfo connectionInfo)
        {
            return _sftpTransferService.UploadFile(msFichierGenere, sCheminFTP, connectionInfo);
        }

        /// <summary>
        /// Génère tous les fichiers de l'ETT FTP en format ZIP
        /// </summary>
        /// <param name="sCheminFTP">Chemin du fichier ftp</param>
        /// <param name="msFichierGenere">Chemin du fichier local</param>
        /// <returns>vrai si tout s'est bien passé</returns>
        public bool GenFilesEttZipFtp(string sCheminFTP, string msFichierGenere, Renci.SshNet.ConnectionInfo connectionInfo)
        {
            return _sftpTransferService.UploadZipFile(msFichierGenere, sCheminFTP, connectionInfo);
        }

        /// <summary>
        /// Retourne La date de Paques
        /// </summary>
        /// <param name="year"></param>
        /// <returns></returns>
        private DateTime Paques(int year)
        {
            int a = year % 19;
            int b = year / 100;
            int c = (b - (b / 4) - ((8 * b + 13) / 25) + (19 * a) + 15) % 30;
            int d = c - (c / 28) * (1 - (c / 28) * (29 / (c + 1)) * ((21 - a) / 11));
            int e = d - ((year + (year / 4) + d + 2 - b + (b / 4)) % 7);
            int mois = 3 + ((e + 40) / 44);
            int jour = e + 28 - (31 * (mois / 4));
            return new DateTime(year, mois, jour);
        }

        /// <summary>
        /// Lundi de paques
        /// </summary>
        /// <param name="year"></param>
        /// <returns></returns>
        private DateTime PaquesLundi(int year)
        {
            return Paques(year).AddDays(1);
        }

        /// <summary>
        /// La date De l'Ascenssion
        /// </summary>
        /// <param name="year"></param>
        /// <returns></returns>
        private DateTime Ascension(int year)
        {
            return Paques(year).AddDays(39);
        }

        /// <summary>
        /// Liste des jours feriés
        /// </summary>
        /// <param name="year">l'anné dont on veut la liste des jours feriés</param>
        /// <returns>Liste des jours feriés</returns>
        public List<DateTime> GetHolidays(int year)
        {
            var holidays = new List<DateTime>();

            // jour de l'an
            holidays.Add(new DateTime(year, 1, 1));
            // 1er mai (fête du Travail)
            holidays.Add(new DateTime(year, 5, 1));
            // 8er mai (Armistice 1945)
            holidays.Add(new DateTime(year, 5, 8));
            // 14 juillet (Fête Nationale)
            holidays.Add(new DateTime(year, 7, 14));
            // 15 août (Assomption)
            holidays.Add(new DateTime(year, 8, 15));
            // 1er novembre (Toussaint)
            holidays.Add(new DateTime(year, 11, 1));
            // 11 Novembre (Armistice 1918)
            holidays.Add(new DateTime(year, 11, 11));
            // 25 décembre (Noël)
            holidays.Add(new DateTime(year, 12, 25));

            // Lundi de Pâques (lundi après Pâques)
            holidays.Add(PaquesLundi(year));

            // Ascension (6e jeudi (39j) après Pâques)
            holidays.Add(Ascension(year));

            return holidays;
        }

        /// <summary>
        /// Prochain jour ouvré en tenant compte que pentecote n'est pas un jour férié
        /// </summary>
        /// <param name="day"></param>
        /// <returns>la date du prochain jour ouvré</returns>
        public DateTime GetNextOpenDay(DateTime day)
        {
            return GetNextOpenDay(day, false);
        }

        /// <summary>
        /// Prochain jour ouvré
        /// </summary>
        /// <param name="day">la date du jour pour lequel on veut connaitre le prochain jour ouvré</param>
        /// <param name="isPentecoteHoliday">true si le lundi de pentecote est considéré comme un jour férié
        /// false sinon</param>
        /// <returns>la date du prochain jour ouvré</returns>
        public DateTime GetNextOpenDay(DateTime day, bool isPentecoteHoliday)
        {
            DateTime nextDay = day.AddDays(1);
            if (nextDay.DayOfWeek == DayOfWeek.Saturday
                || nextDay.DayOfWeek == DayOfWeek.Sunday)
            {
                return GetNextOpenDay(nextDay);
            }
            List<DateTime> holidays = GetHolidays(nextDay.Year);
            foreach (DateTime holiday in holidays)
            {
                if (nextDay.Equals(holiday))
                {
                    return GetNextOpenDay(nextDay);
                }
            }
            return nextDay;
        }
    }
}
