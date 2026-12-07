using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SistemaAgenciaTurismo.Data;
using SistemaAgenciaTurismo.Models;
namespace SistemaAgenciaTurismo.Pages.PacoteTuristicoPages;
[Authorize]
public class EditModel(SistemaAgenciaTurismoContext db) : PageModel
{
    [BindProperty]
    public PacoteTuristico Pacote { get; set; } = new();
    [BindProperty]
    public int[] DestinoIds { get; set; } = Array.Empty<int>();
    public CidadeDestino[] Cidades => db.CidadesDestino.Include(c => c.PaisDestino).AsNoTracking().ToArray();
    public async Task<IActionResult> OnGetAsync(int id)
    {
        var p = await db.PacotesTuristicos.Include(p => p.Destinos).FirstOrDefaultAsync(p => p.Id == id && p.DeletedAt == null);
        if (p == null)return NotFound();
        Pacote = p;
        DestinoIds = p.Destinos.Select(c => c.Id).ToArray();
        return Page();
    }
    public async Task<IActionResult> OnPostAsync(int id)
    {
        if (!ModelState.IsValid)return Page();
        using var tx = await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
        var p = await db.PacotesTuristicos.Include(p => p.Destinos).FirstOrDefaultAsync(p => p.Id == id && p.DeletedAt == null);
        if (p == null)return NotFound();
        var count = await db.Reservas.CountAsync(r => r.PacoteTuristicoId == id);
        if (Pacote.CapacidadeMaxima<count)ModelState.AddModelError("Pacote.CapacidadeMaxima", "Capacidade inferior às reservas existentes.");
        if (Pacote.DataInicio.Date<=DateTime.Today || (count>0 && Pacote.DataInicio.Date != p.DataInicio.Date))ModelState.AddModelError("Pacote.DataInicio", "Data inválida ou pacote já reservado.");
        var destinos = await db.CidadesDestino.Where(c => DestinoIds.Contains(c.Id)).ToListAsync();
        if (destinos.Count == 0 || destinos.Count != DestinoIds.Distinct().Count())ModelState.AddModelError(nameof(DestinoIds), "Selecione destinos válidos.");
        if (!ModelState.IsValid)return Page();
        p.Titulo = Pacote.Titulo;
        p.DataInicio = Pacote.DataInicio;
        p.Preco = Pacote.Preco;
        p.CapacidadeMaxima = Pacote.CapacidadeMaxima;
        p.QuantidadeDias = Pacote.QuantidadeDias;
        p.Destinos = destinos;
        await db.SaveChangesAsync();
        await tx.CommitAsync();
        return RedirectToPage("Index");
    }
}
