
# ByteLink

ByteLink is a URL shortening service with a React frontend and an ASP.NET Core backend. It provides public short-link redirection, authenticated URL management, click statistics, user accounts, email verification, password recovery, and background processing.

The backend is organized as a modular monolith, with separate Identity, Notifications, and URL Shortener modules sharing a small application kernel.

## Features

### URL Shortening

- Create short URLs from HTTP/HTTPS URLs.
- Normalize URLs before storing them.
- Generate compact short codes.
- Store shortened URLs in PostgreSQL.
- Cache frequently accessed data with Valkey/Redis-compatible caching.
- Redirect publicly from a short code.
- Track URL access counts and click statistics.
- View authenticated URL history with cursor-based pagination and search.
- Soft-delete, restore, and permanently purge short URLs.
- Automatically clean up soft-deleted URLs after the configured retention period.

### Identity & Authentication

- User registration and login.
- JWT access tokens.
- Refresh-token rotation.
- Device-aware refresh tokens.
- Email verification.
- Resend verification emails.
- Forgot/reset password flow.
- Authenticated `me` endpoint.
- Permission-based authorization support.
- Password and token hashing using the project's secure hashing services.

### Notifications

- Email verification messages.
- Password-reset emails.
- Integration-event-driven notification handling.
- Idempotent inbox processing to avoid processing the same integration event more than once.

### Operational Features

- Health checks.
- OpenAPI documentation with Scalar during development.
- Structured logging with Serilog and Seq.
- Hangfire for background jobs using PostgreSQL storage.
- Distributed caching with FusionCache and a Valkey/Redis backplane.
- Application resilience policies with retry/circuit-breaker support.
- Transactional integration events using ModularOutbox.
- Distributed rate limiting.
- Problem Details based exception handling.

## Architecture

ByteLink follows a modular-monolith architecture:

```text
┌─────────────────────────────────────────────────────┐
│                    React Frontend                   │
│      React + TypeScript + Vite + TanStack Router   │
└──────────────────────────┬──────────────────────────┘
                           │ HTTP/JSON
                           ▼
┌─────────────────────────────────────────────────────┐
│                ASP.NET Core API Host                │
│                                                     │
│  ┌──────────────┐  ┌────────────────┐  ┌─────────┐ │
│  │   Identity   │  │  URL Shortener │  │Notifica.│ │
│  │    Module    │  │     Module     │  │ Module  │ │
│  └──────────────┘  └────────────────┘  └─────────┘ │
│                                                     │
│              Shared Kernel / Infrastructure         │
└───────────┬──────────────┬──────────────┬──────────┘
            │              │              │
            ▼              ▼              ▼
       PostgreSQL       Valkey/Redis     SMTP
            │
            ├───────────────┐
            ▼               ▼
        Hangfire        ModularOutbox
```

The solution keeps module-specific domain models, features, persistence, and services inside each module while the host composes them together.

## Technology Stack

### Backend

- .NET 10
- ASP.NET Core
- Entity Framework Core
- PostgreSQL / Npgsql
- FluentValidation
- JWT Bearer Authentication
- Hangfire + Hangfire.PostgreSql
- ModularOutbox
- Microsoft.Extensions.Resilience / Polly
- Serilog + Seq
- Scalar / OpenAPI
- FusionCache
- StackExchange.Redis

### Frontend

- React 19
- TypeScript
- Vite
- TanStack Router
- TanStack Query
- Zustand
- Axios
- Tailwind CSS
- shadcn/ui
- Zod
- Biome / Ultracite
- pnpm

### Infrastructure

- Docker / Docker Compose
- PostgreSQL
- Valkey
- Seq
- Mailpit for local email testing
- pgAdmin for local database administration
- GitHub Actions
- GitHub Container Registry (GHCR)

## Repository Structure

