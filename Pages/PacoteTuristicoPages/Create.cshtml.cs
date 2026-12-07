using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SistemaAgenciaTurismo.Models;
using SistemaAgenciaTurismo.Services;
namespace SistemaAgenciaTurismo.Pages.PacoteTuristicoPages;
[Authorize]
public class CreateModel(CadastroService cadastro) : PageModel
{
    [BindProperty]
    public PacoteTuristico Pacote { get; set; } = new();
    [BindProperty]
    public int[] DestinoIds { get; set; } = Array.Empty<int>();
    public CidadeDestino[] Cidades => cadastro.Cidades;
    public IActionResult OnPost()
    {
        if (Pacote.DataInicio.Date<=DateTime.Today)ModelState.AddModelError("Pacote.DataInicio", "Informe uma data futura.");
        if (DestinoIds.Length == 0 || DestinoIds.Distinct().Any(id => !Cidades.Any(c => c.Id == id)))ModelState.AddModelError(nameof(DestinoIds), "Selecione destinos válidos.");
        if (!ModelState.IsValid)return Page();
        cadastro.Add(Pacote, DestinoIds);
        return RedirectToPage("/PacoteTuristicoPages/Details", new
        {
            id = Pacote.Id
        }
        );
    }
}
