namespace EDIImportSOR.Model.ValueObjects;

public class Duree
{
    public int? Heure { get; set; }
    public int? Minute { get; set; }

    public Duree(decimal? duree)
    {
        Heure = ValidateHeure(duree);
        Minute = ValidateMinute(duree);
    }

    public Duree(int? heure, int? minute)
    {
        Heure = ValidateHeure(heure);
        Minute = ValidateMinute(minute);
    }

    private static int? ValidateHeure(decimal? valeur)
    {
        if (valeur == null) return null;
        if (valeur < 0) throw new Exception($"La durée {valeur} n'est pas valide.");

        return (int)Math.Truncate((decimal)valeur);
    }

    private static int? ValidateMinute(decimal? valeur)
    {
        if (valeur == null) return null;
        if (valeur < 0) throw new Exception($"La durée {valeur} n'est pas valide.");
        decimal? heure = Math.Truncate((decimal)valeur);
        decimal? minute = Math.Round((decimal)(valeur - heure) * 0.6M * 100);
        return (int)minute;
    }

    private static int? ValidateHeure(int? valeur)
    {
        if (valeur == null) return valeur;
        if (valeur < 0) throw new Exception($"Le nombre d'heure {valeur} n'est pas valide.");
        return valeur;
    }


    private static int? ValidateMinute(int? valeur)
    {
        if (valeur == null) return valeur;
        if (valeur > 60 || valeur < 0) throw new Exception($"Le nombre de minute {valeur} n'est pas valide.");
        return valeur;
    }
}