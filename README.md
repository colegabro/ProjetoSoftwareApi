# TaskFlow API

API para gerenciamento de projetos, tarefas, membros e comentários de equipes, desenvolvida em **ASP.NET Core (.NET 8)** com **Entity Framework Core** (MySQL via Pomelo) e documentação via **Swagger**.

## Estrutura do projeto

```
TaskFlowApi/
├── Controllers/       # Endpoints HTTP (camada de apresentação)
├── Services/          # Regras de negócio (camada de serviço)
│   └── Interfaces/     # Contratos dos serviços
├── Data/              # AppDbContext (Entity Framework Core)
├── Entities/           # Modelos mapeados para o banco de dados
├── Dtos/               # Objetos de transferência de dados (entrada/validação)
├── Enums/               # Enumerações do domínio
├── Program.cs           # Configuração da aplicação (DI, EF Core, Swagger)
├── appsettings.json     # Configurações e connection string
```

## Bibliotecas configuradas

- **Microsoft.EntityFrameworkCore** + **Pomelo.EntityFrameworkCore.MySql** — ORM e provider MySQL
- **Swashbuckle.AspNetCore** — geração da documentação Swagger/OpenAPI
- **Microsoft.AspNetCore.OpenApi** — suporte nativo a OpenAPI

## Como executar

1. Configure a connection string em `appsettings.json`.
2. Rode as migrations do Entity Framework (a serem criadas nas próximas etapas).
3. `dotnet run`
4. Acesse `http://localhost:5100/swagger` para a documentação interativa.

## Status

🚧 Projeto em desenvolvimento — estrutura inicial de módulos, controllers e services criada.
