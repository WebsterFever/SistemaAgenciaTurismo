using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SistemaAgenciaTurismo.Models;
using SistemaAgenciaTurismo.Services;
namespace SistemaAgenciaTurismo.Pages.PacoteTuristicoPages;
public class DetailsModel(CadastroService cadastro) : PageModel
{
    public PacoteTuristico Pacote { get; private set; } = null!;
    public int Vagas => Pacote.CapacidadeMaxima-cadastro.Reservas.Count(x => x.PacoteTuristicoId == Pacote.Id);
    public IActionResult OnGet(int id)
    {
        var p = cadastro.Pacotes.FirstOrDefault(x => x.Id == id && x.DeletedAt == null);
        if (p == null)return NotFound();
        Pacote = p;
        return Page();
    }
}
