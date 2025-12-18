# 🔧 AutoServiceFlow - Execution Service

> **Microsserviço de Execução de Serviços**  
> Tech Challenge FIAP - Fase 4

## 📋 Descrição

O **Execution Service** é o microsserviço responsável pela execução operacional dos serviços automotivos. Gerencia a fila de trabalho, técnicos, estações de trabalho e o acompanhamento de cada execução.

## 🏗️ Arquitetura

O projeto segue os princípios de **Clean Architecture** com as seguintes camadas:

```
┌─────────────────────────────────────────────────────┐
│                    API Layer                        │
│  (Endpoints, Middlewares, Exception Handlers)       │
└─────────────────────────────────────────────────────┘
                         │
                         ▼
┌─────────────────────────────────────────────────────┐
│              Application Layer                       │
│  (Use Cases, Handlers, Validators)                  │
└─────────────────────────────────────────────────────┘
                         │
                         ▼
┌─────────────────────────────────────────────────────┐
│                Domain Layer                          │
│  (Entities, Value Objects, Enums)                   │
└─────────────────────────────────────────────────────┘
                         │
                         ▼
┌─────────────────────────────────────────────────────┐
│            Infrastructure Layer                      │
│  (EF Core Repositories, Redis Queue Service)        │
└─────────────────────────────────────────────────────┘
```

## 🛠️ Tecnologias

| Tecnologia | Versão | Descrição |
|------------|--------|-----------|
| .NET | 9.0 | Framework principal |
| Entity Framework Core | 9.0 | ORM para PostgreSQL |
| PostgreSQL | 16+ | Banco de dados relacional |
| Redis | 7+ | Fila de execução (NoSQL) |
| StackExchange.Redis | 2.x | Client Redis para .NET |
| MediatR | 12.x | Padrão Mediator (CQRS) |
| FluentValidation | 11.x | Validação de DTOs |
| Swagger/OpenAPI | 6.x | Documentação da API |

## 📁 Estrutura do Projeto

```
autoserviceflow-execution-service/
├── src/
│   ├── AutoServiceFlow.Execution.Api/        # API Layer
│   │   ├── Configurations/                   # Extensões de configuração
│   │   ├── Endpoints/                        # Minimal APIs
│   │   │   ├── Executions/                   # Endpoints de execução
│   │   │   ├── Queue/                        # Endpoints da fila
│   │   │   ├── Technicians/                  # Endpoints de técnicos
│   │   │   └── Workstations/                 # Endpoints de estações
│   │   ├── ExceptionHandlers/               # Tratamento global de erros
│   │   └── Program.cs                       # Entry point
│   │
│   ├── AutoServiceFlow.Execution.Application/ # Application Layer
│   │   ├── Behaviors/                        # MediatR Behaviors
│   │   ├── Common/                           # Result, PagedResult
│   │   └── UseCases/                         # Commands/Queries Handlers
│   │       ├── Executions/                   # Use cases de execução
│   │       ├── Queue/                        # Use cases da fila
│   │       ├── Technicians/                  # Use cases de técnicos
│   │       └── Workstations/                 # Use cases de estações
│   │
│   ├── AutoServiceFlow.Execution.Application.Contracts/ # DTOs
│   │   └── DTOs/
│   │       ├── Executions/                   # DTOs de execução
│   │       ├── Queue/                        # DTOs da fila
│   │       ├── Technicians/                  # DTOs de técnicos
│   │       └── Workstations/                 # DTOs de estações
│   │
│   ├── AutoServiceFlow.Execution.Domain/     # Domain Layer
│   │   ├── Entities/
│   │   │   ├── ExecutionEntities/           # ServiceExecution
│   │   │   ├── TechnicianEntities/          # Technician
│   │   │   └── WorkstationEntities/         # Workstation
│   │   ├── ValueObjects/                     # Name, Specialty, etc.
│   │   ├── Enums/                            # ExecutionStatus, etc.
│   │   ├── Projections/                      # Snapshots para leitura
│   │   └── Interfaces/                       # Contratos de repositórios
│   │
│   └── AutoServiceFlow.Execution.Infrastructure/ # Infrastructure Layer
│       ├── Persistence/
│       │   └── EFCore/                       # Repositories, Context
│       ├── Services/                         # RedisExecutionQueueService
│       └── Migrations/                       # Migrations do EF Core
│
├── tests/
│   └── AutoServiceFlow.Execution.Tests/      # Testes unitários e integração
│
├── k8s/                                      # Manifests Kubernetes
├── Dockerfile                                # Build da imagem
├── docker-compose.yml                        # Ambiente local
└── AutoServiceFlow.Execution.sln             # Solution file
```

