using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SistemaAgenciaTurismo.Models;
using SistemaAgenciaTurismo.Services;
namespace SistemaAgenciaTurismo.Pages;
public class CreatePacoteTuristicoModel(CadastroService cadastro):PageModel {
 [BindProperty] public PacoteTuristico Pacote {get;set;}=new();
 public IActionResult OnPost(){if(Pacote.DataInicio.Date<=DateTime.Today)ModelState.AddModelError("Pacote.DataInicio","Informe uma data futura."); if(!ModelState.IsValid)return Page(); cadastro.Add(Pacote);return RedirectToPage("/PacoteTuristicoDetails",new{id=Pacote.Id});}
}