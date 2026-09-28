
using EDIImportSOR.Model.Contexts.EdiImport;
using System.Xml;

namespace EDIImportSOR.Services;

/// <summary>
/// Interface for XML building operations
/// </summary>
public interface IEDIImportService
{
    public void RunFirstThenScheduleSecond();
    public void RunSecondThenScheduleThird();
    public void RunThird();
}