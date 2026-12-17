using EDIImportSOR.Core.Interfaces;
using EDIImportSOR.Core.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EDIImportSOR.Pages;

public sealed class EdiDossiersExportModel : PageModel
{
    private const int PageSize = 20;
    private readonly IEdiDossierExportRepository _repository;

    public EdiDossiersExportModel(IEdiDossierExportRepository repository)
        => _repository = repository;

    [BindProperty(SupportsGet = true)]
    public string? CodeDossierSor { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? RefDossierEtt { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? NomFichier { get; set; }

    [BindProperty(SupportsGet = true)]
    public DateTime? DateRemboursementDebut { get; set; }

    [BindProperty(SupportsGet = true)]
    public DateTime? DateRemboursementFin { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? NumVirement { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? TypeDossier { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Siren { get; set; }

    public int CurrentPage { get; private set; } = 1;
    public IReadOnlyList<EdiDossierExportListeItem> Dossiers { get; private set; } = [];
    public int Total { get; private set; }
    public int TotalPages { get; private set; }

    public async Task OnGetAsync(int? page, CancellationToken cancellationToken)
    {
        var requestedPage = Math.Max(1, page.GetValueOrDefault(1));
        var filtre = new EdiDossierExportFiltre(
            CodeDossierSor,
            RefDossierEtt,
            NomFichier,
            DateRemboursementDebut,
            DateRemboursementFin,
            NumVirement,
            TypeDossier,
            Siren);

        var result = await _repository.GetDossiersExportAsync(
            filtre, requestedPage, PageSize, cancellationToken);
        Total = result.Total;
        TotalPages = Math.Max(1, (int)Math.Ceiling(Total / (double)PageSize));
        CurrentPage = Math.Min(requestedPage, TotalPages);

        if (CurrentPage != requestedPage)
        {
            result = await _repository.GetDossiersExportAsync(
                filtre, CurrentPage, PageSize, cancellationToken);
        }

        Dossiers = result.Elements;
    }
}
