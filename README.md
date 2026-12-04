
# E-Commerce Microservices POC

A hands-on proof of concept for building **event-driven microservices on .NET** with reliable messaging, an API gateway and full observability, all running locally with one `docker compose` command.

It is a learning and portfolio project. The business logic is intentionally small (cases and customers), so the focus stays on the architecture and the production patterns around it.

> **Part of a set of 4 repos**
> 1. **E-Commerce Microservices POC** (this repo): API, messaging, gateway, observability
> 2. Resilience POC: timeout, retry, circuit breaker, bulkhead, fallback
> 3. Saga POC (MassTransit): customer onboarding orchestration
> 4. Auth POC (Keycloak): OAuth2 / OIDC with Angular, BFF and API-to-API

---

## Table of contents

- [What this project demonstrates](#what-this-project-demonstrates)
- [Architecture](#architecture)
- [Repository structure](#repository-structure)
- [Tech stack](#tech-stack)
- [Prerequisites](#prerequisites)
- [Quick start](#quick-start)
- [URLs and ports](#urls-and-ports)
- [Try it](#try-it)
- [How the messaging works](#how-the-messaging-works)
- [Observability](#observability)
- [API gateway](#api-gateway)
- [Configuration](#configuration)
- [Troubleshooting](#troubleshooting)
- [Known limitations](#known-limitations)

---

## What this project demonstrates

| Topic | What is implemented |
|---|---|
| **Clean Architecture** | `Api`, `Application`, `Domain`, `Persistance`, `Message` and `Infrastructure` projects with dependencies pointing inward |
| **CQRS** | Commands and queries handled with MediatR |
| **Domain events** | Raised in the aggregate and dispatched by an EF Core `SaveChanges` interceptor |
| **Transactional outbox** | MassTransit EF Core **bus outbox**: the database change and the outgoing message commit together, so no message is lost if the broker is down |
| **Inbox / idempotent consumer** | The Notification service records processed messages (`InboxState`) so a redelivered message is not processed twice |
| **Asynchronous messaging** | MassTransit over RabbitMQ: publish/subscribe fan-out to several consumers |
| **Consumer retry** | Exponential back-off retry on the consumer side, then the message moves to the `_error` queue |
| **API gateway** | YARP reverse proxy with path-based routing and **rate limiting** (100 requests per minute per client IP) |
| **Horizontal scaling** | `ec-api` runs as **3 replicas** behind Docker's DNS round robin |
| **Caching** | Redis distributed cache for cached queries (the app keeps working if Redis is down) |
| **Observability** | Structured logs (Serilog, Loki), metrics (Prometheus), distributed traces (OpenTelemetry, Tempo), dashboards (Grafana) |
| **Correlation** | `X-Correlation-Id` is generated or reused per request, written to every log line and carried in messages |
| **Containers** | Multi-stage Dockerfiles, one compose file for the whole stack, health checks and start-up ordering |

---

## Architecture

```mermaid
flowchart LR
    Client([Client]) --> GW[API Gateway<br/>YARP :8080<br/>rate limiting]
    GW -->|/case/*| API["EC.Api x3 replicas<br/>(:8091-8093)"]
    GW -->|/sales/*| SALES[Sales API :8082]

    API -->|EF Core + outbox| DB[(SQL Server<br/>EC_POC_DB)]
    API -->|cache| REDIS[(Redis)]
    DB -. outbox delivery .-> MQ{{RabbitMQ}}

    MQ -->|CaseCreatedEvent| NOTIF[Notification Service<br/>consumer + inbox]
    MQ -->|CaseCreatedEvent| INV[Case Investigation<br/>console consumer]
    INV -->|StartScreeningCommand| MQ
    NOTIF -->|inbox tables| DB

    API & NOTIF -->|OTLP traces| TEMPO[Tempo]
    API & NOTIF -->|/metrics| PROM[Prometheus]
    API & NOTIF -->|stdout logs| ALLOY[Alloy] --> LOKI[Loki]
    TEMPO & PROM & LOKI --> GRAF[Grafana :3000]
```

### The main flow: creating a case

1. A client calls `POST /case` through the gateway.
2. `EC.Api` handles the command, saves the case, and the domain event handler publishes `CaseCreatedEvent`.
3. Because of the **bus outbox**, the event is written to the outbox table in the **same transaction** as the case. A background delivery service then publishes it to RabbitMQ.
4. **Two independent consumers** receive the same event:
   - **Notification Service** (runs in compose) logs the notification, using an inbox for duplicate protection.
   - **Case Investigation** (console app) starts an investigation and sends a `StartScreeningCommand` to a screening service (see the Saga repo).
5. The request, logs, metrics and traces all share the same correlation id.

---

## Repository structure

```
.
├── ApiGateway/                  # YARP gateway (routing + rate limiting)
├── CoreApplication/             # The main system
│   ├── EC.Api/                  # ASP.NET Core Web API (controllers, middleware)
│   ├── EC.Application/          # Commands, queries, handlers, DTOs, domain event handlers
│   ├── EC.Domain/               # Entities, aggregates, enums, repository interfaces
│   ├── EC.Persistance/          # EF Core DbContext, migrations, MassTransit config, interceptors
│   ├── EC.Message/              # Shared message contracts (events and commands)
│   ├── EC.Infrastructure/       # Infrastructure helpers
│   ├── docker-compose.yml       # Whole stack: app + dependencies + observability
│   ├── docker-compose.deps.yml  # Only SQL Server (for running EC.Api from Visual Studio)
│   ├── alloy/ prometheus/ tempo/ grafana/   # Observability configuration
│   └── Scripts/                 # EF migration helper scripts (PowerShell)
├── NotificationService/         # MassTransit consumer + inbox (own EF migrations)
├── CaseInvestigation/           # Console app: consumes CaseCreatedEvent, sends a command
└── SalesService/                # Tiny second backend to prove path-based gateway routing
```

> Keep this folder layout. The compose file builds images using the parent folder as the build context, so `ApiGateway`, `NotificationService`, `SalesService` and `CoreApplication` must stay side by side.

---

## Tech stack

**.NET 10**, ASP.NET Core, EF Core 10, SQL Server 2022, MassTransit 8 (RabbitMQ), MediatR, YARP, Redis, Serilog, OpenTelemetry, Prometheus, Grafana, Loki, Tempo, Alloy, Docker and Docker Compose.

---

## Prerequisites

- [Docker Desktop](https://www.docker.com/products/docker-desktop/) (running)
- [.NET 10 SDK](https://dotnet.microsoft.com/download) (a newer SDK installed alongside is fine)
- EF Core tools, version 10:
  ```
  dotnet tool install --global dotnet-ef --version "10.*"
  ```
- Free local ports: `1433`, `5672`, `15672`, `6379`, `3000`, `3100`, `3200`, `4317`, `8080`, `8082`, `8091-8093`, `9090`

---

## Quick start

All commands below are for **Windows Command Prompt**. For PowerShell use `$env:NAME="value"`, for bash use `export NAME=value`.

### 1. Start the stack

```
cd CoreApplication
docker compose up -d --build
docker compose ps
```

Wait until `sqlserver` shows **healthy** (about 30 seconds). This builds 4 images (`ecapi`, `ecnotification`, `ecsalesservice`, `ecapigateway`) and pulls SQL Server, RabbitMQ, Redis, Loki, Alloy, Prometheus, Tempo and Grafana.

### 2. Create the databases (EF Core migrations)

The API does not apply migrations on start-up, so run them once. Both use the database `EC_POC_DB`; the Notification service keeps its tables in the `notification` schema.

```
:: --- main database ---
cd CoreApplication
set "ConnectionStrings__AppConnectionString=Server=localhost,1433;Database=EC_POC_DB;User Id=sa;Password=YourStrong@Pass123;TrustServerCertificate=True;MultipleActiveResultSets=true"
dotnet ef database update --project EC.Persistance --startup-project EC.Api\EC.Api

:: --- notification schema ---
cd ..\NotificationService\EC.NotificationService\EC.NotificationService
dotnet ef database update
```

The Notification project reads an optional `NOTIFICATION_DB` env var and otherwise defaults to the connection string above.

### 3. Restart the services so they pick up the tables

```
cd CoreApplication
docker compose restart ec-api ec-notification
```

### 4. (Optional) Start the Case Investigation consumer

It is not part of compose, so it runs on your machine:

```
cd CaseInvestigation\EC.CaseInvestigation.Console
dotnet run
```

### 5. Stop everything

```
docker compose down        # keep the data volumes
docker compose down -v     # also delete SQL / Loki / Prometheus / Grafana data
```

---

## URLs and ports

| What | URL | Notes |
|---|---|---|
| API gateway | http://localhost:8080 | Single entry point (`/case/*`, `/sales/*`) |
| EC.Api Swagger | http://localhost:8091/swagger | Direct access; replicas on 8091, 8092, 8093 |
| Sales API | http://localhost:8082/sales/ping | Direct access |
| RabbitMQ management | http://localhost:15672 | `guest` / `guest` |
| Grafana | http://localhost:3000 | Anonymous admin (local only) |
| Prometheus | http://localhost:9090 | Check Status > Targets |
| SQL Server | `localhost,1433` | `sa` / `YourStrong@Pass123` (override with `SQL_SA_PASSWORD`) |

---

## Try it

### Create a case through the gateway

```
curl -X POST http://localhost:8080/case -H "Content-Type: application/json" -d "{\"name\":\"Acme Ltd\",\"caseType\":1,\"address\":{\"city\":\"Pune\"}}"
```

`caseType`: `1` = Business, `2` = Individual. You can also use Swagger on `http://localhost:8091/swagger`.

```
curl http://localhost:8080/case
```

Other endpoints (call `EC.Api` directly on port 8091): `GET /case/{id}`, `POST /customer`, `GET /customer`.

### Verify the messaging end to end

1. **Outbox and inbox in SQL Server** (`EC_POC_DB`):
   ```sql
   SELECT * FROM dbo.OutboxMessage;        -- delivered rows are cleared quickly
   SELECT * FROM dbo.OutboxState;
   SELECT * FROM notification.InboxState;  -- one row per message the notification service consumed
   ```
2. **RabbitMQ UI**: an exchange for `CaseCreatedEvent`, and a queue `EC.NotificationService` with a message-rate spike.
3. **Consumer logs**: `docker compose logs -f ec-notification`.

### Experiment 1: the consumer is down (decoupling)

```
docker compose stop ec-notification
```
Create a case. The API still answers normally, and the queue `EC.NotificationService` shows **Ready = 1** in RabbitMQ. Then:
```
docker compose start ec-notification
```
The queue drains and the handler runs. The producer never depended on the consumer being alive.

### Experiment 2: retry and the error queue

In `NotificationService/.../Handlers/CaseCreateHandler.cs` uncomment the `throw new Exception(...)` line, rebuild (`docker compose up -d --build ec-notification`) and create a case. The consumer retries 3 times with exponential back-off, then the message lands in the `EC.NotificationService_error` queue. Restore the line afterwards.

### Experiment 3: rate limiting

Send more than 100 requests per minute to the gateway from one client. Extra requests get `429 Too Many Requests` with a `Retry-After` header.

### Experiment 4: scaling

`GET http://localhost:8080/case` repeatedly, then open Grafana. Requests spread over the 3 `ec-api` replicas (Prometheus scrapes every replica individually).

---

## How the messaging works

```mermaid
sequenceDiagram
    participant C as Client
    participant A as EC.Api
    participant D as SQL Server
    participant B as RabbitMQ
    participant N as Notification Service

    C->>A: POST /case
    A->>D: BEGIN TX: insert Case + insert OutboxMessage (CaseCreatedEvent)
    A->>D: COMMIT
    A-->>C: 201 Created
    Note over A,D: Bus outbox delivery service polls the outbox
    A->>B: publish CaseCreatedEvent
    B->>N: deliver
    N->>D: BEGIN TX: insert InboxState + run handler
    N->>D: COMMIT
    N-->>B: ack
```

**Why an outbox?** Without it, "save to the database, then publish" can fail halfway: the case is saved but the event is lost (or the reverse). The outbox turns both into one atomic database transaction.

**Why an inbox?** RabbitMQ gives at-least-once delivery, so duplicates are possible. The inbox remembers message ids and skips duplicates.

**Retry policy (consumer side):** exponential, 3 attempts (1 s, growing up to 30 s). After that the message goes to the `_error` queue instead of blocking the queue.

---

## Observability

| Signal | How | Where to look |
|---|---|---|
| **Logs** | Serilog writes JSON to stdout, Alloy reads Docker logs and ships them to Loki | Grafana > Explore > Loki, filter by `CorrelationId` |
| **Metrics** | `prometheus-net` exposes `/metrics` (API) and a standalone metric server on `:9101` (Notification); Prometheus scrapes every replica via DNS service discovery | Grafana > Explore > Prometheus |
| **Traces** | OpenTelemetry (ASP.NET Core, HttpClient, EF Core, MassTransit) sends OTLP to Tempo | Grafana > Explore > Tempo (publish and consume spans are linked) |

Data sources are provisioned automatically from `CoreApplication/grafana/provisioning`.

---

## API gateway

Configuration lives in `ApiGateway/EC.ApiGateway/EC.ApiGateway/appsettings.json`.

| Route | Cluster | Destination |
|---|---|---|
| `/case/{**catch-all}` | `ec-api-cluster` | `http://ec-api:8080` (Docker DNS balances the 3 replicas) |
| `/sales/{**catch-all}` | `sales-api-cluster` | `http://sales-api:8080` |

Rate limit: fixed window, 100 requests per 60 seconds per client IP, returning `429` with `Retry-After`.

---

## Configuration

| Setting | Default | Override |
|---|---|---|
| SQL `sa` password | `YourStrong@Pass123` | `SQL_SA_PASSWORD` environment variable before `docker compose up` |
| Connection string | set in compose for the containers | `ConnectionStrings__AppConnectionString` |
| RabbitMQ | `guest` / `guest`, `rabbitmq://rabbitmq` in containers | `RabbitMqSettings__*` |

> All credentials here are **local development defaults**. Do not reuse them anywhere real.

---

## Troubleshooting

| Problem | Fix |
|---|---|
| `dotnet ef` is not recognized | Install the .NET 10 SDK, then `dotnet tool install --global dotnet-ef --version "10.*"`, and reopen the terminal |
| "An Application Control policy has blocked this file" (Windows) | Smart App Control blocks locally built DLLs. Turn it off in Windows Security, or run the migration inside a container: `docker run --rm --network ec_default -v "<repo>:/src" -w /src/CoreApplication -e "ConnectionStrings__AppConnectionString=Server=sqlserver,1433;Database=EC_POC_DB;User Id=sa;Password=YourStrong@Pass123;TrustServerCertificate=True;MultipleActiveResultSets=true" mcr.microsoft.com/dotnet/sdk:10.0 sh -c "dotnet tool install --global dotnet-ef --version 10.0.15 && /root/.dotnet/tools/dotnet-ef database update --project EC.Persistance --startup-project EC.Api/EC.Api"` (delete `bin` and `obj` first) |
| SSMS / SQL login fails after changing the password | The data volume keeps the old password. `docker compose down -v` and start again |
| Port already in use | Stop the local SQL Server / RabbitMQ / Redis, or change the host port in `docker-compose.yml` |
| Swagger returns 404 | Swagger is enabled only in the `Development` environment (set in compose for `ec-api`). Use `http`, not `https` |
| Nothing shows in `notification.InboxState` | Run the Notification migration, then restart `ec-notification`. Check `docker compose logs ec-notification` |

---

## Known limitations

- Business logic is minimal on purpose (cases and customers). This repo is about the architecture.
- The Sales service is a one-endpoint stub that proves gateway routing.
- Notification and Case Investigation only log. They do not call real systems.
- The gateway has no authentication here. See the **Auth POC** repo for OAuth2 / OIDC with Keycloak.
- Local development setup only: plain HTTP, default passwords, anonymous Grafana.

---

## Related repositories

- **Resilience POC**: timeout, retry, circuit breaker, bulkhead and fallback with Polly
- **Saga POC (MassTransit)**: orchestrated customer onboarding
- **Auth POC (Keycloak)**: browser, BFF and service-to-service authentication
Displaying MS.txt.
