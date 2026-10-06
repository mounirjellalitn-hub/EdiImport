namespace EDIImportSOR.Infrastructure.Services;

internal readonly record struct StagiaireRemuneration(
    decimal? PctTauxCharge,
    decimal? TauxHoraireBrut,
    decimal? TauxHoraireBrutCalcule);

internal static class StagiaireRemunerationCalculator
{
    public static StagiaireRemuneration Calculate(
        decimal? totalRemuneration,
        decimal? tauxHoraireBrut,
        decimal? coefficientMajoration,
        decimal? duree,
        decimal? pctTauxCharge)
    {
        if ((!pctTauxCharge.HasValue || pctTauxCharge.Value == 0)
            && tauxHoraireBrut is decimal taux
            && coefficientMajoration is decimal coefficient
            && duree is decimal heures
            && taux * coefficient * heures != 0)
        {
            pctTauxCharge = (totalRemuneration.GetValueOrDefault() / (taux * coefficient * heures)) - 1;
        }

        if (duree is decimal heuresTaux
            && heuresTaux > 0
            && (!tauxHoraireBrut.HasValue || tauxHoraireBrut.Value == 0)
            && coefficientMajoration is decimal coefficientTaux)
        {
            var denominator = heuresTaux * coefficientTaux * (1 + pctTauxCharge.GetValueOrDefault());
            if (denominator != 0)
            {
                tauxHoraireBrut = totalRemuneration.GetValueOrDefault() / denominator;
            }
        }

        decimal? tauxHoraireBrutCalcule = null;
        if (coefficientMajoration is decimal coefficientCalcule
            && duree is decimal heuresCalculees
            && pctTauxCharge is decimal tauxCharge
            && coefficientCalcule * heuresCalculees * (1 + tauxCharge) > 0)
        {
            tauxHoraireBrutCalcule = totalRemuneration.GetValueOrDefault()
                / (coefficientCalcule * heuresCalculees * (1 + tauxCharge));
        }

        return new StagiaireRemuneration(pctTauxCharge, tauxHoraireBrut, tauxHoraireBrutCalcule);
    }
}
