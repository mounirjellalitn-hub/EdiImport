using System.ComponentModel.DataAnnotations;
using EDIImportSOR.Core.Interfaces;
using EDIImportSOR.Model.Contexts.EdiImport;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EDIImportSOR.Pages.Administration;

public sealed class CheminsSftpModel : PageModel
{
    private readonly ICheminSftpRepository _repository;

    public CheminsSftpModel(ICheminSftpRepository repository) => _repository = repository;

    public IReadOnlyList<CheminSftp> Chemins { get; private set; } = [];
    public bool OuvrirModale { get; private set; }

    [BindProperty]
    public ModificationCheminSftp Input { get; set; } = new();

    public Task OnGetAsync(CancellationToken cancellationToken) => ChargerAsync(cancellationToken);

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            OuvrirModale = true;
            await ChargerAsync(cancellationToken);
            return Page();
        }

        var updated = await _repository.UpdateAsync(new CheminSftp
        {
            Id = Input.Id,
            Ett = Input.Ett,
            Emetteur = Input.Emetteur,
            CheminRepertoire = Input.CheminRepertoire,
            TypeFichier = Input.TypeFichier,
            CheminRetour = Input.CheminRetour,
            IndActif = Input.IndActif
        }, cancellationToken);
        if (!updated) return NotFound();

        TempData["MessageAdministration"] = "Le chemin SFTP a été mis à jour.";
        return RedirectToPage();
    }

    private async Task ChargerAsync(CancellationToken cancellationToken)
    {
        Chemins = await _repository.GetAllAsync(cancellationToken);
    }
}

public sealed class ModificationCheminSftp
{
    public int Id { get; set; }

    [MaxLength(20, ErrorMessage = "20 caractères maximum.")]
    public string? Ett { get; set; }

    [MaxLength(15, ErrorMessage = "15 caractères maximum.")]
    public string? Emetteur { get; set; }

    [MaxLength(200, ErrorMessage = "200 caractères maximum.")]
    public string? CheminRepertoire { get; set; }

    [MaxLength(10, ErrorMessage = "10 caractères maximum.")]
    public string? TypeFichier { get; set; }

    [MaxLength(200, ErrorMessage = "200 caractères maximum.")]
    public string? CheminRetour { get; set; }

    public bool? IndActif { get; set; }
}
