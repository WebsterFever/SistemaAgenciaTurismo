using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
namespace SistemaAgenciaTurismo.Pages;
[AllowAnonymous]
public class LoginModel:PageModel {
 [BindProperty,Required] public string Usuario {get;set;}="";
 [BindProperty,Required,DataType(DataType.Password)] public string Senha {get;set;}="";
 public async Task<IActionResult> OnPostAsync(string? returnUrl){
 if(!ModelState.IsValid)return Page();
 if(Usuario!="admin" || Senha!=string.Concat("Turismo","@","2026")){ModelState.AddModelError("","Login inválido.");return Page();}
 var identity=new ClaimsIdentity(new[]{new Claim(ClaimTypes.Name,Usuario)},CookieAuthenticationDefaults.AuthenticationScheme);
 await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,new ClaimsPrincipal(identity));
 return Url.IsLocalUrl(returnUrl)?LocalRedirect(returnUrl!):RedirectToPage("/Index");
 }
}