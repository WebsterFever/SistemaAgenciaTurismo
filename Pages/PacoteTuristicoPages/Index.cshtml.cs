using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SistemaAgenciaTurismo.Models;
using SistemaAgenciaTurismo.Data;

namespace SistemaAgenciaTurismo.Pages.PacoteTuristicoPages;

public class IndexModel : PageModel
{
    private readonly SistemaAgenciaTurismoContext _context;

    public IndexModel(SistemaAgenciaTurismoContext context)
    {
        _context = context;
    }

    public IList<PacoteTuristico> PacoteTuristico { get; set; } = default!;

    public async Task OnGetAsync()
    {
        PacoteTuristico = await _context.PacotesTuristicos.ToListAsync();
    }
}
