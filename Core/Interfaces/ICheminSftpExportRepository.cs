using EDIImportSOR.Model.Contexts.EdiImport;

namespace EDIImportSOR.Core.Interfaces;

public interface ICheminSftpExportRepository
{
    Task<IReadOnlyList<CheminSftpExport>> GetAllAsync(CancellationToken cancellationToken);

    Task<bool> UpdateAsync(CheminSftpExport chemin, CancellationToken cancellationToken);
}
