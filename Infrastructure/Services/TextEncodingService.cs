using System.Text;
using System.Text.RegularExpressions;
using EDIImportSOR.Core.Interfaces;
using EDIImportSOR.Core.Interfaces;

namespace EDIImportSOR.Infrastructure.Services;

public sealed class TextEncodingService : ITextEncodingService
{
    private readonly ILogService _logService;

    public TextEncodingService(ILogService logService)
    {
        _logService = logService;
    }

    public StringReader ConvertToUtf8(string filePath)
    {
        try
        {
            using var reader = new StreamReader(filePath);
            return ConvertToUtf8(reader);
        }
        catch (Exception exc)
        {
            _logService.WriteLog(exc);
            return new StringReader(string.Empty);
        }
    }

    public StringReader ConvertToUtf8(StreamReader reader)
    {
        try
        {
            var original = reader.ReadToEnd();
            var encoding = reader.CurrentEncoding ?? Encoding.Default;

            if (encoding == Encoding.UTF8)
            {
                return new StringReader(original);
            }

            var encBytes = encoding.GetBytes(original);
            var utf8Bytes = Encoding.Convert(encoding, Encoding.UTF8, encBytes);
            return new StringReader(Encoding.UTF8.GetString(utf8Bytes));
        }
        catch (Exception exc)
        {
            _logService.WriteLog(exc);
            return new StringReader(string.Empty);
        }
    }

    public string RemoveAccents(string? text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return text ?? string.Empty;
        }

        text = Regex.Replace(text, @"[\(\)]", string.Empty);
        var normalizedString = text.Normalize(NormalizationForm.FormD);
        var stringBuilder = new StringBuilder(normalizedString.Length);

        foreach (var c in normalizedString)
        {
            var category = System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c);
            if (category != System.Globalization.UnicodeCategory.NonSpacingMark)
            {
                stringBuilder.Append(c);
            }
        }

        return stringBuilder.ToString().Normalize(NormalizationForm.FormC).ToUpperInvariant();
    }

    public bool IsUtf8Encoded(string filePath)
    {
        try
        {
            using var reader = new StreamReader(filePath, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
            reader.Read();
            return reader.CurrentEncoding.Equals(Encoding.UTF8);
        }
        catch (Exception exc)
        {
            _logService.WriteLog(exc);
            return false;
        }
    }
}
