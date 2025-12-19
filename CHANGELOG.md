# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [v1.1.0] - 2025-12-19

### 🔒 Security (RBAC)

- JWT Bearer Authentication integrado com auth-fn
- Políticas de autorização: AdminOnly, TechnicianOrAdmin, ClientOnly, Authenticated
- `CurrentUserService` para extrair claims do token
- Endpoints protegidos com `RequireAuthorization()`
- Endpoints de execução restritos a TechnicianOrAdmin
- Criação de Technicians/Workstations restrito a AdminOnly

### 🏗️ Architecture

- `JwtAuthExtensions.cs` para configuração centralizada de JWT
- `ICurrentUserService` e `CurrentUserService` para injeção de contexto do usuário
- appsettings.json atualizado com configuração Jwt (SecretKey, Issuer, Audience)
- docker-compose.yml atualizado com variáveis JWT

---

## [v1.0.0] - 2025-12-18

### 🚀 Features

- Microsserviço de Execução de Serviços
- ~10 endpoints REST para gestão de fila, execuções, técnicos e estações
- Clean Architecture (Domain, Application, Application.Contracts, Infrastructure, Api)
- CQRS com MediatR para Commands e Queries
- Saga Pattern Coreografado com 3 consumers de eventos
- Fila de execução em tempo real com Redis
- DatabaseSeeder para dados iniciais de desenvolvimento

### 📡 Eventos Publicados

- `ExecutionStartedEvent` - Quando execução inicia
- `ExecutionCompletedEvent` - Quando execução finaliza
- `ExecutionFailedEvent` - Quando execução falha
- `ExecutionCancelledEvent` - Quando execução é cancelada

### 📥 Eventos Consumidos

- `BudgetApprovedEvent` - Adiciona à fila de execução
- `PaymentConfirmedEvent` - Confirma na fila
- `OrderCancelledEvent` - Remove da fila

### 🏗️ Infrastructure

- Redis para fila de execução (NoSQL)
- PostgreSQL para persistência (SQL)
- RabbitMQ + MassTransit para mensageria
- Docker + docker-compose para desenvolvimento local
- RedisExecutionQueueService para gerenciamento de fila

### 🧪 Tests

- 290 testes unitários passando
- 91.3% de cobertura de linhas
- Testes de integração com Testcontainers.Redis

### 📚 Documentation

- README.md com arquitetura e endpoints
- Swagger/OpenAPI integrado

---

[v1.0.0]: https://github.com/AutoServiceFlow-12SOAT/autoserviceflow-execution-service/releases/tag/v1.0.0

