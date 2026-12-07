using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SistemaAgenciaTurismo.Data;
using SistemaAgenciaTurismo.Models;
namespace SistemaAgenciaTurismo.Pages.PacoteTuristicoPages;
[Authorize]
public class DeleteModel(SistemaAgenciaTurismoContext db, SistemaAgenciaTurismo.Services.LogService logs) : PageModel
{
    public PacoteTuristico Pacote { get; private set; } = null!;
    public async Task<IActionResult> OnGetAsync(int id)
    {
        var p = await db.PacotesTuristicos.FindAsync(id);
        if (p == null || p.DeletedAt != null)return NotFound();
        Pacote = p;
        return Page();
    }
    public async Task<IActionResult> OnPostAsync(int id)
    {
        var p = await db.PacotesTuristicos.FindAsync(id);
        if (p == null || p.DeletedAt != null)return NotFound();
        p.DeletedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        logs.Registrar($"Pacote {id} excluído logicamente.");
        return RedirectToPage("Index");
    }
}
