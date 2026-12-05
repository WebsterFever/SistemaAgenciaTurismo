using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using SistemaAgenciaTurismo.Models;
using SistemaAgenciaTurismo.Services;

namespace SistemaAgenciaTurismo.Pages.Reservas;

public class CapacidadeModel : PageModel
{
    private readonly LogService _logs;
    public CapacidadeModel(LogService logs) => _logs = logs;

    [BindProperty, Range(1, int.MaxValue)]
    public int CapacidadeMaxima { get; set; } = 10;

    [BindProperty, Range(0, int.MaxValue)]
    public int QuantidadeReservas { get; set; }

    public bool? Permitida { get; private set; }
    public string? Mensagem { get; private set; }

    public void OnPost()
    {
        if (!ModelState.IsValid) return;
        var reserva = new Reserva();
        Action<string> alerta = _logs.LogToConsole;
        reserva.CapacityReached += alerta;
        reserva.CapacityReached += mensagem => Mensagem = mensagem;
        Permitida = reserva.VerificarCapacidade(QuantidadeReservas, CapacidadeMaxima);
        if (Permitida == true) Mensagem = "Há vagas disponíveis. Reserva permitida na simulação.";
    }
}
