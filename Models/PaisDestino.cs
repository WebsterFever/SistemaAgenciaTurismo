using System.ComponentModel.DataAnnotations;
namespace SistemaAgenciaTurismo.Models;
public class PaisDestino {
 public int Id {get;set;}
 [Required, MinLength(3), StringLength(120)] public string Nome {get;set;}="";
 public List<CidadeDestino> Cidades {get;set;}=new();
}