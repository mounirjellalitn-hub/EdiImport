using EDIImportSOR.Core.Interfaces;

namespace EDIImportSOR.Infrastructure.Services;

/// <summary>
/// French business-day/holiday calculations (jours ouvrés, jours fériés),
/// extracted out of the former "god service" <c>UtilsService</c>.
/// </summary>
public sealed class BusinessCalendarService : IBusinessCalendarService
{
    private readonly ILogService _logService;

    public BusinessCalendarService(ILogService logService)
    {
        _logService = logService;
    }

    public int GetNombreJoursOuvres(DateTime dateDebut, DateTime dateFin)
    {
        try
        {
            var joursFeries = GetHolidays(dateDebut.Year);
            if (dateFin.Year != dateDebut.Year)
            {
                joursFeries.AddRange(GetHolidays(dateFin.Year));
            }

            var nbJoursOuvres = 0;
            var dateActuelle = dateDebut;

            while (dateActuelle <= dateFin)
            {
                if (dateActuelle.DayOfWeek != DayOfWeek.Sunday
                    && !joursFeries.Any(j => j.Date == dateActuelle.Date))
                {
                    nbJoursOuvres++;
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

    public List<DateTime> GetHolidays(int year)
    {
        var holidays = new List<DateTime>
        {
            new(year, 1, 1),   // Jour de l'an
            new(year, 5, 1),   // Fête du Travail
            new(year, 5, 8),   // Armistice 1945
            new(year, 7, 14),  // Fête Nationale
            new(year, 8, 15),  // Assomption
            new(year, 11, 1),  // Toussaint
            new(year, 11, 11), // Armistice 1918
            new(year, 12, 25), // Noël
            PaquesLundi(year), // Lundi de Pâques
            Ascension(year)    // Ascension
        };

        return holidays;
    }

    public DateTime GetNextOpenDay(DateTime day) => GetNextOpenDay(day, false);

    public DateTime GetNextOpenDay(DateTime day, bool isPentecoteHoliday)
    {
        var nextDay = day.AddDays(1);
        if (nextDay.DayOfWeek == DayOfWeek.Saturday || nextDay.DayOfWeek == DayOfWeek.Sunday)
        {
            return GetNextOpenDay(nextDay);
        }

        var holidays = GetHolidays(nextDay.Year);
        if (holidays.Any(holiday => nextDay.Equals(holiday)))
        {
            return GetNextOpenDay(nextDay);
        }

        return nextDay;
    }

    private static DateTime Paques(int year)
    {
        var a = year % 19;
        var b = year / 100;
        var c = (b - (b / 4) - ((8 * b + 13) / 25) + (19 * a) + 15) % 30;
        var d = c - (c / 28) * (1 - (c / 28) * (29 / (c + 1)) * ((21 - a) / 11));
        var e = d - ((year + (year / 4) + d + 2 - b + (b / 4)) % 7);
        var mois = 3 + ((e + 40) / 44);
        var jour = e + 28 - (31 * (mois / 4));
        return new DateTime(year, mois, jour);
    }

    private static DateTime PaquesLundi(int year) => Paques(year).AddDays(1);

    private static DateTime Ascension(int year) => Paques(year).AddDays(39);
}
