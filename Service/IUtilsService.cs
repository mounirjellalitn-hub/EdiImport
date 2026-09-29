namespace EDIImportSOR.Services
{
    public interface IUtilsService
    {
        int GetNombreJoursOuvres(DateTime dateDebut, DateTime dateFin);
        bool CreateFinalDir(string sCheminInitial, ref string r_sCheminFinal, bool archiver);
        StringReader readFileAsUtf8Text(StreamReader text);
        StringReader readFileAsUtf8(string fileName);
        bool BackUp(string sFileFullName, string? cheminDestination);
        /// <summary>
        /// Creates a final directory with optional date-based subdirectory
        /// </summary>
        bool CreateFinalDirectory(string initialPath, out string finalPath, bool archiveMode);

        /// <summary>
        /// Gets the current date formatted as YYYYMMDD
        /// </summary>
        bool GetFormattedDate(out string date);

        /// <summary>
        /// Backs up a file to a destination directory
        /// </summary>
        bool BackupFile(string fileFullName, string? destinationPath);

        /// <summary>
        /// Reads a file and converts it to UTF-8
        /// </summary>
        StringReader ReadFileAsUtf8(string fileName);
        string? ToUpperWithoutAccents(string? text);
    }
}