using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SistemaAgenciaTurismo.Data;
using SistemaAgenciaTurismo.Models;
namespace SistemaAgenciaTurismo.Pages;
public class CreatePaisDestinoModel(SistemaAgenciaTurismoContext db) : PageModel
{
    [BindProperty]
    public PaisDestino Pais { get; set; } = new();
    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)return Page();
        Pais.Id = 0;
        db.PaisesDestino.Add(Pais);
        db.SaveChanges();
        return RedirectToPage("/CreateCidadeDestino");
    }
}
