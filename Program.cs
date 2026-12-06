using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using SistemaAgenciaTurismo.Data;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages(options=>{options.Conventions.AuthorizeFolder("/");options.Conventions.AllowAnonymousToPage("/Login");});
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options=>{options.LoginPath="/Login";options.Cookie.HttpOnly=true;});
builder.Services.AddAuthorization();
builder.Services.AddScoped<SistemaAgenciaTurismo.Services.CadastroService>();
builder.Services.AddSingleton<SistemaAgenciaTurismo.Services.LogService>();
builder.Services.AddDbContext<SistemaAgenciaTurismoContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<SistemaAgenciaTurismoContext>();

    if ((db.Database.GetMigrations()).Any())
    {
        await db.Database.MigrateAsync();
        await DatabaseSeeder.SeedAsync(db);
    }
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapRazorPages();
app.Run();