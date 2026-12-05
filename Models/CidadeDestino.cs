using System.ComponentModel.DataAnnotations;
namespace SistemaAgenciaTurismo.Models;
public class CidadeDestino {
 public int Id {get;set;}
 [Required, MinLength(2), StringLength(120)] public string Nome {get;set;}="";
 public int PaisDestinoId {get;set;}
 public PaisDestino PaisDestino {get;set;}=null!;
 public List<PacoteTuristico> Pacotes {get;set;}=new();
}