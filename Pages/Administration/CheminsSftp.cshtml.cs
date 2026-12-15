using System.ComponentModel.DataAnnotations;
using EDIImportSOR.Model.Contexts.EdiImport;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EDIImportSOR.Pages.Administration;

public sealed class CheminsSftpModel : PageModel
{
    private readonly ImportEdiContext _context;

    public CheminsSftpModel(ImportEdiContext context) => _context = context;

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

        var chemin = await _context.CheminSftps
            .SingleOrDefaultAsync(element => element.Id == Input.Id, cancellationToken);
        if (chemin is null) return NotFound();

        chemin.Ett = Input.Ett;
        chemin.Emetteur = Input.Emetteur;
        chemin.CheminRepertoire = Input.CheminRepertoire;
        chemin.TypeFichier = Input.TypeFichier;
        chemin.CheminRetour = Input.CheminRetour;
        chemin.IndActif = Input.IndActif;

        await _context.SaveChangesAsync(cancellationToken);
        TempData["MessageAdministration"] = "Le chemin SFTP a été mis à jour.";
        return RedirectToPage();
    }

    private async Task ChargerAsync(CancellationToken cancellationToken)
    {
        Chemins = await _context.CheminSftps
            .AsNoTracking()
            .OrderBy(element => element.Id)
            .ToListAsync(cancellationToken);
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
