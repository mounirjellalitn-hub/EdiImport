using System.ComponentModel.DataAnnotations;
using EDIImportSOR.Core.Interfaces;
using EDIImportSOR.Model.Contexts.EdiImport;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EDIImportSOR.Pages.Administration;

public sealed class CheminsSftpExportModel : PageModel
{
    private readonly ICheminSftpExportRepository _repository;

    public CheminsSftpExportModel(ICheminSftpExportRepository repository) => _repository = repository;

    public IReadOnlyList<CheminSftpExport> Chemins { get; private set; } = [];
    public bool OuvrirModale { get; private set; }

    [BindProperty]
    public ModificationCheminSftpExport Input { get; set; } = new();

    public Task OnGetAsync(CancellationToken cancellationToken) => ChargerAsync(cancellationToken);

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            OuvrirModale = true;
            await ChargerAsync(cancellationToken);
            return Page();
        }

        var updated = await _repository.UpdateAsync(new CheminSftpExport
        {
            Id = Input.Id,
            Ett = Input.Ett,
            Siren = Input.Siren,
            GroupeFin = Input.GroupeFin,
            TypeFlux = Input.TypeFlux,
            CheminRepertoire = Input.CheminRepertoire,
            TypeFichier = Input.TypeFichier,
            IndActif = Input.IndActif,
            IdGroupe = Input.IdGroupe
        }, cancellationToken);
        if (!updated) return NotFound();

        TempData["MessageAdministration"] = "Le chemin SFTP export a été mis à jour.";
        return RedirectToPage();
    }

    private async Task ChargerAsync(CancellationToken cancellationToken)
    {
        Chemins = await _repository.GetAllAsync(cancellationToken);
    }
}

public sealed class ModificationCheminSftpExport
{
    public int Id { get; set; }

    [MaxLength(50, ErrorMessage = "50 caractères maximum.")]
    public string? Ett { get; set; }

    [MaxLength(20, ErrorMessage = "20 caractères maximum.")]
    public string? Siren { get; set; }

    [MaxLength(50, ErrorMessage = "50 caractères maximum.")]
    public string? GroupeFin { get; set; }

    [MaxLength(15, ErrorMessage = "15 caractères maximum.")]
    public string? TypeFlux { get; set; }

    [MaxLength(200, ErrorMessage = "200 caractères maximum.")]
    public string? CheminRepertoire { get; set; }

    [MaxLength(10, ErrorMessage = "10 caractères maximum.")]
    public string? TypeFichier { get; set; }

    public bool? IndActif { get; set; }

    public int? IdGroupe { get; set; }
}
