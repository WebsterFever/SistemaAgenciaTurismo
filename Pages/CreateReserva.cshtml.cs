using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SistemaAgenciaTurismo.Models;
using SistemaAgenciaTurismo.Services;

namespace SistemaAgenciaTurismo.Pages;

public class CreateReservaModel(CadastroService cadastro) : PageModel
{
    [BindProperty]
    public Reserva Reserva { get; set; } = new();

    public Cliente[] Clientes => cadastro.Clientes;

    public PacoteTuristico[] Pacotes => cadastro.Pacotes
        .Where(p => p.DeletedAt == null
            && p.DataInicio.Date > DateTime.Today
            && cadastro.Reservas.Count(r => r.PacoteTuristicoId == p.Id) < p.CapacidadeMaxima)
        .ToArray();

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
            return Page();

        var erro = cadastro.Add(Reserva);

        if (erro != null)
        {
            ModelState.AddModelError("", erro);
            return Page();
        }

        return RedirectToPage("/ReservaDetails", new { id = Reserva.Id });
    }
}
