using System.ComponentModel.DataAnnotations;
using EDIImportSOR.Model.Contexts.EdiImport;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EDIImportSOR.Pages.Administration;

public sealed class CheminsSftpExportModel : PageModel
{
    private readonly ImportEdiContext _context;

    public CheminsSftpExportModel(ImportEdiContext context) => _context = context;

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

        var chemin = await _context.CheminSftpExports
            .SingleOrDefaultAsync(element => element.Id == Input.Id, cancellationToken);
        if (chemin is null) return NotFound();

        chemin.Ett = Input.Ett;
        chemin.Siren = Input.Siren;
        chemin.GroupeFin = Input.GroupeFin;
        chemin.TypeFlux = Input.TypeFlux;
        chemin.CheminRepertoire = Input.CheminRepertoire;
        chemin.TypeFichier = Input.TypeFichier;
        chemin.IndActif = Input.IndActif;
        chemin.IdGroupe = Input.IdGroupe;

        await _context.SaveChangesAsync(cancellationToken);
        TempData["MessageAdministration"] = "Le chemin SFTP export a été mis à jour.";
        return RedirectToPage();
    }

    private async Task ChargerAsync(CancellationToken cancellationToken)
    {
        Chemins = await _context.CheminSftpExports
            .AsNoTracking()
            .OrderBy(element => element.Id)
            .ToListAsync(cancellationToken);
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
