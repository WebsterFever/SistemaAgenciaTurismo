using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SistemaAgenciaTurismo.Models;
using SistemaAgenciaTurismo.Services;
namespace SistemaAgenciaTurismo.Pages;
public class CreateClienteModel(CadastroService cadastro) : PageModel
{
    [BindProperty]
    public Cliente Cliente { get; set; } = new();
    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)return Page();
        cadastro.Add(Cliente);
        return RedirectToPage("/Index");
    }
}
