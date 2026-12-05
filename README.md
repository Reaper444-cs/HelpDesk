# HelpDesk API (MVP)

A backend REST API service for managing IT support tickets and users, built with **C# / ASP.NET Core**, **Entity Framework Core**, **PostgreSQL**, and **Docker**.

> **Status:** Work in Progress (MVP). Core domain model, PostgreSQL Docker setup, `HelpDeskDbContext`, and initial EF Core migrations are completed. Application layer, repositories, and API controllers are next in development.

---

## Tech Stack

* **Framework:** .NET 10 / ASP.NET Core
* **Database:** PostgreSQL
* **ORM:** Entity Framework Core (`Npgsql.EntityFrameworkCore.PostgreSQL`)
* **Containerization:** Docker & Docker Compose
* **Configuration:** `DotNetEnv` (`.env` environment variables)
* **Architecture:** Layered architecture inspired by Domain-Driven Design (`Domain`, `Application`, `Infrastructure`)

---

## Project Structure

```text
HelpDesk/
├── docker-compose.yml          # PostgreSQL container setup
└── HelpDesk.API/
    ├── Controllers/            # Planned REST API controllers
    ├── Domain/
    │   ├── Entities/           # Core entities (Ticket, User)
    │   ├── Enums/              # TicketPriority, UserRole
    │   └── Value Objects/      # Custom Value Objects (Email)
    ├── Infrastructure/
    │   ├── Data/               # HelpDeskDbContext (EF Core)
    │   └── Repository/         # Planned data access repositories
    ├── Migrations/             # EF Core database migrations
    └── Program.cs              # Application entry point & service configuration
```

---

## Getting Started

### Prerequisites
* [.NET 10 SDK](https://microsoft.com)
* [Docker & Docker Compose](https://docker.com)

### 1. Clone the repository
```bash
git clone https://github.com/Reaper444-cs/HelpDesk.git
cd HelpDesk
```

### 2. Configure Environment Variables
Create a `.env` file in the root directory to configure the PostgreSQL container and the .NET connection string (loaded via `DotNetEnv`):
```env
DB_NAME=helpdesk
DB_USER=postgres
DB_PASSWORD=your_password

ConnectionStrings__DBCon=Host=localhost;Port=5432;Database=helpdesk;Username=postgres;Password=your_password
```

### 3. Start PostgreSQL via Docker
```bash
docker-compose up -d
```

### 4. Apply Database Migrations
```bash
cd HelpDesk.API
dotnet ef database update
```

---

## Roadmap
- [x] Domain layer: `User` and `Ticket` entities, `TicketPriority` and `UserRole` enums, `Email` Value Object
- [x] PostgreSQL container setup with Docker Compose
- [x] EF Core `HelpDeskDbContext` and initial database migration
- [ ] Repository pattern implementation
- [ ] Application layer (services, DTOs, business logic)
- [ ] REST API Controllers for Tickets & Users (CRUD)
- [ ] OpenAPI / Swagger documentation
- [ ] Authentication & Role-based Authorization

