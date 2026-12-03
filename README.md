# BillingEngine — Motor de Cobranças Recorrentes e Lembretes

Motor backend orientado a eventos para gestão de cobranças recorrentes (Pix e Boleto), disparo assíncrono de lembretes e liquidação via Webhooks seguros. Projetado com foco em **resiliência**, **idempotência**, **concorrência distribuída** e **segurança de APIs** para o mercado financeiro.

---

## Arquitetura e Decisões Técnicas

A solução segue **Clean Architecture** com separação física entre o processo HTTP (**API**) e o processamento em segundo plano (**Worker**), permitindo escalabilidade independente.

```text
Cliente / Gateway ──► BillingEngine.Api (REST + Webhook HMAC)
                              │
                              ▼
                         PostgreSQL (Source of Truth / ACID)
                              ▲
                              │ (Dapper - leitura em lote)
                     BillingEngine.Worker
                      ├── Scheduler + Redis Distributed Lock
                      ├── Publish ──► RabbitMQ (MassTransit)
                      └── Consumer ──► Idempotência (Redis + DB) + Retry + DLQ
```

### Principais Decisões de Engenharia
* **Valores monetários em centavos (`BIGINT`):** Elimina erros de arredondamento de ponto flutuante (`FLOAT`/`DOUBLE`) em cálculos financeiros.
* **EF Core + Dapper (CQRS leve):** EF Core gerencia comandos de escrita, migrations e integridade transacional; Dapper executa varreduras em lote no Worker sem overhead de *Change Tracking*.
* **Idempotência em duas camadas:** Checagem rápida em memória via **Redis** combinada com constraint `UNIQUE` no **PostgreSQL** (`notification_logs` e `webhook_events`), impedindo notificações ou liquidações duplicadas mesmo em caso de reinício de cache.
* **Distributed Lock no Redis:** Garante que múltiplas réplicas do Worker não varram e publiquem as mesmas faturas simultaneamente, usando `SET NX` e liberação atômica via script Lua.
* **Resiliência com MassTransit + RabbitMQ:** Política de *Retry* com *Exponential Backoff* para falhas transitórias e roteamento automático de falhas permanentes para **Dead Letter Queue (DLQ)**.
* **Segurança de Webhooks:** Validação de assinatura **HMAC-SHA256** no header HTTP e proteção contra *Replay Attacks*.
* **Padronização de erros (RFC 7807):** Tratamento global de exceções com `IExceptionHandler` retornando `ProblemDetails` sem exposição de *stack traces*.

---

## Stack Tecnológica

* **Runtime / Framework:** C# / .NET (ASP.NET Core Web API & Worker Service)
* **Banco de Dados:** PostgreSQL 16 (EF Core + Npgsql + Dapper)
* **Mensageria:** RabbitMQ 3 + MassTransit
* **Cache / Lock Distribuído:** Redis 7 (StackExchange.Redis)
* **Testes:** xUnit
* **Infraestrutura:** Docker e Docker Compose

---

## Estrutura da Solution

```text
BillingEngine/
├── src/
│   ├── BillingEngine.Domain/           # Entidades ricas, Enums e Interfaces de repositório
│   ├── BillingEngine.Application/      # Casos de uso, DTOs, Exceções e Contratos de eventos
│   ├── BillingEngine.Infrastructure/   # EF Core, Dapper, Redis, MassTransit/RabbitMQ
│   ├── BillingEngine.Api/              # Controllers REST, ProblemDetails e Webhook HMAC
│   └── BillingEngine.Worker/           # Scheduler (BackgroundService) e Consumers
├── tests/
│   ├── BillingEngine.UnitTests/        # Testes unitários de domínio e regras de negócio
│   └── BillingEngine.IntegrationTests/ # Testes de integração ponta a ponta
└── docker-compose.yml
```

---

## Como Executar Localmente

### Pré-requisitos
* [.NET SDK](https://dotnet.microsoft.com/) (8.0+)
* [Docker Desktop](https://www.docker.com/products/docker-desktop/)

### Passo a passo

1. **Clone o repositório e configure as variáveis de ambiente:**
   ```bash
   git clone https://github.com/yanventura/billing-engine.git
   cd billing-engine
   cp .env.example .env
   ```

2. **Suba a infraestrutura (PostgreSQL, RabbitMQ e Redis):**
   ```bash
   docker compose up -d
   docker compose ps
   ```

3. **Aplique as migrations no PostgreSQL:**
   ```bash
   dotnet ef database update --project src/BillingEngine.Infrastructure --startup-project src/BillingEngine.Api
   ```

4. **Execute a API:**
   ```bash
   dotnet run --project src/BillingEngine.Api
   ```
   Acesse a documentação interativa no Swagger em `http://localhost:<porta>/swagger`.

5. **Execute o Worker (em outro terminal):**
   ```bash
   dotnet run --project src/BillingEngine.Worker
   ```
   O painel de gerenciamento do RabbitMQ fica disponível em `http://localhost:15672`.

---

## Endpoints Principais (API v1)

| Método | Rota | Descrição |
| :--- | :--- | :--- |
| `POST` | `/api/v1/customers` | Cadastra um novo cliente (CPF/CNPJ único) |
| `GET` | `/api/v1/customers/{id}` | Consulta cliente por ID |
| `POST` | `/api/v1/billing-plans` | Cria um plano de cobrança recorrente (Pix/Boleto) |
| `GET` | `/api/v1/billing-plans/{id}` | Consulta plano por ID |
| `POST` | `/api/v1/invoices` | Gera uma fatura vinculada a um plano ativo |
| `GET` | `/api/v1/invoices/{id}` | Consulta fatura por ID |
| `GET` | `/api/v1/invoices/by-customer/{customerId}` | Lista faturas de um cliente |
| `POST` | `/api/v1/webhooks/payments` | Recebe confirmação de pagamento com validação HMAC-SHA256 |

---

## Roadmap de Implementação

- [x] **Fase 1:** Scaffolding Clean Architecture e infraestrutura Docker (PostgreSQL, RabbitMQ, Redis)
- [x] **Fase 2:** Entidades ricas de Domínio, Fluent API no EF Core e Migration inicial
- [x] **Fase 3:** API REST (Clientes, Planos e Faturas) com tratamento global `ProblemDetails`
- [x] **Fase 4:** Worker agendado com Distributed Lock (Redis), Dapper e publicação no RabbitMQ
- [x] **Fase 5:** Consumer de lembretes com idempotência em duas camadas, Retry (Backoff) e DLQ
- [x] **Fase 6:** Endpoint de Webhook de pagamento com validação HMAC-SHA256
- [x] **Fase 7:** Testes unitários/integração (xUnit) e Dockerfiles multi-stage para API e Worker