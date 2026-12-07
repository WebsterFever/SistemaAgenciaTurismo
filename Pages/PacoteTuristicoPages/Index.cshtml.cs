using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SistemaAgenciaTurismo.Data;
using SistemaAgenciaTurismo.Models;
namespace SistemaAgenciaTurismo.Pages.PacoteTuristicoPages;
[Authorize]
public class IndexModel(SistemaAgenciaTurismoContext db) : PageModel
{
    public List<PacoteTuristico> Pacotes { get; private set; } = new();
    public async Task OnGetAsync()
    {
        Pacotes = await db.PacotesTuristicos.AsNoTracking().Where(p => p.DeletedAt == null).Include(p => p.Destinos).ThenInclude(c => c.PaisDestino).ToListAsync();
    }
}
