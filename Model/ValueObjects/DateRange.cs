namespace EDIImportSOR.Model.ValueObjects;
public class DateRange
{
    public DateOnly? Start { get; init; }
    public DateOnly? End { get; init; }

    public DateRange(DateOnly? start, DateOnly? end)
    {
        if (start != null & end != null && end < start)
        {
            throw new Exception("La date de fin ne peut pas être inférieur à la date de début");
        }
        Start = start;
        End = end;
    }
    public int? GetTotalDays()
    {
        if (Start == null || End == null) return null;
        else return End.Value.DayNumber - Start.Value.DayNumber + 1;
    }

    public string GetFormattedRange()
    {
        if (Start == null && End == null) return string.Empty;
        else if (Start != null && End != null) return $"du {Start.Value:dd/MM/yyyy} au {End.Value:dd/MM/yyyy}";
        else if (Start != null) return $"à partir du {Start.Value:dd/MM/yyyy}";
        else if (End != null) return $"jusqu'au {End.Value:dd/MM/yyyy}";
        else return string.Empty;
    }
}