using System.ComponentModel.DataAnnotations;
namespace SistemaAgenciaTurismo.Models;

public class Reserva
{
    public int Id { get; set; }
    [Required, MinLength(3), StringLength(200)] public string Descricao { get; set; } = "";
    public int ClienteId { get; set; }
    public int PacoteTuristicoId { get; set; }
    public DateTime DataReserva { get; set; }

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
