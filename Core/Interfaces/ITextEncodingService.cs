namespace EDIImportSOR.Core.Interfaces;

public interface ITextEncodingService
{
    StringReader ConvertToUtf8(string filePath);
    StringReader ConvertToUtf8(System.IO.StreamReader reader);
    string RemoveAccents(string? text);
    bool IsUtf8Encoded(string filePath);
}
