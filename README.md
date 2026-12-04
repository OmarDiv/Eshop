# EShop — Modular E-Commerce Backend

A modular e-commerce backend built with **ASP.NET Core 10**, exploring **Modular Monolith**, **Clean Architecture principles**, **Domain-Driven Design (DDD)**, and asynchronous integration between business modules.

The application is organized as a single deployable API while separating business capabilities into independent .NET modules. This keeps deployment and local development simple while creating clearer boundaries for domain logic, data access, and module-to-module communication.

> **Project status:** Work in progress. Catalog, Basket, and Identity modules have implementation structure and registrations in place. Ordering is currently a scaffold and should not be considered a complete checkout/order workflow.

## Architecture

### Modular Monolith

The API host composes the modules into one ASP.NET Core application:

- **Catalog** — product catalog features, persistence, and catalog domain events.
- **Basket** — basket-related features, repository abstraction, and Redis-backed repository decoration.
- **Identity** — identity-related application features and integration with Keycloak as the identity provider.
- **Ordering** — planned order-processing module; currently a starting point for further implementation.

Each module exposes its own registration and startup/migration hooks. The API host wires modules together and configures shared infrastructure.

### Design principles and patterns

- **DDD building blocks** in shared code and module domain areas.
- **Feature-oriented organization** inside modules.
- **MediatR** for request/handler discovery and application flow.
- **Carter** for endpoint/module discovery.
- **Domain-event dispatch** and auditing through EF Core save-changes interceptors.
- **MassTransit and RabbitMQ** for message-based integration.
- **Module contracts** (such as Catalog.Contracts) to share explicitly defined cross-module types instead of referencing a module's internal implementation.
- **Database contexts per implemented module** with PostgreSQL and module-level migration startup.

This is a modular monolith, not a set of independently deployed microservices. Modules currently run inside the same API process and share the deployment lifecycle.

## Technology Stack

| Area | Technologies |
|---|---|
| Backend | C#, ASP.NET Core 10 |
| Application flow | MediatR, Carter |
| Persistence | Entity Framework Core, PostgreSQL, Npgsql |
| Cache | Redis / ASP.NET Core distributed cache |
| Messaging | MassTransit, RabbitMQ |
| Authentication | Keycloak, OpenID Connect, JWT Bearer authentication |
| Logging | Serilog, Seq |
| Local infrastructure | Docker Compose |

## Repository Structure

```text
Eshop/
├── Bootstrapper/
│   └── Eshop.API/                 # API host, middleware, module composition
├── Modules/
│   ├── Basket/
│   │   └── Basket/                # Basket module and persistence/features
│   ├── Catalog/
│   │   ├── Catalog/               # Catalog module implementation
│   │   └── Catalog.Contracts/      # Public contracts for cross-module use
│   ├── Identity/
│   │   └── Identity/               # Identity features and Keycloak integration
│   └── Ordering/
│       └── Ordering/               # Ordering module scaffold
├── Shared/
│   ├── Shared/                     # Common DDD, data, behaviors, exceptions, utilities
│   ├── Shared.Contracts/           # Shared contract types
│   └── Shared.Messaging/           # Messaging abstractions and integration
├── docs/
│   └── identity-study/              # Identity implementation/study notes
├── docker-compose.yml              # Infrastructure service definitions
├── docker-compose.override.yml     # Local development ports and configuration
└── Eshop.slnx
```

## Infrastructure

Docker Compose is configured for the following local services:

| Service | Purpose | Local endpoint |
|---|---|---|
| PostgreSQL | Application database | `localhost:5432` |
| Redis | Distributed cache | `localhost:6379` |
| RabbitMQ | Message broker and management UI | `localhost:5672`, UI: `localhost:15672` |
| Keycloak | Identity and access management | `localhost:9090` |
| Seq | Structured log collection | Ingestion: `localhost:5341`, UI: `localhost:9091` |

The Keycloak realm configuration is imported from `Modules/Identity/realm-export.json` when the identity container starts.

## Getting Started

### Prerequisites

- .NET 10 SDK
- Docker Desktop or Docker Engine with Docker Compose
- Git

### 1. Clone the repository

```bash
git clone https://github.com/OmarDiv/Eshop.git
cd Eshop
```

### 2. Configure local secrets

The Compose configuration expects a Keycloak admin client secret through `KEYCLOAK_ADMIN_CLIENT_SECRET`. Set it in your local environment or in a local `.env` file before starting the stack.

Do not commit real credentials or production secrets. The repository includes development-oriented defaults in its local Compose configuration; replace them with secure values before using this setup beyond local development.

### 3. Start infrastructure

```bash
docker compose up -d
```

### 4. Run the API

Open `Eshop.slnx` in Visual Studio or run the API project from the repository root:

```bash
dotnet run --project Bootstrapper/Eshop.API/Eshop.API.csproj
```

The API configures its database, Redis, Keycloak, logging, and messaging integrations through application configuration. Check `Bootstrapper/Eshop.API/appsettings.json` and the Development settings, and ensure connection strings and service URLs match your local Compose services.

> Database migrations for the implemented Catalog, Basket, and Identity contexts are invoked during application startup. Ordering currently has no completed persistence/workflow setup.

## Authentication

Keycloak is used as the external identity provider. The API configures JWT Bearer authentication and validates tokens issued by the EShop realm.

The realm export defines:

- Realm: `eshop`
- Web client: `eshop-web`
- Realm roles: `Admin`, `Customer`
- OpenID Connect standard flow with PKCE S256 for the public web client
- A confidential service client for Identity module administrative user-management operations

For local development, Keycloak is exposed at `http://localhost:9090`. Use the realm/client configuration in `Modules/Identity/realm-export.json` as the source of truth and supply the required client secret locally.

## Observability

- **Serilog** provides structured application logging and HTTP request logging.
- **Seq** is configured as a log sink for local inspection.
- Shared EF Core interceptors support auditing and domain-event dispatch during save operations.

## Architectural Direction

The project is intentionally structured as a modular monolith: business modules live in separate projects, the API host composes them, and contracts/messaging provide explicit integration points.

Potential future architecture improvements include automated architecture tests to enforce dependency rules, stronger documentation of allowed module dependencies, and clearer module-specific database/schema boundaries. These are design goals—not claims that architecture tests or strict cross-module dependency enforcement are already implemented.

## License

No license has been specified yet. Please contact the repository owner before reusing this project as a published or commercial product.
