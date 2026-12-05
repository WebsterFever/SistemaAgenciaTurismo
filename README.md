# SistemaAgenciaTurismo
Sistema de gerenciamento de agência de turismo desenvolvido com C#, ASP.NET Core, Razor Pages e Entity Framework Core, permitindo o cadastro de clientes, países, cidades, pacotes turísticos e reservas, com controle de disponibilidade, regras de negócio, delegates e events.


## Execução local

Requisitos: SDK .NET 10, Visual Studio com ASP.NET e SQL Server LocalDB.

```bash
dotnet restore
dotnet build
dotnet tool install --global dotnet-ef --version 10.0.0
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet run
```

Se já existir uma migration inicial, crie uma nova migration para DeletedAt em vez de repetir InitialCreate.

A conexão está em appsettings.json. O login acadêmico está definido em Pages/Login.cshtml.cs. Não utilize essas credenciais em produção.

## Roteiro de validação

1. Acessar uma página administrativa sem autenticação e verificar o redirecionamento.
2. Testar login inválido, login válido e logout.
3. Cadastrar país, cidade e cliente.
4. Cadastrar pacote futuro com destinos e capacidade 1.
5. Verificar erros de nomes curtos e campos obrigatórios.
6. Criar reserva e conferir detalhes pela URL.
7. Tentar reserva duplicada e reserva acima da capacidade.
8. Editar pacote e conferir persistência após reiniciar.
9. Excluir pacote logicamente e conferir que o histórico permanece.
10. Criar e ler anotação TXT; não inserir informações confidenciais.
11. Testar cálculo de desconto, total e evento CapacityReached.

## Scaffolding exigido

No Visual Studio, use Add > New Scaffolded Item > Razor Pages using Entity Framework (CRUD), selecione PacoteTuristico e SistemaAgenciaTurismoContext. Gere em pasta temporária para comparar com as páginas personalizadas existentes sem sobrescrevê-las. Preserve validações, autenticação, destinos e exclusão lógica ao adaptar o resultado.

As páginas CRUD atuais foram escritas manualmente; a geração pelo assistente do Visual Studio, migrations e testes de execução ainda precisam ser realizados localmente.
