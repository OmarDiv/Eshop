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

## Architecture Decisions & Trade-offs

### Why a Modular Monolith?

I chose a Modular Monolith because EShop needs separation between business capabilities such as Catalog, Basket, and Identity, but does not currently require each capability to be deployed and operated as an independent service.

Keeping the modules inside one ASP.NET Core host provides:

- **Clearer business organization:** Each module has its own project and responsibility, making the codebase easier to navigate and evolve.
- **Simpler deployment:** The application is deployed as one unit instead of coordinating multiple service releases.
- **Simpler local development and debugging:** Developers can run and debug the application without managing a distributed set of services.
- **Lower operational overhead:** No need to introduce service discovery, network calls, or distributed tracing for every interaction from the start.

This choice also has trade-offs:

- Modules share the same deployment lifecycle; they cannot be released independently in the current setup.
- Scaling is mainly application-wide rather than independently scaling a single business capability.
- A modular monolith can become a tightly coupled monolith if module dependencies and data ownership are not controlled.
- A failure or resource issue in the shared process may affect multiple modules.

Microservices could become appropriate if a module develops a strong need for independent deployment, scaling, ownership, or fault isolation. Extracting services too early would add network failure handling, distributed observability, eventual consistency, message reliability, and operational complexity before those benefits are justified.

### Why Clean Architecture Principles?

Clean Architecture principles help separate business rules and application behavior from delivery and infrastructure details.

The intent is to make responsibilities clearer and reduce the degree to which business code depends directly on frameworks, database implementation, or HTTP concerns.

Benefits include maintainability, testability, and flexibility when infrastructure or delivery mechanisms change.

The trade-off is additional abstractions, project structure, and boilerplate. For simple features, applying every layer or interface mechanically can make the code harder to follow. The goal is meaningful separation, not abstraction for its own sake.

### Why DDD?

DDD concepts help shape the code around business capabilities and domain responsibilities instead of organizing everything only by technical concerns.

In EShop, modules such as Catalog and Basket represent separate business areas and provide a foundation for keeping their behavior and data responsibilities distinct.

DDD can improve domain clarity and help protect business rules as complexity grows. However, it requires design effort and can become overengineering if used for straightforward CRUD functionality without meaningful domain behavior.

### Module Boundaries and Data Ownership

Implemented modules have their own DbContext registrations and persistence setup, while the API host composes them. This provides a useful separation of persistence models, but separate DbContexts alone do not guarantee full isolation: the current modules use a shared PostgreSQL connection configuration.

The intended direction is to keep module internals private, share only explicit contracts when needed, and avoid direct access to another module's data or implementation. Stronger enforcement—such as architecture tests and stricter schema or data ownership rules—is a potential improvement and is not claimed to be fully implemented yet.

### Why Asynchronous Messaging?

MassTransit and RabbitMQ provide a mechanism for asynchronous integration and event-driven workflows where a module does not need an immediate in-process response from another capability.

Messaging can reduce direct coupling and support workflows that evolve independently. Its trade-offs include eventual consistency, duplicate message handling, retries, idempotency, monitoring, and more complex debugging. It should be used where asynchronous communication fits the business workflow, not as a replacement for every direct method call.

### Evolving the Architecture

These decisions are based on the project's current scope, not on a belief that one architecture is universally best. The design can evolve as business requirements, traffic, team ownership, and operational needs change.

A future move toward independently deployed services should be driven by concrete requirements and supported by stronger module boundaries, explicit contracts, data ownership, and reliable integration patterns—not simply by splitting projects into services.

## Architectural Direction

The project is intentionally structured as a modular monolith: business modules live in separate projects, the API host composes them, and contracts/messaging provide explicit integration points.

Potential future architecture improvements include automated architecture tests to enforce dependency rules, stronger documentation of allowed module dependencies, and clearer module-specific database/schema boundaries. These are design goals—not claims that architecture tests or strict cross-module dependency enforcement are already implemented.

## License

No license has been specified yet. Please contact the repository owner before reusing this project as a published or commercial product.