```text
.
├── .github/
│   └── workflows/
│       ├── ci.yml
│       └── docker.yml
├── docker/
│   ├── backend/
│   │   └── Dockerfile
│   ├── frontend/
│   │   ├── Dockerfile
│   │   └── nginx.conf
│   ├── migrator/
│   │   └── Dockerfile
│   └── production/
│       └── compose.yml
├── docs/
│   ├── api/
│   │   └── ByteLink/
│   ├── byte_link_erd.drawio
│   └── PRD.md
├── src/
│   ├── backend/
│   │   ├── Host/
│   │   │   └── ByteLink.Api/
│   │   ├── Migrations/
│   │   ├── Modules/
│   │   │   ├── Identity/
│   │   │   ├── Notifications/
│   │   │   └── UrlShortener/
│   │   └── Shared/
│   └── client/
│       └── app/
├── docker-compose.dev.yml
├── run-migrations.sh
├── ByteLink.slnx
├── Directory.Build.props
└── Directory.Packages.props
```

## API Overview

The backend exposes versioned API endpoints under `/api/v1`.

### Identity

| Method | Endpoint | Description |
|---|---|---|
| `POST` | `/api/v1/identity/register` | Register a new user |
| `POST` | `/api/v1/identity/login` | Authenticate a user |
| `POST` | `/api/v1/identity/logout` | Logout / revoke session state |
| `POST` | `/api/v1/identity/refresh-token` | Rotate access and refresh tokens |
| `POST` | `/api/v1/identity/verify-email` | Verify an email address |
| `POST` | `/api/v1/identity/resend-verification` | Resend verification email |
| `POST` | `/api/v1/identity/forget-password` | Start password recovery |
| `POST` | `/api/v1/identity/reset-password` | Set a new password |
| `GET` | `/api/v1/identity/me` | Get the authenticated user's data |

### URL Shortener

| Method | Endpoint | Description |
|---|---|---|
| `POST` | `/api/v1/urls` | Create a short URL |
| `GET` | `/api/v1/urls` | Get authenticated URL history |
| `GET` | `/api/v1/urls/{shortCode}/stats` | Get click statistics |
| `POST` | `/api/v1/urls/{id}/restore` | Restore a soft-deleted URL |
| `DELETE` | `/api/v1/urls/{id}/purge` | Permanently delete a URL |
| `GET` | `/{shortCode}` | Publicly redirect to the original URL |

The repository also contains a Bruno/OpenCollection API collection under `docs/api/ByteLink` for exercising the endpoints during development.

## URL Shortening Flow

A typical URL creation flow is:

```text
Client
  │
  │ POST /api/v1/urls
  ▼
Validate URL
  │
  ▼
Normalize URL
  │
  ▼
Generate short code
  │
  ├──► PostgreSQL
  │
  └──► Cache
  │
  ▼
Return short URL
```

Public redirection is optimized for cache-first lookup:

```text
GET /{shortCode}
       │
       ▼
   Cache lookup
    │        │
   hit      miss
    │        │
    │        ▼
    │    PostgreSQL
    │        │
    │        ▼
    │      Cache
    │        │
    └────┬───┘
         ▼
       Redirect
```

## Local Development

### Prerequisites

Install:

