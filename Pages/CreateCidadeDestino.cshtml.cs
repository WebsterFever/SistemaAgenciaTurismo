using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using SistemaAgenciaTurismo.Data;
using SistemaAgenciaTurismo.Models;
namespace SistemaAgenciaTurismo.Pages;
public class CreateCidadeDestinoModel(SistemaAgenciaTurismoContext db) : PageModel
{
    [BindProperty, Required, MinLength(2), StringLength(120)]
    public string Nome { get; set; } = "";
    [BindProperty, Range(1, int.MaxValue)]
    public int PaisId { get; set; }
    public PaisDestino[] Paises => db.PaisesDestino.ToArray();
    public IActionResult OnPost()
    {
        if (!db.PaisesDestino.Any(p => p.Id == PaisId))ModelState.AddModelError(nameof(PaisId), "Selecione um país válido.");
        if (!ModelState.IsValid)return Page();
        db.CidadesDestino.Add(new CidadeDestino
        {
            Nome = Nome, PaisDestinoId = PaisId
        }
        );
        db.SaveChanges();
        return RedirectToPage("/CreatePacoteTuristico");
    }
}
