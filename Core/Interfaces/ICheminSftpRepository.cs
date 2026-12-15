using EDIImportSOR.Model.Contexts.EdiImport;

namespace EDIImportSOR.Core.Interfaces;

public interface ICheminSftpRepository
{
    Task<IReadOnlyList<CheminSftp>> GetAllAsync(CancellationToken cancellationToken);

    Task<bool> UpdateAsync(CheminSftp chemin, CancellationToken cancellationToken);
}
