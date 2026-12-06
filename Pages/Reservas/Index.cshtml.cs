using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SistemaAgenciaTurismo.Data;
using SistemaAgenciaTurismo.Models;

namespace SistemaAgenciaTurismo.Pages.Reservas;

public class IndexModel(SistemaAgenciaTurismoContext db) : PageModel
{
    public List<Reserva> Reservas { get; private set; } = new();

    public async Task OnGetAsync()
    {
        Reservas = await db.Reservas
            .AsNoTracking()
            .Include(r => r.Cliente)
            .Include(r => r.PacoteTuristico)
            .OrderByDescending(r => r.Id)
            .ToListAsync();
    }
}