- [.NET 10 SDK](https://dotnet.microsoft.com/)
- [Node.js 24](https://nodejs.org/)
- [pnpm](https://pnpm.io/)
- [Docker](https://www.docker.com/)
- Docker Compose

### 1. Clone the repository

```bash
git clone <repository-url>
cd ByteLink
```

### 2. Configure environment variables

Copy the example environment file:

```bash
cp .env.example .env
```

Fill in the required database, authentication, email, caching, logging, and application settings for your environment.

Do not commit real secrets to the repository.

### 3. Start development infrastructure

The development Compose file provisions PostgreSQL, Valkey, Seq, Mailpit, and pgAdmin:

```bash
docker compose -f docker-compose.dev.yml up -d
```

Useful local services include:

| Service | Address |
|---|---|
| PostgreSQL | `localhost:5432` |
| Valkey | `localhost:6379` |
| Seq | `http://localhost:8081` |
| Mailpit UI | `http://localhost:8025` |
| pgAdmin | `http://localhost:5050` |

### 4. Run database migrations

The repository contains a migration runner project:

```bash
./run-migrations.sh
```

The script rebuilds the migration project and runs the migration executable.

### 5. Run the backend

```bash
dotnet run --project src/backend/Host/ByteLink.Api/ByteLink.Api.csproj
```

The development launch settings expose the API on:

- `http://localhost:5000`
- `https://localhost:5001`

### 6. Run the frontend

```bash
cd src/client/app
pnpm install
pnpm dev
```

The frontend is a Vite application and can be built with:

```bash
pnpm build
```

Code quality checks:

```bash
pnpm check
```

Automatic formatting/fixes:

```bash
pnpm fix
```

## API Documentation

In the development environment, the API exposes OpenAPI documentation and a Scalar API reference.

After starting the backend, open the Scalar UI through the development API reference route configured by the application.

A ready-to-use Bruno/OpenCollection collection is also available under:

```text
docs/api/ByteLink/
```

The development environment in the collection uses:

```text
http://localhost:5000/api/v1
```

## Testing

The GitHub Actions CI pipeline restores, builds, and tests the .NET solution and installs the frontend dependencies for the React application.

Backend tests can be run locally with:

```bash
dotnet test ByteLink.slnx
```

For a release-style build:

```bash
dotnet build ByteLink.slnx -c Release
```

## Docker

The project provides separate container images for:

- Backend API
- Frontend
- Database migration runner

### Build locally

```bash
docker build -f docker/backend/Dockerfile -t bytelink-backend .
docker build -f docker/frontend/Dockerfile -t bytelink-frontend .
docker build -f docker/migrator/Dockerfile -t bytelink-migrator .
```

### Production Compose

The production stack is defined in:

```text
docker/production/compose.yml
```

It includes PostgreSQL, Valkey, Seq, the migration runner, the backend, and the frontend on an internal Docker network.

The backend waits for PostgreSQL and Valkey health checks and for the migration container to complete successfully before starting. The frontend waits for the backend health check.

## CI/CD

### Continuous Integration

Pull requests targeting `main` or `develop` run GitHub Actions checks for the backend and frontend.

Backend CI:

```text
dotnet restore
        ↓
dotnet build
        ↓
dotnet test
```

Frontend CI installs the pinned pnpm toolchain and dependencies using the lockfile.

### Container Publishing

Pushes to `main` trigger the Docker workflow. It builds and publishes:

```text
backend
frontend
migrator
```

Images are pushed to GitHub Container Registry with both `latest` and commit-short-SHA tags.

## Background Jobs & Messaging

ByteLink uses Hangfire with PostgreSQL storage for background jobs, including maintenance work such as purging old soft-deleted short URLs.

Cross-module integration events use ModularOutbox. Outbox delivery and cleanup services are enabled, with integration-event handlers discovered from the application modules.

This is used by the Identity and Notifications modules for operations such as user registration, verification emails, and password-reset emails.

## Caching & Resilience

Caching is implemented with FusionCache and a Valkey/Redis backplane. The application also persists ASP.NET Core Data Protection keys in the shared cache.

The application registers resilience pipelines for retry and circuit-breaker behavior around supported operations.

## Rate Limiting

The API includes distributed rate limiting middleware. The documented product requirements include separate policies for URL creation and public redirection traffic.

## Security Notes

- Authentication uses JWT Bearer tokens.
- Access tokens can be read from the `X-Access-Token` cookie by the authentication handler.
- Refresh tokens are stored as hashes and associated with device information.
- Passwords and recovery tokens are hashed before persistence.
- The frontend should never contain production secrets.
- Production infrastructure should be deployed with secure environment variables and appropriate network restrictions.

## Database

PostgreSQL is the primary persistent store. Entity Framework Core is used by the modules, with PostgreSQL naming conventions and Npgsql integration.

The repository also includes SQL migration scripts under:

```text
src/backend/Migrations/Scripts/
```

The URL shortener stores URL data and click information, while the identity module stores users, roles, refresh tokens, verification tokens, and password-reset tokens.

## Design Principles

The project is structured around several principles:

- Modular monolith instead of a distributed microservice deployment.
- Feature-oriented organization inside modules.
- Explicit command/query abstractions.
- Validation through FluentValidation.
- Result-based application responses.
- Decorators for concerns such as validation, logging, and caching.
- Transactional integration events using an outbox.
- Cache-first handling for read-heavy URL redirection.
- Background processing for non-critical asynchronous work.

## Project Status

ByteLink is an actively developed project. Some frontend routes and UI areas are still under construction, while the backend already contains the primary Identity and URL Shortener feature sets.

## License

MIT.
