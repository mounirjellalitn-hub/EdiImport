namespace EDIImportSOR.Services
{
    public interface ILogService
    {
        void WriteLog(string message);
        void WriteLog(string message, string fichier);
        void WriteLog(Exception exception);
        void WriteLog(string message, bool display);
    }
}