## 🚀 Como Executar

### Pré-requisitos

- .NET 9.0 SDK
- Docker (para PostgreSQL e Redis)
- Visual Studio 2022 / VS Code / Rider

### Ambiente Local

```bash
# 1. Subir PostgreSQL e Redis
docker-compose up -d

# 2. Rodar as migrations
dotnet ef database update -p src/AutoServiceFlow.Execution.Infrastructure -s src/AutoServiceFlow.Execution.Api

# 3. Executar a API
dotnet run --project src/AutoServiceFlow.Execution.Api
```

A API estará disponível em: `https://localhost:5003`

### Swagger

Acesse a documentação interativa em: `https://localhost:5003/swagger`

## 📡 Endpoints

### Execuções (`/api/executions`)

| Método | Endpoint | Descrição |
|--------|----------|-----------|
| GET | `/api/executions` | Listar execuções (paginado) |
| GET | `/api/executions/{id}` | Buscar execução por ID |
| POST | `/api/executions/diagnosis` | Iniciar diagnóstico |
| PATCH | `/api/executions/{id}/assign` | Atribuir técnico/estação |
| PATCH | `/api/executions/{id}/progress` | Atualizar progresso |
| POST | `/api/executions/{id}/complete` | Finalizar execução |

### Fila de Trabalho (`/api/queue`)

| Método | Endpoint | Descrição |
|--------|----------|-----------|
| GET | `/api/queue` | Visualizar fila atual |
| POST | `/api/queue/enqueue` | Adicionar à fila |
| POST | `/api/queue/dequeue` | Remover da fila (próximo) |

### Técnicos (`/api/technicians`)

| Método | Endpoint | Descrição |
|--------|----------|-----------|
| GET | `/api/technicians` | Listar técnicos (paginado) |
| GET | `/api/technicians/{id}` | Buscar técnico por ID |
| GET | `/api/technicians/available` | Listar técnicos disponíveis |
| POST | `/api/technicians` | Cadastrar novo técnico |
| PATCH | `/api/technicians/{id}/status` | Atualizar status |

### Estações de Trabalho (`/api/workstations`)

| Método | Endpoint | Descrição |
|--------|----------|-----------|
| GET | `/api/workstations` | Listar estações (paginado) |
| GET | `/api/workstations/{id}` | Buscar estação por ID |
| GET | `/api/workstations/available` | Listar estações disponíveis |
| POST | `/api/workstations` | Cadastrar nova estação |
| PATCH | `/api/workstations/{id}/status` | Atualizar status |

## 🧪 Testes

### Executar Testes

```bash
# Rodar todos os testes
dotnet test

# Rodar com cobertura
dotnet test --collect:"XPlat Code Coverage" --settings coverlet.runsettings

# Testes de integração Redis (requer Docker)
dotnet test --filter "Category=Integration"
```

### Cobertura Atual

| Métrica | Valor |
|---------|-------|
| **Cobertura Total** | 96.8% ✅ |
| **Testes Unitários** | 269 |
| **Testes de Integração** | 12 (com Testcontainers.Redis) |

### Tipos de Testes

- **Unitários**: Entidades, Value Objects, Handlers, Validators
- **Integração**: Endpoints + `RedisExecutionQueueService` com `Testcontainers.Redis`

## 🔧 Configuração

### Variáveis de Ambiente

| Variável | Descrição | Padrão |
|----------|-----------|--------|
| `ConnectionStrings__DefaultConnection` | String de conexão PostgreSQL | - |
| `ConnectionStrings__Redis` | String de conexão Redis | - |
| `ASPNETCORE_ENVIRONMENT` | Ambiente | Development |

