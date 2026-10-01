namespace EDIImportSOR.Model.ValueObjects;

public class DureeHebdomadaire(int? heure, int? minute)
{
    public int? Heure { get; set; } = ValidateHeure(heure);
    public int? Minute { get; set; } = ValidateMinute(minute);

    private static int? ValidateHeure(int? valeur)
    {
        if (valeur == null) return valeur;
        if (valeur < 0) throw new Exception($"Le nombre d'heure dans la semaine {valeur} n'est pas valide.");
        return valeur;
    }


    private static int? ValidateMinute(int? valeur)
    {
        if (valeur == null) return valeur;
        if (valeur > 60 || valeur < 0) throw new Exception($"Le nombre de minute {valeur} n'est pas valide.");
        return valeur;
    }

}
