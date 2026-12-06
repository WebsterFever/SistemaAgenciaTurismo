using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SistemaAgenciaTurismo.Models;
using SistemaAgenciaTurismo.Services;
namespace SistemaAgenciaTurismo.Pages;
public class ReservaDetailsModel(CadastroService cadastro) : PageModel
{
    public Reserva Reserva { get; private set; } = null!;
    public Cliente Cliente { get; private set; } = null!;
    public PacoteTuristico Pacote { get; private set; } = null!;
    public IActionResult OnGet(int id)
    {
        var r = cadastro.Reservas.FirstOrDefault(x => x.Id == id);
        if (r == null)return NotFound();
        Reserva = r;
        Cliente = cadastro.Clientes.Single(x => x.Id == r.ClienteId);
        Pacote = cadastro.Pacotes.Single(x => x.Id == r.PacoteTuristicoId);
        return Page();
    }
}
