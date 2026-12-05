using SistemaAgenciaTurismo.Models;
namespace SistemaAgenciaTurismo.Services;
public class CadastroService(LogService logs) {
 private readonly object gate = new();
 private readonly List<Cliente> clientes = new();
 private readonly List<PacoteTuristico> pacotes = new();
 private readonly List<Reserva> reservas = new();
 public Cliente[] Clientes {get {lock(gate) return clientes.ToArray();}}
 public PacoteTuristico[] Pacotes {get {lock(gate) return pacotes.ToArray();}}
 public Reserva[] Reservas {get {lock(gate) return reservas.ToArray();}}
 public void Add(Cliente c) {lock(gate){c.Id=clientes.Count+1; clientes.Add(c);}}
 public void Add(PacoteTuristico p) {lock(gate){p.Id=pacotes.Count+1; pacotes.Add(p);}}
 public string? Add(Reserva r) {lock(gate){
 var p=pacotes.Find(x=>x.Id==r.PacoteTuristicoId);
 if(p==null || !clientes.Exists(x=>x.Id==r.ClienteId)) return "Cliente ou pacote inválido.";
 if(p.DataInicio.Date<=DateTime.Today) return "O pacote deve ter data futura.";
 if(reservas.Exists(x=>x.ClienteId==r.ClienteId && x.PacoteTuristicoId==r.PacoteTuristicoId)) return "Reserva duplicada.";
 Action<string> alerta=logs.LogToConsole;
 r.CapacityReached+=alerta;
 bool permitido=r.VerificarCapacidade(reservas.Count(x=>x.PacoteTuristicoId==p.Id),p.CapacidadeMaxima);
 r.CapacityReached-=alerta;
 if(!permitido) return "Pacote sem vagas.";
 r.Id=reservas.Count+1; r.DataReserva=DateTime.Now; reservas.Add(r);
 logs.Registrar($"Reserva {r.Id} criada.");
 return null;
 }}
}