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
    public string? Ett { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? TypeDossier { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? NomFichier { get; set; }

    public int CurrentPage { get; private set; } = 1;
    public IReadOnlyList<FichierEnAttente> Fichiers { get; private set; } = [];
    public int Total { get; private set; }
    public int TotalPages { get; private set; }

    public async Task OnGetAsync(int? page, CancellationToken cancellationToken)
    {
        var requestedPage = page.GetValueOrDefault(1);
        if (requestedPage < 1) requestedPage = 1;

        var result = await _repository.GetFichiersEnAttenteAsync(
            Ett, TypeDossier, NomFichier, requestedPage, PageSize, cancellationToken);
        Total = result.Total;
        TotalPages = Math.Max(1, (int)Math.Ceiling(Total / (double)PageSize));
        CurrentPage = Math.Clamp(requestedPage, 1, TotalPages);

        if (CurrentPage != requestedPage)
        {
            result = await _repository.GetFichiersEnAttenteAsync(
                Ett, TypeDossier, NomFichier, CurrentPage, PageSize, cancellationToken);
        }

        Fichiers = result.Elements;
    }
}
