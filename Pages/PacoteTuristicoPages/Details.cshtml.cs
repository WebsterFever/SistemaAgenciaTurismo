using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SistemaAgenciaTurismo.Models;
using SistemaAgenciaTurismo.Data;

namespace SistemaAgenciaTurismo.Pages.PacoteTuristicoPages;

public class DetailsModel : PageModel
{
    private readonly SistemaAgenciaTurismoContext _context;
    public DetailsModel(SistemaAgenciaTurismoContext context)
    {
        _context = context;
    }

    public PacoteTuristico PacoteTuristico { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var pacoteturistico = await _context.PacotesTuristicos.FirstOrDefaultAsync(m => m.Id == id);
        if (pacoteturistico is null)
        {
            return NotFound();
        }
        else
        {
            PacoteTuristico = pacoteturistico;
        }

        return Page();
    }
}
