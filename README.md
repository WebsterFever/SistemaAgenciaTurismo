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

## Status

Projeto em desenvolvimento e validação local. O scaffolding pelo Visual Studio e os testes de integração com o banco de dados ainda estão pendentes.
