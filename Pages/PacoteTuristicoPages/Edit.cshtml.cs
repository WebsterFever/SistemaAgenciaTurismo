using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SistemaAgenciaTurismo.Models;
using SistemaAgenciaTurismo.Data;

namespace SistemaAgenciaTurismo.Pages.PacoteTuristicoPages;

public class EditModel : PageModel
{
    private readonly SistemaAgenciaTurismoContext _context;

    public EditModel(SistemaAgenciaTurismoContext context)
    {
        _context = context;
    }

    [BindProperty]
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
        PacoteTuristico = pacoteturistico;
        return Page();
    }

    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see https://aka.ms/RazorPagesCRUD.
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        _context.Attach(PacoteTuristico).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!PacoteTuristicoExists(PacoteTuristico.Id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return RedirectToPage("./Index");
    }

    private bool PacoteTuristicoExists(int id)
    {
        return _context.PacotesTuristicos.Any(e => e.Id == id);
    }
}
