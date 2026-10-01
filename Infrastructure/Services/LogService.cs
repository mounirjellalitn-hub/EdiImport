using EDIImportSOR.Core.Interfaces;
using EDIImportSOR.Core.Xml;
using Microsoft.Extensions.Configuration;


namespace EDIImportSOR.Infrastructure.Services
{
    public class LogService : ILogService
    {
        private const string LogFileExtension = ".Log";
        private readonly string _cheminLog;
        private string _oldLogFilePath = "";
        private StreamWriter? _logFile;

        public LogService(IConfiguration configuration)
        {
            _cheminLog = configuration.GetValue<string>("CheminReseau:CheminLog") ?? "";
        }

        public void WriteLog(string message)
        {
            WriteLog(message, LoggingTags.DefaultLogFileNamePrefix);
        }

        public void WriteLog(string message, string fichier)
        {
            try
            {
                message = $"{DateTime.Now:yyyy/MM/dd HH:mm:ss} - {message}";
                var logFile = GetLogFile(fichier);

                if (logFile != null)
                {
                    string[] lines = message.Split('\n');
                    foreach (var line in lines)
                    {
                        logFile.WriteLine(line);
                    }
                    logFile.WriteLine("");
                    logFile.Flush();
                    logFile.Close();
                }
            }
            catch (Exception exc)
            {
                System.Diagnostics.EventLog.WriteEntry("Log Source",
                    $"Erreur lors de l'écriture du Log.\nDétail de l'erreur : {exc.Message}",
                    System.Diagnostics.EventLogEntryType.Error);
            }
        }

        public void WriteLog(Exception exception)
        {
            try
            {
                System.Diagnostics.EventLog.WriteEntry("Log Source",
                    $"Erreur lors de l'écriture du Log.\nDétail de l'erreur : {exception.Message}",
                    System.Diagnostics.EventLogEntryType.Error);

                string message = $"{DateTime.Now:yyyy/MM/dd HH:mm:ss} - KO : {exception}";
                var logFile = GetLogFile(LoggingTags.DefaultLogFileNamePrefix);

                if (logFile != null)
                {
                    string[] lines = message.Split('\n');
                    foreach (var line in lines)
                    {
                        logFile.WriteLine(line);
                    }
                    logFile.WriteLine("");
                    logFile.Flush();
                    logFile.Close();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.EventLog.WriteEntry("Log Source",
                    $"Erreur lors de l'écriture du Log.\nDétail de l'erreur : {ex.Message}",
                    System.Diagnostics.EventLogEntryType.Error);
            }
        }

        public void WriteLog(string message, bool display)
        {
            try
            {
                if (display)
                {
                    Console.WriteLine(message);
                }

                message = $"{DateTime.Now:yyyy/MM/dd HH:mm:ss} - {message}";
                var logFile = GetLogFile(LoggingTags.DefaultLogFileNamePrefix);

                if (logFile != null)
                {
                    string[] lines = message.Split('\n');
                    foreach (var line in lines)
                    {
                        logFile.WriteLine(line);
                    }
                    logFile.WriteLine("");
                    logFile.Flush();
                    logFile.Close();
                }
            }
            catch (Exception exc)
            {
                Console.WriteLine($"Erreur:\n\n{exc}");
            }
        }

        private StreamWriter GetLogFile(string nomFichier)
        {
            string today = DateTime.Now.ToString("yyyyMMdd");
            string logFilePath = Path.Combine(_cheminLog, $"{nomFichier}{today}{LogFileExtension}");

            if (_oldLogFilePath != logFilePath)
            {
                _oldLogFilePath = logFilePath;

                string logDirectory = Path.Combine(_cheminLog, "Log");
                if (!Directory.Exists(logDirectory))
                {
                    Directory.CreateDirectory(logDirectory);
                }

                _logFile?.Close();
                DeleteOldFiles();

                _logFile = File.Exists(logFilePath)
                    ? File.AppendText(logFilePath)
                    : File.CreateText(logFilePath);
            }
            else
            {
                _logFile = File.AppendText(logFilePath);
            }

            return _logFile;
        }

        private void DeleteOldFiles()
        {
            var logDirectory = new DirectoryInfo(_cheminLog);

            foreach (var logFile in logDirectory.GetFiles($"*{LogFileExtension}"))
            {
                var daysOld = Math.Abs((logFile.CreationTime - DateTime.Now).Days);
                if (daysOld > 90)
                {
                    logFile.Delete();
                }
            }
        }
    }
}