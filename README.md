# Task Management API

API RESTful desenvolvida em .NET 8 com C# para gerenciamento de tarefas, implementando Clean Architecture, CQRS pattern, autenticação JWT e Entity Framework Core.

## Arquitetura

O projeto segue os princípios de Clean Architecture, separado em camadas:

- **Domain**: Entidades, interfaces e enums do domínio
- **Application**: Casos de uso (Commands/Queries), handlers e validações
- **Infrastructure**: Implementações de repositórios, DbContext e serviços
- **Api**: Controllers, middleware e configuração da aplicação
- **Tests**: Testes unitários com xUnit, Moq e FluentAssertions

## Tecnologias

- .NET 8.0
- Entity Framework Core 8.0
- SQLite
- MediatR (CQRS)
- FluentValidation
- JWT Authentication
- Swagger/OpenAPI
- xUnit, Moq, FluentAssertions

## Funcionalidades

- Autenticação e registro de usuários com JWT
- CRUD completo de tarefas
- Validação de dados com FluentValidation
- Tratamento global de erros
- Autorização por usuário
- Documentação automática com Swagger

## Como Executar

```bash
cd src/TaskManagementAPI.Api
dotnet run
```

Acesse: `http://localhost:5000/swagger`

## Endpoints

### Autenticação
- POST `/api/auth/register` - Registrar novo usuário
- POST `/api/auth/login` - Login e obtenção de token JWT

### Tarefas (requer autenticação)
- GET `/api/tasks` - Listar todas as tarefas do usuário
- GET `/api/tasks/{id}` - Obter tarefa por ID
- POST `/api/tasks` - Criar nova tarefa
- PUT `/api/tasks/{id}` - Atualizar tarefa
- DELETE `/api/tasks/{id}` - Deletar tarefa

## Testes

```bash
dotnet test
```

## Estrutura do Projeto

```
TaskManagementAPI/
├── src/
│   ├── TaskManagementAPI.Api/
│   ├── TaskManagementAPI.Application/
│   ├── TaskManagementAPI.Domain/
│   └── TaskManagementAPI.Infrastructure/
└── tests/
    └── TaskManagementAPI.Tests/
```
