using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using SistemaAgenciaTurismo.Services;
namespace SistemaAgenciaTurismo.Pages;
public class IndexModel : PageModel
{
    private readonly LogService _logs;
    public IndexModel(LogService logs) => _logs = logs;

    [BindProperty, Required, Range(typeof(decimal), "0.01", "100000000")]
    public decimal? Preco { get; set; }
    public decimal? Resultado { get; private set; }
    public void OnPost()
    {
        if (ModelState.IsValid && Preco.HasValue)
        {
            Resultado = DescontoService.Calcular(Preco.Value);
            _logs.Registrar($"Desconto calculado: diária {Preco.Value:F2}, valor final {Resultado:F2}.");
        }
    }
}