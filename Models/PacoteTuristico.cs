using System.ComponentModel.DataAnnotations;
namespace SistemaAgenciaTurismo.Models;
public class PacoteTuristico {
 public int Id {get;set;}
 public DateTime? DeletedAt {get;set;}
 [Required, MinLength(3), StringLength(150)] public string Titulo {get;set;} = "";
 [DataType(DataType.Date)] public DateTime DataInicio {get;set;} = DateTime.Today.AddDays(1);
 [Range(1,10000)] public int CapacidadeMaxima {get;set;}
 [Range(typeof(decimal),"0.01","100000000")] public decimal Preco {get;set;}
 [Range(1,3650)] public int QuantidadeDias {get;set;}
 public List<Reserva> Reservas {get;set;}=new();
 public List<CidadeDestino> Destinos {get;set;}=new();
}