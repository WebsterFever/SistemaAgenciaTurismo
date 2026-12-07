# SistemaAgenciaTurismo

Projeto acadêmico de gerenciamento de uma agência de turismo, desenvolvido no Instituto Infnet.

## Tecnologias

- C# e .NET 10
- ASP.NET Core Razor Pages
- Entity Framework Core
- SQL Server LocalDB
- HTML e CSS

## Funcionalidades

- Cadastro de clientes, países e cidades.
- Gerenciamento de pacotes turísticos e reservas.
- Controle de disponibilidade e capacidade dos pacotes.
- Cálculo de descontos e valores de reservas com delegates e expressões lambda.
- Eventos e registro de operações.
- Autenticação e exclusão lógica de pacotes.

## Organização das funcionalidades do AT

- Parte 1 — Delegates e Eventos: desconto, cálculo de reservas, capacidade e registro de operações.
- Parte 2 — Razor Pages e Validação: cadastros, consultas, anotações e acesso ao CRUD manual.
- Parte 3 — Acesso a Dados com EF Core: contexto, entidades, relacionamentos e migrations.
- Parte 4 — Scaffolding e Autenticação: CRUD gerado pelo Visual Studio e personalizado, além de login e logout.

O menu inicial permite acessar as duas implementações de gerenciamento de pacotes:

| Implementação | Páginas | Rota |
| --- | --- | --- |
| CRUD manual | `Pages/Pacotes` e páginas de cadastro e detalhes originais | `/Pacotes` |
| CRUD com Scaffolding | `Pages/PacoteTuristicoPages` | `/PacoteTuristicoPages` |

As duas implementações utilizam o mesmo banco de dados SQL Server e preservam a exclusão lógica dos pacotes.

## Execução local

Requisitos: SDK .NET 10 e SQL Server LocalDB.

```bash
dotnet restore
dotnet build
```

Para configurar o banco de dados pela primeira vez, caso ainda não existam migrations:

```bash
dotnet tool install --global dotnet-ef --version 10.0.0
dotnet ef migrations add InitialCreate
```

Com as migrations disponíveis, execute:

```bash
dotnet ef database update
dotnet run
```

A configuração da conexão está em `appsettings.json`. O login é destinado exclusivamente ao ambiente acadêmico.
