using EDIImportSOR.Core.Interfaces;
using EDIImportSOR.Core.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EDIImportSOR.Pages;

public sealed class EdiDossiersModel : PageModel
{
    private const int PageSize = 20;
    private readonly IEdiDossierRepository _repository;

    public EdiDossiersModel(IEdiDossierRepository repository)
        => _repository = repository;

    [BindProperty(SupportsGet = true)]
    public string? Ett { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? CodeDossierSor { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? RefEttDossier { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? TypeDossier { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Anomalie { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? NomFichier { get; set; }

    [BindProperty(SupportsGet = true)]
    public bool? Rejete { get; set; }

    [BindProperty(SupportsGet = true)]
    public DateTime? DateImportDebut { get; set; }

    [BindProperty(SupportsGet = true)]
    public DateTime? DateImportFin { get; set; }

    public int CurrentPage { get; private set; } = 1;
    public IReadOnlyList<EdiDossierListeItem> Dossiers { get; private set; } = [];
    public int Total { get; private set; }
    public int TotalPages { get; private set; }

    public async Task OnGetAsync(int? page, CancellationToken cancellationToken)
    {
        var requestedPage = Math.Max(1, page.GetValueOrDefault(1));
        var filtre = new EdiDossierFiltre(
            Ett,
            CodeDossierSor,
            RefEttDossier,
            TypeDossier,
            Anomalie,
            NomFichier,
            Rejete,
            DateImportDebut,
            DateImportFin);

        var result = await _repository.GetDossiersAsync(
            filtre, requestedPage, PageSize, cancellationToken);
        Total = result.Total;
        TotalPages = Math.Max(1, (int)Math.Ceiling(Total / (double)PageSize));
        CurrentPage = Math.Min(requestedPage, TotalPages);

        if (CurrentPage != requestedPage)
        {
            result = await _repository.GetDossiersAsync(
                filtre, CurrentPage, PageSize, cancellationToken);
        }

        Dossiers = result.Elements;
    }
}
