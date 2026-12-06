using Microsoft.EntityFrameworkCore;
using SistemaAgenciaTurismo.Models;
using System.Data;

namespace SistemaAgenciaTurismo.Data;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(SistemaAgenciaTurismoContext db)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);

        if (await db.Clientes.AnyAsync() ||
            await db.PaisesDestino.AnyAsync() ||
            await db.CidadesDestino.AnyAsync() ||
            await db.PacotesTuristicos.AnyAsync() ||
            await db.Reservas.AnyAsync())
        {
            return;
        }

        var brasil = new PaisDestino { Nome = "Brasil" };
        var bahamas = new PaisDestino { Nome = "Bahamas" };
        var haiti = new PaisDestino { Nome = "Haiti" };

        var rio = new CidadeDestino { Nome = "Rio de Janeiro", PaisDestino = brasil };
        var salvador = new CidadeDestino { Nome = "Salvador", PaisDestino = brasil };
        var nassau = new CidadeDestino { Nome = "Nassau", PaisDestino = bahamas };
        var freeport = new CidadeDestino { Nome = "Freeport", PaisDestino = bahamas };
        var jacmel = new CidadeDestino { Nome = "Jacmel", PaisDestino = haiti };

        var clientes = new[]
        {
            new Cliente { Nome = "Ana Silva", Email = "ana@example.com" },
            new Cliente { Nome = "Bruno Costa", Email = "bruno@example.com" },
            new Cliente { Nome = "Carla Santos", Email = "carla@example.com" },
            new Cliente { Nome = "Daniel Lima", Email = "daniel@example.com" },
            new Cliente { Nome = "Elisa Rocha", Email = "elisa@example.com" }
        };

        var hoje = DateTime.Today;
        var pacotes = new[]
        {
            new PacoteTuristico
            {
                Titulo = "Descubra o Brasil",
                DataInicio = hoje.AddDays(30),
                CapacidadeMaxima = 10,
                Preco = 350m,
                QuantidadeDias = 7,
                Destinos = new() { rio, salvador }
            },
            new PacoteTuristico
            {
                Titulo = "Férias nas Bahamas",
                DataInicio = hoje.AddDays(45),
                CapacidadeMaxima = 8,
                Preco = 500m,
                QuantidadeDias = 5,
                Destinos = new() { nassau, freeport }
            },
            new PacoteTuristico
            {
                Titulo = "Conheça Jacmel",
                DataInicio = hoje.AddDays(60),
                CapacidadeMaxima = 1,
                Preco = 250m,
                QuantidadeDias = 4,
                Destinos = new() { jacmel }
            },
            new PacoteTuristico
            {
                Titulo = "Fim de semana em Nassau",
                DataInicio = hoje.AddDays(90),
                CapacidadeMaxima = 5,
                Preco = 400m,
                QuantidadeDias = 3,
                Destinos = new() { nassau }
            }
        };

        db.Clientes.AddRange(clientes);
        db.PacotesTuristicos.AddRange(pacotes);
        db.Reservas.AddRange(
            new Reserva { Descricao = "Viagem de férias", Cliente = clientes[0], PacoteTuristico = pacotes[0], DataReserva = DateTime.Now },
            new Reserva { Descricao = "Passeio turístico", Cliente = clientes[1], PacoteTuristico = pacotes[1], DataReserva = DateTime.Now },
            new Reserva { Descricao = "Visita cultural", Cliente = clientes[2], PacoteTuristico = pacotes[2], DataReserva = DateTime.Now }
        );

        await db.SaveChangesAsync();
        await transaction.CommitAsync();
    }
}
