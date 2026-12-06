using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
namespace SistemaAgenciaTurismo.Pages;
public class ViewNotesModel(IWebHostEnvironment env) : PageModel
{
    private string Pasta => Path.Combine(env.WebRootPath, "files");
    [BindProperty, Required, StringLength(10000, MinimumLength = 1)]
    public string Nota { get; set; } = "";
    public string[] Arquivos => Directory.Exists(Pasta)?Directory.GetFiles(Pasta, "*.txt").Select(x => Path.GetFileName(x)).ToArray():Array.Empty<string>();
    public string? Conteudo { get; private set; }
    public IActionResult OnGet(string? arquivo)
    {
        if (arquivo == null)return Page();
        if (!Guid.TryParseExact(Path.GetFileNameWithoutExtension(arquivo), "N", out var id)||arquivo != id.ToString("N")+".txt")return BadRequest();
        var path = Path.Combine(Pasta, arquivo);
        if (!System.IO.File.Exists(path))return NotFound();
        Conteudo = System.IO.File.ReadAllText(path);
        return Page();
    }
    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)return Page();
        Directory.CreateDirectory(Pasta);
        System.IO.File.WriteAllText(Path.Combine(Pasta, Guid.NewGuid().ToString("N")+".txt"), Nota);
        return RedirectToPage();
    }
}
