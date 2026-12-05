using System.ComponentModel.DataAnnotations;
namespace SistemaAgenciaTurismo.Models;

public class Reserva
{
    public int Id { get; set; }
    [Required, MinLength(3), StringLength(200)] public string Descricao { get; set; } = "";
    [Range(1,int.MaxValue)] public int ClienteId { get; set; }
    [Range(1,int.MaxValue)] public int PacoteTuristicoId { get; set; }
    public DateTime DataReserva { get; set; }

    [Microsoft.AspNetCore.Mvc.ModelBinding.Validation.ValidateNever] public Cliente Cliente {get;set;}=null!;
    [Microsoft.AspNetCore.Mvc.ModelBinding.Validation.ValidateNever] public PacoteTuristico PacoteTuristico {get;set;}=null!;
    public event Action<string>? CapacityReached;

    public bool VerificarCapacidade(int quantidadeReservas, int capacidadeMaxima)
    {
        if (quantidadeReservas < 0 || capacidadeMaxima <= 0)
            throw new ArgumentOutOfRangeException(nameof(capacidadeMaxima));

        if (quantidadeReservas >= capacidadeMaxima)
        {
            CapacityReached?.Invoke($"Capacidade máxima atingida: {quantidadeReservas}/{capacidadeMaxima}. Nova reserva bloqueada.");
            return false;
        }
        return true;
    }
}
