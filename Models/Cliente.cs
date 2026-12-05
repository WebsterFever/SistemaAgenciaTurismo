using System.ComponentModel.DataAnnotations;
namespace SistemaAgenciaTurismo.Models;
public class Cliente {
 public int Id {get;set;}
 [Required, MinLength(3), StringLength(120)] public string Nome {get;set;} = "";
 [Required, EmailAddress, StringLength(200)] public string Email {get;set;} = "";
 public List<Reserva> Reservas {get;set;}=new();
}