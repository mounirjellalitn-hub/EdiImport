namespace EDIImportSOR.Core.Interfaces;

/// <summary>
/// French business-day/holiday calculations (jours ouvrés, jours fériés),
/// extracted out of the former "god service" <c>UtilsService</c>.
/// </summary>
public interface IBusinessCalendarService
{
    /// <summary>
    /// Number of business days (excluding Sundays and French public
    /// holidays) between <paramref name="dateDebut"/> and
    /// <paramref name="dateFin"/>, inclusive.
    /// </summary>
    int GetNombreJoursOuvres(DateTime dateDebut, DateTime dateFin);

    /// <summary>
    /// French public holidays for the given year, including the movable
    /// feasts (Easter Monday, Ascension).
    /// </summary>
    List<DateTime> GetHolidays(int year);

    /// <summary>
    /// Next business day after <paramref name="day"/>.
    /// </summary>
    DateTime GetNextOpenDay(DateTime day);

    /// <summary>
    /// Next business day after <paramref name="day"/>, optionally treating
    /// Pentecost Monday as a holiday.
    /// </summary>
    DateTime GetNextOpenDay(DateTime day, bool isPentecoteHoliday);
}
