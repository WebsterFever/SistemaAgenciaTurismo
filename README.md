# Sistema Agência de Turismo

Projeto acadêmico desenvolvido no Instituto Infnet para o AT de C# e ASP.NET Core. O sistema permite gerenciar clientes, destinos, pacotes turísticos e reservas.

## Tecnologias

- C# e .NET 10
- ASP.NET Core Razor Pages
- Entity Framework Core
- SQL Server LocalDB
- HTML e CSS
- Git e GitHub

## Como executar

### Pré-requisitos

- SDK .NET 10
- SQL Server LocalDB (MSSQLLocalDB)
- Visual Studio ou terminal com Git

```bash
git clone https://github.com/WebsterFever/SistemaAgenciaTurismo.git
cd SistemaAgenciaTurismo
dotnet restore
dotnet build
```

Instale a ferramenta EF Core caso ainda não esteja instalada:

```bash
dotnet tool install --global dotnet-ef --version 10.0.15
```

Aplique as migrations existentes e execute o sistema:

```bash
dotnet ef database update
dotnet run
```

Abra o endereço HTTP informado no terminal. A conexão está configurada em `appsettings.json`, utilizando SQL Server LocalDB e o banco `SistemaAgenciaTurismo`. Não é necessário criar uma nova migration para a instalação inicial.

## Credenciais de acesso

| Campo | Valor |
| --- | --- |
| Usuário | `admin` |
| Senha | `Turismo@2026` |

As credenciais são definidas no código, sem tabela de usuários, conforme a questão 12. São destinadas exclusivamente ao ambiente acadêmico.

## Organização do AT

O menu inicial está dividido nas quatro partes do enunciado.

### Parte 1 — Delegates e Eventos

| Questão | Funcionalidade | Arquivos principais |
| --- | --- | --- |
| 1 | Cálculo de desconto de 10% | `Delegates/CalculateDelegate.cs`, `Services/DescontoService.cs`, `Pages/Index.cshtml` |
| 2 | Registro de operações em console, arquivo e memória | `Services/LogService.cs` |
| 3 | Cálculo do valor total da reserva com Func e lambda | `Services/ReservaCalculoService.cs`, `Pages/Reservas/Calcular.cshtml` |
| 4 | Evento CapacityReached | `Models/Reserva.cs`, `Pages/Reservas/Capacidade.cshtml` |

### Parte 2 — Razor Pages e Validação

| Questão | Funcionalidade | Arquivos principais |
| --- | --- | --- |
| 5 | Cadastro de reservas e pacotes com Model Binding e validação | `Pages/CreateReserva.cshtml`, `Pages/CreatePacoteTuristico.cshtml` |
| 6 | Cadastro de entidades com DataAnnotations | `Pages/CreateCliente.cshtml`, `Pages/CreateCidadeDestino.cshtml`, `Pages/CreatePaisDestino.cshtml` |
| 7 | Consulta de detalhes por identificador | `Pages/ReservaDetails.cshtml`, `Pages/PacoteTuristicoDetails.cshtml` |
| 8 | Escrita e leitura de anotações TXT | `Pages/ViewNotes.cshtml`, `Pages/ViewNotes.cshtml.cs` |

As anotações são armazenadas em `wwwroot/files`. Utilize apenas conteúdo de teste, sem informações confidenciais.

### Parte 3 — Acesso a Dados com EF Core

| Questão | Funcionalidade | Arquivos principais |
| --- | --- | --- |
| 9 | DbContext, DbSets e conexão SQL Server | `Data/SistemaAgenciaTurismoContext.cs`, `Program.cs`, `appsettings.json` |
| 10 | Entidades, chaves estrangeiras e relacionamentos | `Models/`, `Data/SistemaAgenciaTurismoContext.cs`, `Migrations/` |

Relacionamentos do domínio:

- País possui várias cidades.
- Pacote turístico possui vários destinos; uma cidade pode integrar vários pacotes.
- Cliente possui várias reservas.
- Pacote turístico possui várias reservas.

### Parte 4 — Scaffolding e Autenticação

| Questão | Funcionalidade | Arquivos principais |
| --- | --- | --- |
| 11 | CRUD gerado pelo Scaffolding do Visual Studio e personalizado | `Pages/PacoteTuristicoPages/` |
| 12 | Exclusão lógica e autenticação por cookies | `Models/PacoteTuristico.cs`, `Pages/PacoteTuristicoPages/Delete.cshtml.cs`, `Pages/Login.cshtml.cs`, `Pages/Logout.cshtml.cs`, `Program.cs` |

## CRUD de pacotes turísticos

As duas implementações foram preservadas para avaliação e utilizam o mesmo banco de dados.

| Implementação | Localização | Rota |
| --- | --- | --- |
| CRUD manual | `Pages/Pacotes/` e páginas originais de cadastro e detalhes | `/Pacotes` |
| CRUD com Scaffolding | `Pages/PacoteTuristicoPages/` | `/PacoteTuristicoPages` |

O CRUD personalizado apresenta datas, valores monetários, destinos relacionados e exclusão lógica.

## Roteiro de avaliação

1. Entre com as credenciais acadêmicas.
2. Na Parte 1, calcule o desconto de uma diária de R$ 1.000 (resultado esperado: R$ 900), calcule uma reserva de 7 dias a R$ 200 (R$ 1.400) e teste a capacidade.
3. Na Parte 2, cadastre um país, uma cidade, um cliente e um pacote com data futura e vagas disponíveis. Cadastre uma reserva e consulte seus detalhes. Teste também campos inválidos e a criação e leitura de uma anotação.
4. Na Parte 3, confira o contexto, as migrations, as tabelas e os relacionamentos no SQL Server.
5. Na Parte 4, crie um pacote de teste sem reservas, consulte, edite e exclua esse pacote pelo CRUD com Scaffolding. Confira que o registro permanece no banco com `DeletedAt` preenchido.
6. Saia do sistema, tente acessar uma página protegida, teste credenciais incorretas e entre novamente com as credenciais corretas.

O banco pode ser preenchido pela própria interface após a aplicação das migrations; não depende de dados de exemplo previamente cadastrados.

## Estrutura do projeto

```text
SistemaAgenciaTurismo/
├── Data/
├── Delegates/
├── Migrations/
├── Models/
├── Pages/
│   ├── Pacotes/
│   ├── PacoteTuristicoPages/
│   └── Reservas/
├── Services/
├── wwwroot/
├── Program.cs
├── appsettings.json
└── README.md
```

## Repositório

https://github.com/WebsterFever/SistemaAgenciaTurismo
