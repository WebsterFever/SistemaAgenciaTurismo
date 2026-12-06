using System.ComponentModel.DataAnnotations;
namespace SistemaAgenciaTurismo.Models;

public class Reserva
{
    public int Id { get; set; }
    [Required(ErrorMessage = "Informe a descrição da reserva.")]
    [MinLength(3, ErrorMessage = "A descrição deve ter pelo menos 3 caracteres.")]
    [StringLength(200, ErrorMessage = "A descrição deve ter no máximo 200 caracteres.")]
    public string Descricao { get; set; } = "";
    [Range(1, int.MaxValue, ErrorMessage = "Selecione um cliente.")]
    public int ClienteId { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "Selecione um pacote turístico.")]
    public int PacoteTuristicoId { get; set; }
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
