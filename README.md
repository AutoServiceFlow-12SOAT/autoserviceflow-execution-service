# AutoServiceFlow - Execution Service

> **Microsserviço de Execução de Serviços**  
> Tech Challenge FIAP - Fase 4 | Pós-Tech Software Architecture

[![.NET 9.0](https://img.shields.io/badge/.NET-9.0-512BD4)](https://dotnet.microsoft.com/)
[![Docker](https://img.shields.io/badge/Docker-Container-2496ED)](https://www.docker.com/)
[![Clean Architecture](https://img.shields.io/badge/Architecture-Clean-00ADD8)](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)
[![PostgreSQL](https://img.shields.io/badge/PostgreSQL-16-4169E1)](https://www.postgresql.org/)
[![Redis](https://img.shields.io/badge/Redis-7.0-DC382D)](https://redis.io/)

[![Quality Gate Status](https://sonarcloud.io/api/project_badges/measure?project=AutoServiceFlow-12SOAT_autoserviceflow-execution-service&metric=alert_status)](https://sonarcloud.io/summary/new_code?id=AutoServiceFlow-12SOAT_autoserviceflow-execution-service)
[![Coverage](https://sonarcloud.io/api/project_badges/measure?project=AutoServiceFlow-12SOAT_autoserviceflow-execution-service&metric=coverage)](https://sonarcloud.io/summary/new_code?id=AutoServiceFlow-12SOAT_autoserviceflow-execution-service)
[![Security Rating](https://sonarcloud.io/api/project_badges/measure?project=AutoServiceFlow-12SOAT_autoserviceflow-execution-service&metric=security_rating)](https://sonarcloud.io/summary/new_code?id=AutoServiceFlow-12SOAT_autoserviceflow-execution-service)
[![Reliability Rating](https://sonarcloud.io/api/project_badges/measure?project=AutoServiceFlow-12SOAT_autoserviceflow-execution-service&metric=reliability_rating)](https://sonarcloud.io/summary/new_code?id=AutoServiceFlow-12SOAT_autoserviceflow-execution-service)
[![Maintainability Rating](https://sonarcloud.io/api/project_badges/measure?project=AutoServiceFlow-12SOAT_autoserviceflow-execution-service&metric=sqale_rating)](https://sonarcloud.io/summary/new_code?id=AutoServiceFlow-12SOAT_autoserviceflow-execution-service)

## 📋 Descrição

O **Execution Service** é o microsserviço responsável pela execução operacional dos serviços automotivos. Gerencia a **fila de trabalho** (Redis), técnicos, estações de trabalho e o acompanhamento em tempo real de cada execução.

## 🏗️ Arquitetura

O projeto segue os princípios de **Clean Architecture**:

```mermaid
graph TB
    subgraph "API Layer"
        A[Endpoints]
        B[Middlewares]
        C[Exception Handlers]
    end
    
    subgraph "Application Layer"
        D[Use Cases]
        E[Handlers]
        F[Validators]
    end
    
    subgraph "Domain Layer"
        G[Entities]
        H[Value Objects]
        I[Projections]
    end
    
    subgraph "Infrastructure Layer"
        J[EF Core Repositories]
        K[Redis Queue Service]
        L[Messaging]
    end
    
    A --> D
    D --> G
    G --> J
    G --> K
    L --> M[RabbitMQ]
    K --> N[Redis]
```

## 🔄 Saga Pattern - Fluxo de Eventos

Este serviço participa da **Saga Coreografada** como executor final:

```mermaid
sequenceDiagram
    participant B as Billing Service
    participant E as Execution Service
    participant OS as OS Service
    participant R as Redis Queue
    
    B->>E: BudgetApprovedEvent
    Note over E: Cria Execução
    E->>R: Adiciona à fila
    E->>OS: ExecutionStartedEvent
    
    Note over E: Técnico inicia trabalho
    E->>R: Remove da fila
    
    Note over E: Trabalho concluído
    E->>OS: ExecutionCompletedEvent
    Note over OS: Status: Finalized
```

## 🛠️ Tecnologias

| Tecnologia | Versão | Descrição |
|------------|--------|-----------|
| .NET | 9.0 | Framework principal |
| Entity Framework Core | 9.0 | ORM para PostgreSQL |
| PostgreSQL | 16+ | Banco de dados relacional |
| Redis | 7+ | Fila de execução (Sorted Set) |
| StackExchange.Redis | 2.x | Client Redis para .NET |
| MediatR | 12.x | Padrão Mediator (CQRS) |
| MassTransit | 8.x | Message Broker abstraction |
| RabbitMQ | 3.x | Message Broker |

## 🔒 Isolamento de Banco de Dados

> ⚠️ **Requisito:** "Nenhum serviço pode acessar diretamente o banco de outro serviço."

Este serviço acessa **exclusivamente** seus próprios bancos (PostgreSQL `execution` + Redis). A comunicação com outros serviços (OS, Billing) é feita **apenas via RabbitMQ (eventos)**:

```mermaid
graph LR
    EXEC[Execution Service] --> PG[(PostgreSQL<br/>execution)]
    EXEC --> REDIS[(Redis<br/>queue)]
    EXEC -.->|Eventos| RMQ[RabbitMQ]
    
    OS[OS Service] -.->|Eventos| RMQ
    BILL[Billing Service] -.->|Eventos| RMQ
    
    style PG fill:#336791,color:#fff
    style REDIS fill:#dc382d,color:#fff
    style RMQ fill:#ff6600,color:#fff
```

**Eventos publicados:** `ExecutionStartedEvent`, `ExecutionCompletedEvent`, `ExecutionFailedEvent`  
**Eventos consumidos:** `BudgetApprovedEvent`, `PaymentConfirmedEvent`

## 📁 Estrutura do Projeto

```
autoserviceflow-execution-service/
├── src/
│   ├── AutoServiceFlow.Execution.Api/        # API Layer
│   │   ├── Endpoints/                        # Minimal APIs
│   │   │   ├── Executions/                   # Endpoints de execução
│   │   │   ├── Queue/                        # Endpoints da fila
│   │   │   ├── Technicians/                  # Endpoints de técnicos
│   │   │   └── Workstations/                 # Endpoints de estações
│   │   └── Program.cs                        # Entry point
│   │
│   ├── AutoServiceFlow.Execution.Application/ # Application Layer
│   │   └── UseCases/                          # Commands/Queries Handlers
│   │
│   ├── AutoServiceFlow.Execution.Domain/      # Domain Layer
│   │   ├── Entities/                          # Execution, Technician, Workstation
│   │   ├── Projections/                       # Snapshots para leitura
│   │   └── Interfaces/                        # Contratos
│   │
│   └── AutoServiceFlow.Execution.Infrastructure/ # Infrastructure Layer
│       ├── Persistence/EFCore/                # Repositories
│       ├── Services/                          # RedisExecutionQueueService
│       └── Messaging/                         # Consumers RabbitMQ
│
└── tests/
    └── AutoServiceFlow.Execution.Tests/       # Testes unitários e integração
```

## 🚀 Como Executar

### Opção 1: Script Automático (Recomendado) ✨

Clone o repositório [autoserviceflow-docs](https://github.com/AutoServiceFlow-12SOAT/autoserviceflow-docs) e execute:

```bash
scripts/run-all.sh
```

Este script sobe toda a infraestrutura e todos os microsserviços automaticamente!

### Opção 2: Manual

#### Pré-requisitos
- .NET 9.0 SDK
- Docker (para PostgreSQL, Redis e RabbitMQ)

#### Passos

```bash
# 1. Subir infraestrutura (da pasta docs)
docker-compose -f docker-compose.infra.yml up -d

# 2. Rodar as migrations
dotnet ef database update -p src/AutoServiceFlow.Execution.Infrastructure -s src/AutoServiceFlow.Execution.Api

# 3. Executar a API
dotnet run --project src/AutoServiceFlow.Execution.Api
```

A API estará disponível em: `http://localhost:5047`

## 📡 Endpoints

### Execuções (`/api/executions`)

| Método | Endpoint | Descrição |
|--------|----------|-----------|
| GET | `/api/executions` | Listar execuções (paginado) |
| GET | `/api/executions/{id}` | Buscar execução por ID |
| POST | `/api/executions/{id}/start-repair` | Iniciar reparo |
| POST | `/api/executions/{id}/complete` | Finalizar execução |
| POST | `/api/executions/{id}/fail` | Falhar execução |

### Fila de Trabalho (`/api/queue`)

| Método | Endpoint | Descrição |
|--------|----------|-----------|
| GET | `/api/queue` | Visualizar fila atual |
| POST | `/api/queue/enqueue` | Adicionar à fila |
| POST | `/api/queue/dequeue` | Remover da fila (próximo) |

### Técnicos (`/api/technicians`)

| Método | Endpoint | Descrição |
|--------|----------|-----------|
| GET | `/api/technicians` | Listar técnicos |
| GET | `/api/technicians/available` | Listar disponíveis |
| POST | `/api/technicians` | Cadastrar técnico |
| PATCH | `/api/technicians/{id}/status` | Atualizar status |

### Estações de Trabalho (`/api/workstations`)

| Método | Endpoint | Descrição |
|--------|----------|-----------|
| GET | `/api/workstations` | Listar estações |
| GET | `/api/workstations/available` | Listar disponíveis |
| POST | `/api/workstations` | Cadastrar estação |
| PATCH | `/api/workstations/{id}/status` | Atualizar status |

## 📊 Diagrama de Entidades

```mermaid
erDiagram
    EXECUTION ||--o| TECHNICIAN : assigned_to
    EXECUTION ||--o| WORKSTATION : uses
    
    EXECUTION {
        guid Id PK
        string Code
        guid OrderId
        string ClientName
        string VehicleDescription
        enum Status
        int CurrentStep
        int TotalSteps
        int ProgressPercentage
        guid TechnicianId FK
        guid WorkstationId FK
        datetime StartedAt
        datetime CompletedAt
    }
    
    TECHNICIAN {
        guid Id PK
        string Name
        string Specialty
        enum Status
        bool IsAvailable
    }
    
    WORKSTATION {
        guid Id PK
        string Name
        string Type
        enum Status
        bool IsAvailable
    }
```

## 📈 Fluxo de Execução

```mermaid
stateDiagram-v2
    [*] --> Queued: Adicionado à fila
    Queued --> Assigned: Recursos atribuídos
    Assigned --> InProgress: Início do trabalho
    InProgress --> Completed: Trabalho finalizado
    InProgress --> Paused: Pausa temporária
    Paused --> InProgress: Retomada
    
    Queued --> Cancelled: Cancelamento
    Assigned --> Cancelled: Cancelamento
    InProgress --> Failed: Erro/Falha
```

## 🔴 Redis - Fila de Execução

A fila é implementada como **Sorted Set** no Redis:

```mermaid
graph LR
    subgraph "Redis Sorted Set"
        A["execution:queue"]
    end
    
    subgraph "Itens na Fila"
        B["OS-001 (score: 1702000000)"]
        C["OS-002 (score: 1702000100)"]
        D["OS-003 (score: 1702000200)"]
    end
    
    A --> B
    A --> C
    A --> D
    
    E[ZADD] --> A
    F[ZPOPMIN] --> A
    G[ZRANGE] --> A
```

**Operações:**
- `ZADD` - Adicionar à fila com score (timestamp)
- `ZPOPMIN` - Remover próximo (FIFO)
- `ZRANGE` - Listar fila ordenada
- `ZCARD` - Contar itens

## 📨 Eventos do Saga

### Eventos Publicados

| Evento | Quando |
|--------|--------|
| `ExecutionStartedEvent` | Execução iniciada |
| `ExecutionCompletedEvent` | Execução finalizada |
| `ExecutionFailedEvent` | Execução falhou (compensação) |

### Eventos Consumidos

| Evento | Ação |
|--------|------|
| `BudgetApprovedEvent` | Cria execução + Adiciona à fila |
| `PaymentConfirmedEvent` | Cria execução (se não existe) |
| `OrderCancelledEvent` | Cancela execução pendente |

## 🧪 Testes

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
| **Cobertura Total** | 91.3% ✅ |
| **Testes** | 290 |

## 🔧 Configuração

### Variáveis de Ambiente

| Variável | Descrição |
|----------|-----------|
| `ConnectionStrings__DefaultConnection` | PostgreSQL |
| `ConnectionStrings__Redis` | Redis |
| `RabbitMQ__Host` | Host do RabbitMQ |

### appsettings.json

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=autoserviceflow_execution;...",
    "Redis": "localhost:6379"
  }
}
```

## 🐳 Docker

```bash
docker build -t autoserviceflow-execution-service .
docker run -p 5047:8080 autoserviceflow-execution-service
```

## 📈 Health Checks

```
GET /health          # Health check geral
GET /health/ready    # Readiness (PostgreSQL + Redis + RabbitMQ)
GET /health/live     # Liveness
```

## 📊 Observabilidade

O serviço possui integração completa com **OpenTelemetry** e **Serilog** para observabilidade:

### OpenTelemetry (Traces + Metrics)

```mermaid
graph LR
    subgraph "Execution Service"
        A[HTTP Request] --> B[AspNetCore Instrumentation]
        B --> C[SQL Instrumentation]
        C --> D[Redis Instrumentation]
        D --> E[HttpClient Instrumentation]
    end
    
    E --> F[OTLP Exporter]
    F --> G[New Relic]
```

**Instrumentações:**
- `AspNetCore` - Traces de requisições HTTP
- `SqlClient` - Traces de queries PostgreSQL
- `StackExchangeRedis` - Traces de operações Redis
- `HttpClient` - Traces de chamadas externas

**Métricas:**
- Runtime (.NET metrics)
- Process (CPU, Memory)
- ASP.NET Core (requests, latência)

### Serilog (Logs Estruturados)

```json
{
  "Timestamp": "2025-12-22T00:00:00Z",
  "Level": "Information",
  "MessageTemplate": "Execution {ExecutionCode} started",
  "Properties": {
    "ExecutionCode": "EXE-2025-001",
    "TechnicianId": "guid-123",
    "CorrelationId": "abc-123",
    "ServiceName": "execution-service"
  }
}
```

### Configuração

```bash
# Variáveis de ambiente para New Relic
NEW_RELIC_LICENSE_KEY=your-license-key

# Ou via appsettings.json
{
  "OpenTelemetry": {
    "Exporter": "otlp",
    "NewRelic": {
      "LicenseKey": "your-license-key"
    }
  }
}
```

### Dashboards New Relic

| Dashboard | Descrição |
|-----------|-----------|
| Visão Geral | Métricas agregadas dos 3 microsserviços |
| Execution Service | Métricas específicas deste serviço |
| Métricas de Negócio | Execuções, fila, técnicos |
| Infraestrutura | Redis, Saga Pattern |

---

**Autor:** Rafael Henrique Barbosa Pereira (RM366243)  
**Instituição:** FIAP - Pós-Tech Software Architecture  
**Fase:** 4 - Arquitetura de Microsserviços
