# API de Filmes

API REST desenvolvida durante o curso de .NET 6: Relacionando entidades. O projeto foi modernizado do .NET 6 para o .NET 10 LTS e passou a utilizar PostgreSQL no lugar do MySQL.

## Tecnologias

- .NET 10 LTS
- ASP.NET Core Web API
- Entity Framework Core 10.0.11
- Npgsql Entity Framework Core 10.0.3
- PostgreSQL
- AutoMapper 16.2.0
- Newtonsoft.Json para suporte a JSON Patch
- Swashbuckle/OpenAPI para documentação Swagger

## Alterações realizadas

### Atualização para .NET 10

- O framework-alvo foi alterado de `net6.0` para `net10.0`.
- Os pacotes do ASP.NET Core e do Entity Framework Core foram atualizados.
- O pacote antigo `AutoMapper.Extensions.Microsoft.DependencyInjection` foi substituído pelo pacote `AutoMapper`, que atualmente já contém a integração com injeção de dependência.
- O registro do AutoMapper e o namespace utilizado pelo OpenAPI foram adaptados às APIs atuais.
- As propriedades `string` não anuláveis dos modelos e DTOs passaram a ter inicialização padrão, eliminando avisos de nulabilidade sem mudar as validações da API.

### Migração de MySQL para PostgreSQL

- O pacote `Pomelo.EntityFrameworkCore.MySql` foi removido.
- O pacote `Npgsql.EntityFrameworkCore.PostgreSQL` foi adicionado.
- A configuração `UseMySql()` foi substituída por `UseNpgsql()` em `Program.cs`.
- A migration existente e o snapshot do Entity Framework foram convertidos para os tipos e metadados do PostgreSQL:
  - `int` para `integer`;
  - `longtext` para `text`;
  - identidade do MySQL para `IdentityByDefaultColumn` do PostgreSQL;
  - remoção das anotações de charset específicas do MySQL.
- Com a remoção da limitação de compatibilidade do Pomelo, o Entity Framework Core pôde ser atualizado da versão 9 para a versão 10.

### Ferramentas de migrations

- Foi adicionado `Microsoft.EntityFrameworkCore.Design` 10.0.11.
- O `dotnet-ef` 10.0.11 foi configurado como ferramenta local em `.config/dotnet-tools.json`.
- Dessa forma, a versão da ferramenta acompanha o projeto e não depende de uma instalação global.

## Pré-requisitos

- [.NET SDK 10](https://dotnet.microsoft.com/download/dotnet/10.0)
- PostgreSQL em execução
- Um banco de dados PostgreSQL criado para a aplicação

## Configuração do banco de dados

A aplicação lê a conexão da chave `ConnectionStrings:FilmeConnection`.

Para desenvolvimento local, prefira armazenar a senha com User Secrets:

```powershell
dotnet user-secrets set "ConnectionStrings:FilmeConnection" "Host=localhost;Port=5432;Database=filmes;Username=postgres;Password=sua_senha"
```

Como alternativa, a estrutura em `appsettings.json` é:

```json
{
  "ConnectionStrings": {
    "FilmeConnection": "Host=localhost;Port=5432;Database=filmes;Username=postgres;Password=sua_senha"
  }
}
```

Não envie senhas reais para o repositório.

## Preparação do projeto

Restaure os pacotes e a ferramenta local do Entity Framework:

```powershell
dotnet restore
dotnet tool restore
```

Confirme a instalação da ferramenta:

```powershell
dotnet ef --version
```

A versão esperada é `10.0.11`.

## Aplicação das migrations

Com a conexão configurada e o PostgreSQL em execução:

```powershell
dotnet ef database update
```

Para consultar as migrations disponíveis:

```powershell
dotnet ef migrations list
```

> A migration original foi convertida para PostgreSQL. Ela cria a tabela `Filmes` no novo banco. Dados existentes em um banco MySQL não são transportados automaticamente; uma eventual migração de dados deve ser feita separadamente.

## Execução

```powershell
dotnet run
```

No perfil padrão de desenvolvimento, a API fica disponível em:

- HTTPS: `https://localhost:7216`
- HTTP: `http://localhost:5031`
- Swagger: `https://localhost:7216/swagger`

## Endpoints

| Método | Rota | Descrição |
| --- | --- | --- |
| `POST` | `/Filme` | Cadastra um filme |
| `GET` | `/Filme?skip=0&take=50` | Lista filmes com paginação |
| `GET` | `/Filme/{id}` | Consulta um filme pelo ID |
| `PUT` | `/Filme/{id}` | Atualiza integralmente um filme |
| `PATCH` | `/Filme/{id}` | Atualiza parcialmente um filme usando JSON Patch |
| `DELETE` | `/Filme/{id}` | Remove um filme |

```

