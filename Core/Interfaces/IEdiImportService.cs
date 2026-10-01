namespace EDIImportSOR.Core.Interfaces;

public interface IEdiImportService
{
    void RunFirstThenScheduleSecond();

    void RunSecondThenScheduleThird();

    void RunThird();
}
