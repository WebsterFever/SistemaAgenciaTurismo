using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using SistemaAgenciaTurismo.Services;

namespace SistemaAgenciaTurismo.Pages.Reservas;

public class CalcularModel : PageModel
{
    private readonly LogService _logs;
    public CalcularModel(LogService logs) => _logs = logs;

    [BindProperty, Range(1, 3650)]
    public int QuantidadeDias { get; set; } = 1;

    [BindProperty, Range(1, int.MaxValue)]
    public int PrecoDiaria { get; set; }

    public decimal? Total { get; private set; }

    public void OnPost()
    {
        if (!ModelState.IsValid) return;
        Total = ReservaCalculoService.CalcularTotal(QuantidadeDias, PrecoDiaria);
        _logs.Registrar($"Total simulado: {QuantidadeDias} dias, diária {PrecoDiaria}, total {Total:F2}.");
    }
}
