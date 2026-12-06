using System.ComponentModel.DataAnnotations;
namespace SistemaAgenciaTurismo.Models;
public class PacoteTuristico {
 public int Id {get;set;}
 public DateTime? DeletedAt {get;set;}
 [Required(ErrorMessage = "Informe o nome do pacote.")]
 [MinLength(3, ErrorMessage = "O nome do pacote deve ter pelo menos 3 caracteres.")]
 [StringLength(150, ErrorMessage = "O nome do pacote deve ter no máximo 150 caracteres.")]
 public string Titulo {get;set;} = "";
 [DataType(DataType.Date)] public DateTime DataInicio {get;set;} = DateTime.Today.AddDays(1);
 [Range(1, 10000, ErrorMessage = "Informe uma capacidade entre 1 e 10.000 pessoas.")] public int CapacidadeMaxima {get;set;}
 [Range(typeof(decimal), "0.01", "100000000", ErrorMessage = "Informe um preço entre R$ 0,01 e R$ 100.000.000,00.")] public decimal Preco {get;set;}
 [Range(1, 3650, ErrorMessage = "Informe uma duração entre 1 e 3650 dias.")] public int QuantidadeDias {get;set;}
 public List<Reserva> Reservas {get;set;}=new();
 public List<CidadeDestino> Destinos {get;set;}=new();
}