using Microsoft.EntityFrameworkCore;
using SistemaAgenciaTurismo.Data;
using SistemaAgenciaTurismo.Models;
using System.Data;
namespace SistemaAgenciaTurismo.Services;
public class CadastroService(SistemaAgenciaTurismoContext db, LogService logs) {
 public Cliente[] Clientes => db.Clientes.AsNoTracking().ToArray();
 public PacoteTuristico[] Pacotes => db.PacotesTuristicos.AsNoTracking().Include(p=>p.Destinos).ThenInclude(c=>c.PaisDestino).ToArray();
 public Reserva[] Reservas => db.Reservas.AsNoTracking().ToArray();
 public void Add(Cliente c){c.Id=0;db.Clientes.Add(c);db.SaveChanges();}
 public CidadeDestino[] Cidades=>db.CidadesDestino.AsNoTracking().Include(c=>c.PaisDestino).ToArray();
 public void Add(PacoteTuristico p,int[] ids){p.Id=0;p.DeletedAt=null;p.Destinos=db.CidadesDestino.Where(c=>ids.Contains(c.Id)).ToList();db.PacotesTuristicos.Add(p);db.SaveChanges();}
 public string? Add(Reserva r){
 using var tx=db.Database.BeginTransaction(IsolationLevel.Serializable);
 try {
 var p=db.PacotesTuristicos.Find(r.PacoteTuristicoId);
 if(p==null || p.DeletedAt!=null || !db.Clientes.Any(c=>c.Id==r.ClienteId))return "Cliente ou pacote inválido.";
 if(p.DataInicio.Date<=DateTime.Today)return "O pacote deve ter data futura.";
 if(db.Reservas.Any(x=>x.ClienteId==r.ClienteId && x.PacoteTuristicoId==r.PacoteTuristicoId))return "Reserva duplicada.";
 Action<string> alerta=logs.LogToConsole;
 r.CapacityReached+=alerta;
 bool permitido=r.VerificarCapacidade(db.Reservas.Count(x=>x.PacoteTuristicoId==p.Id),p.CapacidadeMaxima);
 r.CapacityReached-=alerta;
 if(!permitido)return "Pacote sem vagas.";
 r.Id=0;r.DataReserva=DateTime.Now;db.Reservas.Add(r);db.SaveChanges();tx.Commit();
 } catch(DbUpdateException){return "Não foi possível salvar a reserva. Verifique a disponibilidade e tente novamente.";}
 logs.Registrar($"Reserva {r.Id} criada.");
 return null;
 }
}