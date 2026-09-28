using ICSharpCode.SharpZipLib.Zip;
using Microsoft.VisualBasic;
using Org.BouncyCastle.Utilities.Zlib;
using Renci.SshNet;
using Renci.SshNet.Sftp;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace EDIImportSOR.Services
{
    public class UtilsService : IUtilsService
    {
        private readonly ILogService _logService;

        public UtilsService(ILogService logService)
        {
            _logService = logService;
        }
        
        /// <summary>
        /// Calcule le nombre de jours ouvrés entre deux dates en excluant les weekends et les jours fériés
        /// </summary>
        /// <param name="dateDebut">Date de début</param>
        /// <param name="dateFin">Date de fin</param>
        /// <param name="joursFeries">Liste des jours fériés à exclure</param>
        /// <returns>Nombre de jours ouvrés</returns>
        public  int GetNombreJoursOuvres(DateTime dateDebut, DateTime dateFin)
        {
            try
            {

                List<DateTime> joursFeries = GetHolidays(dateDebut.Year);
                if(dateFin.Year != dateDebut.Year)
                    joursFeries.AddRange(GetHolidays(dateFin.Year));

                int nbJoursOuvres = 0;
                DateTime dateActuelle = dateDebut;

                // Parcourir chaque jour entre les deux dates
                while (dateActuelle <= dateFin)
                {
                    // Vérifier que ce n'est pas un weekend (samedi = 6, dimanche = 0)
                    if (/*dateActuelle.DayOfWeek != DayOfWeek.Saturday &&*/ dateActuelle.DayOfWeek != DayOfWeek.Sunday)
                    {
                        // Vérifier que ce n'est pas un jour férié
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
            try
            {
                if (!Directory.Exists(sCheminInitial))
                {
                    return false;
                }

                string repFinal = sCheminInitial;

                if (archiver)
                {
                    string repDateJour = DateTime.Today.ToString("yyyyMMdd");
                    repFinal = Path.Combine(repFinal, repDateJour);

                    if (!Directory.Exists(repFinal))
                    {
                        Directory.CreateDirectory(repFinal);
                    }
                }

                r_sCheminFinal = repFinal;
                return true;
            }
            catch (Exception exc)
            {
                _logService.WriteLog(exc);
                return false;
            }
        }

        public bool GenFilesEttFtp(SftpClient sftpClient, string sCheminFTP, string msFichierGenere)
        {
            try
            {
                string[] cheminFtpSplit = sCheminFTP.Split('/');
                string[] cheminGenereSplit = msFichierGenere.Split('\\');
                string nomFichierGenerer = cheminGenereSplit[^1];
                string msNomFichierGenere = cheminFtpSplit[^1];

                string cheminFtpArchiveDestination = string.Join("/", cheminFtpSplit.Take(cheminFtpSplit.Length - 1)) + "/";

                for (int i = cheminFtpSplit.Length - 1; i >= 0; i--)
                {
                    if (cheminFtpSplit[i].Equals("in", StringComparison.OrdinalIgnoreCase))
                    {
                        cheminFtpSplit[i] = "Out";
                        break;
                    }
                }

                cheminFtpSplit[^1] = "";
                string cheminFtpDestination = string.Join("/", cheminFtpSplit);

                using (var file = File.OpenRead(msFichierGenere))
                {
                    sftpClient.UploadFile(file, cheminFtpDestination + nomFichierGenerer);
                    sftpClient.ChangePermissions(cheminFtpDestination + nomFichierGenerer, 777);
                }

                string dateArchive = DateTime.Today.ToString("yyyyMMdd");
                string cheminFtpDestinationArchivage = $"{cheminFtpArchiveDestination}{dateArchive}/";

                if (!sftpClient.Exists(cheminFtpDestinationArchivage))
                {
                    sftpClient.CreateDirectory(cheminFtpDestinationArchivage);
                }

                sftpClient.Get(sCheminFTP).MoveTo(cheminFtpDestinationArchivage + msNomFichierGenere);
                _logService.WriteLog($"Fichier de retour créé pour : {msNomFichierGenere}");

                return true;
            }
            catch (Exception exc)
            {
                _logService.WriteLog($"KO : {exc.Message}{(exc.StackTrace != null ? $"\n{exc.StackTrace}" : "")}", false);
                return false;
            }
        }

        public void ListDirectory(SftpClient client, string dirName, bool indFilesInSubDirectory, ref List<ISftpFile> files)
        {
            foreach (var entry in client.ListDirectory(dirName)
                .Where(a => a.Name.Replace(dirName, "") != "." && a.Name.Replace(dirName, "") != ".."))
            {
                if (entry.IsDirectory && indFilesInSubDirectory)
                {
                    ListDirectory(client, entry.FullName, true, ref files);
                }
                else if (!entry.IsDirectory)
                {
                    files.Add(entry);
                }
            }
        }
        public  StringReader readFileAsUtf8Text(StreamReader text)
        {
            Encoding encoding = Encoding.Default;
            String original = String.Empty;

            original = text.ReadToEnd();
            encoding = text.CurrentEncoding;

            if (encoding == Encoding.UTF8)
                return new StringReader(original);

            byte[] encBytes = encoding.GetBytes(original);
            byte[] utf8Bytes = Encoding.Convert(encoding, Encoding.UTF8, encBytes);
            return new StringReader(Encoding.UTF8.GetString(utf8Bytes));
        }
        /// <summary>
        /// Converti le texte du fichier dont le nom est en paramètre en UTF-8
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public StringReader readFileAsUtf8(string fileName)
        {
            Encoding encoding = Encoding.Default;
            String original = String.Empty;

            using (StreamReader sr = new StreamReader(fileName))
            {
                original = sr.ReadToEnd();
                encoding = sr.CurrentEncoding;
                sr.Close();
            }

            if (encoding == Encoding.UTF8)
                return new StringReader(original);

            byte[] encBytes = encoding.GetBytes(original);
            byte[] utf8Bytes = Encoding.Convert(encoding, Encoding.UTF8, encBytes);
            return new StringReader(Encoding.UTF8.GetString(utf8Bytes));
        }

        public string? ToUpperWithoutAccents(string? text)
        {
            if (string.IsNullOrEmpty(text))
                return text;
            text = Regex.Replace(text, @"[\(\)]", "");
            // 1. Sépare les caractères de leurs accents (ex: "é" devient "e" + "´")
            string normalizedString = text.Normalize(NormalizationForm.FormD);
            var stringBuilder = new StringBuilder(capacity: normalizedString.Length);

            // 2. Filtre les signes diacritiques (les accents)
            foreach (char c in normalizedString)
            {
                UnicodeCategory category = CharUnicodeInfo.GetUnicodeCategory(c);
                if (category != UnicodeCategory.NonSpacingMark)
                {
                    stringBuilder.Append(c);
                }
            }

            // 3. Recompose la chaîne et passe en majuscules
            return stringBuilder
                .ToString()
                .Normalize(NormalizationForm.FormC)
                .ToUpperInvariant();
        }
        /// <summary>
        /// Fait un backup d'un fichier
        /// </summary>
        /// <param name="sFileFullName"></param>
        /// <param name="cheminDestination"></param>
        /// <returns></returns>
        public bool BackUp(string sFileFullName, string cheminDestination)
        {
            bool ok = true;
            string cheminSource = "",
                        nomFichierAArchiver = "";
            string[] str = sFileFullName.Split('\\');
            for (int i = 0; i < str.Length; i++)
            {
                if (i < str.Length - 1)
                {
                    cheminSource += str[i];
                    cheminSource += "\\";
                }
                else if (i == str.Length - 1)
                    nomFichierAArchiver = str[i];
            }
            string sToday = (DateTime.Now).ToString("yyyyMMdd");
            string nouveauCheminDestination = cheminDestination + "\\" + sToday;
            try
            {
                // check de la présence du répertoire du jour en cours 
                // et crée le répertoire s'il n'est pas présent
                if (!Directory.Exists(nouveauCheminDestination))
                {
                    Directory.CreateDirectory(nouveauCheminDestination);
                }
                cheminDestination = nouveauCheminDestination;

                // copie
                File.Copy((cheminSource + nomFichierAArchiver),
                    ((cheminDestination.EndsWith("\\")) ? cheminDestination : (cheminDestination + "\\"))
                    + nomFichierAArchiver);
            }
            catch (IOException ex)
            {
                _logService.WriteLog("Erreur sur BackUp - MESSAGE SYSTEM : " + ex.Message);
                ok = false;
            }

            return ok;
        }

        public bool CreateFinalDirectory(string initialPath, out string finalPath, bool archiveMode)
        {
            finalPath = initialPath;

            try
            {
                if (!Directory.Exists(initialPath))
                {
                    finalPath = initialPath;
                    return false;
                }

                if (archiveMode)
                {
                    var dateDirectory = DateTime.Today.ToString("yyyyMMdd");
                    finalPath = Path.Combine(initialPath, dateDirectory);

                    if (!Directory.Exists(finalPath))
                    {
                        Directory.CreateDirectory(finalPath);
                    }
                }
                else
                {
                    finalPath = initialPath;
                }

                return true;
            }
            catch (Exception exc)
            {
                _logService.WriteLog(exc);
                return false;
            }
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
            try
            {
                if (!File.Exists(fileFullName))
                {
                    _logService.WriteLog($"Source file not found for backup: {fileFullName}");
                    return false;
                }

                var fileName = Path.GetFileName(fileFullName);
                var dateStamp = DateTime.Now.ToString("yyyyMMdd");

                destinationPath ??= Path.Combine(Path.GetDirectoryName(fileFullName) ?? string.Empty, "Archive");
                var finalDestination = Path.Combine(destinationPath, dateStamp);

                if (!Directory.Exists(finalDestination))
                {
                    Directory.CreateDirectory(finalDestination);
                }

                var destinationFile = Path.Combine(finalDestination, fileName);
                File.Copy(fileFullName, destinationFile, overwrite: true);

                return true;
            }
            catch (IOException ex)
            {
                _logService.WriteLog($"Error during backup - {ex.Message}");
                return false;
            }
            catch (Exception exc)
            {
                _logService.WriteLog(exc);
                return false;
            }
        }

        public StringReader ReadFileAsUtf8(string fileName)
        {
            using var streamReader = new StreamReader(fileName);
            var original = streamReader.ReadToEnd();
            var encoding = streamReader.CurrentEncoding;

            if (encoding == Encoding.UTF8)
            {
                return new StringReader(original);
            }

            var encBytes = encoding.GetBytes(original);
            var utf8Bytes = Encoding.Convert(encoding, Encoding.UTF8, encBytes);
            return new StringReader(Encoding.UTF8.GetString(utf8Bytes));
        }

        public async Task<bool> UploadFileViaSftpAsync(
            string localFilePath,
            string remotePath,
            Renci.SshNet.ConnectionInfo connectionInfo,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var fileName = Path.GetFileName(localFilePath);
                var remoteDirectory = GetRemoteOutputPath(remotePath);
                var remoteFilePath = $"{remoteDirectory}/{fileName}";

                using var sftp = new SftpClient(connectionInfo);
                await Task.Run(() =>
                {
                    sftp.Connect();
                    using var fileStream = File.OpenRead(localFilePath);
                    sftp.UploadFile(fileStream, remoteFilePath);
                    sftp.ChangePermissions(remoteFilePath, 777);
                    sftp.Disconnect();
                }, cancellationToken);

                return true;
            }
            catch (Exception exc)
            {
                _logService.WriteLog(exc);
                return false;
            }
        }

        public async Task<bool> UploadZippedFileViaSftpAsync(
            string localFilePath,
            string remotePath,
            Renci.SshNet.ConnectionInfo connectionInfo,
            CancellationToken cancellationToken = default)
        {
            try
            {
                if (!CreateZipFile(ref localFilePath))
                {
                    _logService.WriteLog("Failed to create ZIP file");
                    return await UploadFileViaSftpAsync(localFilePath, remotePath, connectionInfo, cancellationToken);
                }

                var result = await UploadFileViaSftpAsync(localFilePath, remotePath, connectionInfo, cancellationToken);

                if (result)
                {
                    _logService.WriteLog($"Zipped file created and uploaded: {Path.GetFileName(localFilePath)}");
                }

                return result;
            }
            catch (Exception exc)
            {
                _logService.WriteLog(exc);
                return false;
            }
        }

        public bool CreateZipFile(ref string fileFullName)
        {
            try
            {
                var zipName = Path.ChangeExtension(fileFullName, ".zip");

                using (var zipOutputStream = new ZipOutputStream(File.Create(zipName)))
                {
                    zipOutputStream.SetLevel(3); // Compression level 0-9

                    var entry = new ZipEntry(Path.GetFileName(fileFullName))
                    {
                        DateTime = DateTime.Now
                    };
                    zipOutputStream.PutNextEntry(entry);

                    using var fileStream = File.OpenRead(fileFullName);
                    var buffer = new byte[4096];
                    int bytesRead;

                    while ((bytesRead = fileStream.Read(buffer, 0, buffer.Length)) > 0)
                    {
                        zipOutputStream.Write(buffer, 0, bytesRead);
                    }

                    zipOutputStream.Finish();
                }

                fileFullName = zipName;
                return true;
            }
            catch (Exception e)
            {
                _logService.WriteLog($"Error compressing file {fileFullName}: {e.Message}");
                return false;
            }
        }

        private string GetRemoteOutputPath(string remotePath)
        {
            var pathParts = remotePath.Split('/');

            for (var i = pathParts.Length - 1; i >= 0; i--)
            {
                if (pathParts[i].Equals("in", StringComparison.OrdinalIgnoreCase))
                {
                    pathParts[i] = "Out";
                    break;
                }
            }

            return string.Join("/", pathParts.Where(p => !string.IsNullOrWhiteSpace(p)));
        }
        
        public bool GenFilesEttFtp(string sCheminFTP, string msFichierGenere, Renci.SshNet.ConnectionInfo connectionInfo)
        {
            try
            {
                string[] sCheminFTPSplit = sCheminFTP.Split('/');
                string[] sCheminGenereSplit = msFichierGenere.Split('\\');
                string sCheminFTPDestination = "";
                string sCheminGenere = msFichierGenere.Substring(0, msFichierGenere.LastIndexOf("\\") - 1);
                string sNomFichierGenerer = sCheminGenereSplit[sCheminGenereSplit.Length - 1];



                for (int i = sCheminFTPSplit.Length - 1; i >= 0; i--)
                {
                    if (sCheminFTPSplit[i].ToLower().Equals("in"))
                    {
                        sCheminFTPSplit[i] = "Out";
                        break;
                    }
                }
                for (int i = 0; i < sCheminFTPSplit.Length; i++)
                {
                    sCheminFTPDestination += "/" + sCheminFTPSplit[i];
                }
                //Envoyer le fichier par FTP
                sCheminFTPDestination += "/";

                using (var sftp = new SftpClient(connectionInfo))
                {
                    sftp.Connect();
                    using (var file = File.OpenRead(msFichierGenere))
                    {
                        sftp.UploadFile(file, sCheminFTPDestination + sNomFichierGenerer);
                        sftp.ChangePermissions(sCheminFTPDestination + sNomFichierGenerer, 777);
                    }

                    sftp.Disconnect();
                }

                return true;
            }
            catch (Exception exc)
            {
                _logService.WriteLog(exc);
                return false;
            }
        }

        /// <summary>
        /// Génère tous les fichiers de l'ETT FTP en format ZIP
        /// </summary>
        /// <param name="sCheminFTP">Chemin du fichier ftp</param>
        /// <param name="msFichierGenere">Chemin du fichier local</param>
        /// <returns>vrai si tout s'est bien passé</returns>
        public bool GenFilesEttZipFtp(string sCheminFTP, string msFichierGenere, Renci.SshNet.ConnectionInfo connectionInfo)
        {
            try
            {
                string[] sCheminFTPSplit = sCheminFTP.Split('/');
                string[] sCheminGenereSplit = msFichierGenere.Split('\\');
                string sCheminFTPDestination = "";
                string sCheminGenere = msFichierGenere.Substring(0, msFichierGenere.LastIndexOf("\\") - 1);
                string sNomFichierGenere = string.Empty;

                if (!CreateZipFile(ref msFichierGenere))
                {
                    _logService.WriteLog("Bef : CreateZipFile");
                    // Si le fichier Zip n'a pas été créé, déposer au moins le fichier xml
                    GenFilesEttFtp(sCheminFTP, msFichierGenere, connectionInfo);
                    return false;
                }

                sNomFichierGenere = Path.GetFileName(msFichierGenere);

                for (int i = sCheminFTPSplit.Length - 1; i >= 0; i--)
                {
                    if (sCheminFTPSplit[i].ToLower().Equals("in"))
                    {
                        sCheminFTPSplit[i] = "Out";
                        break;
                    }
                }
                for (int i = 0; i < sCheminFTPSplit.Length; i++)
                {
                    sCheminFTPDestination += "/" + sCheminFTPSplit[i];
                }
                //Envoyer le fichier par FTP
                sCheminFTPDestination += "/";

                using (var sftp = new SftpClient(connectionInfo))
                {
                    sftp.Connect();
                    using (var file = File.OpenRead(msFichierGenere))
                    {
                        sftp.UploadFile(file, sCheminFTPDestination + sNomFichierGenere);
                        sftp.ChangePermissions(sCheminFTPDestination + sNomFichierGenere, 777);
                    }
                    sftp.Disconnect();
                }

                _logService.WriteLog("Fichier zippé créé : " + sNomFichierGenere);

                return true;
            }
            catch (Exception exc)
            {
                _logService.WriteLog(exc);
                return false;
            }
        }

        /// <summary>
        /// Retourne La date de Paques
        /// </summary>
        /// <param name="year"></param>
        /// <returns></returns>
        private  DateTime Paques(int year)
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
        private  DateTime PaquesLundi(int year)
        {
            return Paques(year).AddDays(1);
        }

        /// <summary>
        /// La date De l'Ascenssion
        /// </summary>
        /// <param name="year"></param>
        /// <returns></returns>
        private  DateTime Ascension(int year)
        {
            return Paques(year).AddDays(39);
        }

        ///// <summary>
        ///// Pentecote
        ///// </summary>
        ///// <param name="year"></param>
        ///// <returns></returns>
        //private  DateTime Pentecote(int year)
        //{
        //    return Paques(year).AddDays(49);
        //}

        ///// <summary>
        ///// Lundi de Pentecote
        ///// </summary>
        ///// <param name="year"></param>
        ///// <returns></returns>
        //private  DateTime PentecoteLundi(int year)
        //{
        //    return Paques(year).AddDays(50);
        //}

        /// <summary>
        /// Liste des jours feriés
        /// </summary>
        /// <param name="year">l'anné dont on veut la liste des jours feriés</param>
        /// false sinon</param>
        /// <returns>Liste des jours feriés</returns>
        public  List<DateTime> GetHolidays(int year)
        {
            var holidays = new List<DateTime>();

            // jour de l'an
            holidays.Add(new DateTime(year, 1, 1));
            //'Jour de l''an');
            // 1er mai (fête du Travail)
            holidays.Add(new DateTime(year, 5, 1));

            // 8er mai (Armistice 1945)
            holidays.Add(new DateTime(year, 5, 8));

            // 15 août (Assomption)
            holidays.Add(new DateTime(year, 7, 14));

            // 15 août (Assomption)
            holidays.Add(new DateTime(year, 8, 15));

            // 1er novembre (Toussaint)
            holidays.Add(new DateTime(year, 11, 1));

            // 11 Novembre (Armistice 1918)
            holidays.Add(new DateTime(year, 11, 11));

            // 25 décembre (Noël)
            holidays.Add(new DateTime(year, 12, 25));
            //(****************************** Fêtes mobiles *********************************
            // Pâques
            //listDate.Add(Paques(year));

            // Lundi de Pâques (lundi après Pâques)
            holidays.Add(PaquesLundi(year));

            // Ascension (6e jeudi (39j) après Pâques)
            holidays.Add(Ascension(year));

            // Pentecôte (7e dimanche (49j) après Pâques)
            //holidays.Add(Pentecote(year));

            //// Lundi de la Pentecôte (lundi après la Pentecôte)
            //holidays.Add(PentecoteLundi(year)); //Ce n'est plus une date fériée

            return holidays;
        }

        /// <summary>
        /// Prochain jour ouvré en tenant compte que pentecote n'est pas un jour férié
        /// </summary>
        /// <param name="day"></param>
        /// <returns>la date du prochain jour ouvré</returns>
        public  DateTime GetNextOpenDay(DateTime day)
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
        public  DateTime GetNextOpenDay(DateTime day, bool isPentecoteHoliday)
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