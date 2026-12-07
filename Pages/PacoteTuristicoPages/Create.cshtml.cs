using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SistemaAgenciaTurismo.Models;
using SistemaAgenciaTurismo.Data;

namespace SistemaAgenciaTurismo.Pages.PacoteTuristicoPages;

public class CreateModel : PageModel
{
    private readonly SistemaAgenciaTurismoContext _context;

    public CreateModel(SistemaAgenciaTurismoContext context)
    {
        _context = context;
    }

    public IActionResult OnGet()
    {
        return Page();
    }

    [BindProperty]
    public PacoteTuristico PacoteTuristico { get; set; } = default!;

    // To protect from overposting attacks, see https://aka.ms/RazorPagesCRUD.
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        _context.PacotesTuristicos.Add(PacoteTuristico);
        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}