### appsettings.json

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=autoserviceflow_execution;Username=postgres;Password=postgres",
    "Redis": "localhost:6379"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information"
    }
  }
}
```

## 🐳 Docker

### Build da Imagem

```bash
docker build -t autoserviceflow-execution-service .
```

### Executar Container

```bash
docker run -p 5003:8080 \
  -e ConnectionStrings__DefaultConnection="Host=host.docker.internal;..." \
  -e ConnectionStrings__Redis="host.docker.internal:6379" \
  autoserviceflow-execution-service
```

## 📊 Diagrama de Entidades

```
┌──────────────────────────────────────────────────────────────────────────────┐
│                           ServiceExecution                                    │
│                                                                               │
│  - Id (Guid)                                                                 │
│  - Code (ExecutionCode)                                                      │
│  - OrderId (Guid)                                                            │
│  - ClientName (string)                                                       │
│  - VehicleDescription (string)                                               │
│  - Status (ExecutionStatus)                                                  │
│  - CurrentStep (int)                                                         │
│  - TotalSteps (int)                                                          │
│  - ProgressPercentage (int)                                                  │
│  - TechnicianId (Guid?)  ─────────────────▶ ┌─────────────────────────────┐  │
│  - WorkstationId (Guid?) ─────────────────▶ │        Technician           │  │
│  - StartedAt                               │  - Id                        │  │
│  - CompletedAt                             │  - Name                      │  │
│                                            │  - Specialty                 │  │
│                                            │  - Status                    │  │
│                                            │  - IsAvailable               │  │
│                                            └─────────────────────────────┘  │
│                                                                              │
│                                            ┌─────────────────────────────┐  │
│                                            │       Workstation           │  │
│                                            │  - Id                       │  │
│                                            │  - Name                     │  │
│                                            │  - Type                     │  │
│                                            │  - Status                   │  │
│                                            │  - IsAvailable              │  │
│                                            └─────────────────────────────┘  │
└──────────────────────────────────────────────────────────────────────────────┘

                                    ┌───────────────────────────────────┐
                                    │         Redis Queue               │
                                    │                                   │
                                    │  execution:queue (Sorted Set)     │
                                    │  ┌─────┬─────┬─────┬─────┐       │
                                    │  │ OS1 │ OS2 │ OS3 │ ... │       │
                                    │  └─────┴─────┴─────┴─────┘       │
                                    │                                   │
                                    │  Priorizado por:                  │
                                    │  - Data de entrada                │
                                    │  - Urgência                       │
                                    └───────────────────────────────────┘
```

## 📈 Fluxo de Execução

```
┌──────────────┐     ┌──────────────┐     ┌──────────────┐     ┌──────────────┐
│   Receber    │────▶│  Atribuir    │────▶│   Executar   │────▶│   Finalizar  │
│    na Fila   │     │  Recursos    │     │   Serviço    │     │   Execução   │
│              │     │              │     │              │     │              │
│  Queued      │     │  Assigned    │     │  InProgress  │     │  Completed   │
└──────────────┘     └──────────────┘     └──────────────┘     └──────────────┘
       │                                          │
       │                                          ▼
       │                                   ┌──────────────┐
       │                                   │  Pausar/     │
       │                                   │  Cancelar    │
       │                                   │              │
       │                                   │  Paused/     │
       │                                   │  Cancelled   │
       └──────────────────────────────────▶└──────────────┘
```

## 🔴 Redis - Fila de Execução

O Redis é utilizado para gerenciar a fila de execução com os seguintes recursos:

```
# Estrutura da fila (Sorted Set)
ZADD execution:queue <score> <execution_id>

# Score baseado em:
# - Timestamp de entrada (menor = mais antigo = maior prioridade)
# - Multiplicador de urgência

# Operações principais:
ZADD   - Adicionar à fila
ZRANGE - Listar fila (ordenada)
ZPOPMIN - Remover próximo (FIFO com prioridade)
ZREM   - Remover específico
ZCARD  - Contar itens na fila
```

## 📝 Licença

Este projeto faz parte do Tech Challenge FIAP - Pós-Tech Software Architecture.

---

**Autor:** Rafael Henrique Barbosa Pereira (RM366243)  
**Instituição:** FIAP - Pós-Tech Software Architecture  
**Fase:** 4 - Arquitetura de Microsserviços

