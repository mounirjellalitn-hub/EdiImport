using EDIImportSOR.Core.Interfaces;
using EDIImportSOR.Core.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EDIImportSOR.Pages;

public sealed class FichiersEnAttenteModel : PageModel
{
    private const int PageSize = 10;
    private readonly IImportDashboardRepository _repository;

    public FichiersEnAttenteModel(IImportDashboardRepository repository)
        => _repository = repository;

    [BindProperty(SupportsGet = true)]
    public int Page { get; set; } = 1;

    public IReadOnlyList<FichierEnAttente> Fichiers { get; private set; } = [];
    public int Total { get; private set; }
    public int TotalPages { get; private set; }

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        if (Page < 1) Page = 1;

        var result = await _repository.GetFichiersEnAttenteAsync(Page, PageSize, cancellationToken);
        Fichiers = result.Elements;
        Total = result.Total;
        TotalPages = (int)Math.Ceiling(Total / (double)PageSize);

        if (TotalPages > 0 && Page > TotalPages)
        {
            Page = TotalPages;
            result = await _repository.GetFichiersEnAttenteAsync(Page, PageSize, cancellationToken);
            Fichiers = result.Elements;
        }
    }
}
