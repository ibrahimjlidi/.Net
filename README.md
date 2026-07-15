# 🗂️ TaskMasterPro API

A production-grade **Project & Task Management REST API** built with **.NET 8** and **Clean Architecture**.  
Designed to demonstrate professional software engineering practices — ideal for portfolios and technical interviews.

---

## 🏗️ Architecture

```
TaskMasterPro/
├── src/
│   ├── TaskMasterPro.Domain/          # Entities, Enums, Domain Interfaces
│   ├── TaskMasterPro.Application/     # CQRS (Commands/Queries), DTOs, Validators
│   ├── TaskMasterPro.Infrastructure/  # EF Core, SQLite, Repository implementations
│   └── TaskMasterPro.API/             # ASP.NET Core Web API, Controllers, Middleware
└── tests/
    └── TaskMasterPro.Tests/           # xUnit, Moq, FluentAssertions
```

### Design Patterns & Principles
| Pattern | Where Used |
|---|---|
| **Clean Architecture** | Layers with strict dependency rules |
| **CQRS** | Commands and Queries separated via MediatR |
| **Repository Pattern** | `IProjectRepository`, `ITaskRepository` |
| **Unit of Work** | `IUnitOfWork` wraps all repositories |
| **Domain-Driven Design** | Rich domain entities with private setters |
| **Result Pattern** | `Result<T>` for explicit success/failure |
| **SOLID Principles** | Applied throughout all layers |

---

## 🚀 Tech Stack

- **.NET 8** — Latest LTS
- **ASP.NET Core** — REST API
- **Entity Framework Core 8** — ORM
- **SQLite** — Embedded database (swap for SQL Server/PostgreSQL with one line)
- **MediatR 12** — CQRS mediator
- **FluentValidation 11** — Input validation
- **Swagger / OpenAPI** — API documentation
- **xUnit + Moq + FluentAssertions** — Testing

---

## ⚡ Getting Started

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

### Run locally
```bash
git clone <your-repo-url>
cd TaskMasterPro

# Restore packages
dotnet restore

# Run the API
cd src/TaskMasterPro.API
dotnet run
```

Open **http://localhost:5000/swagger** to explore the API.

### Run Tests
```bash
dotnet test
```

---

## 📡 API Endpoints

### Projects
| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/projects` | List all projects |
| GET | `/api/projects/{id}` | Get project with tasks |
| POST | `/api/projects` | Create a project |
| PUT | `/api/projects/{id}` | Update a project |
| DELETE | `/api/projects/{id}` | Delete a project |

### Tasks
| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/tasks/project/{projectId}` | Get tasks by project |
| GET | `/api/tasks/{id}` | Get task with comments |
| POST | `/api/tasks` | Create a task |
| PATCH | `/api/tasks/{id}/status` | Update task status |
| DELETE | `/api/tasks/{id}` | Delete a task |

---

## 🔍 Key Features

- ✅ **Rich Domain Model** — Entities enforce business rules (e.g. no empty names, overdue detection)
- ✅ **Global Exception Handling** — Middleware maps domain exceptions to HTTP status codes
- ✅ **FluentValidation** — Validators registered via DI, separate from handlers
- ✅ **Auto-migration** — Database migrates on startup in development
- ✅ **Completion tracking** — Projects calculate % complete from task statuses
- ✅ **Overdue detection** — Tasks know if they're past due
- ✅ **Unit Tests** — Domain logic and application handlers tested independently

---

## 🛠️ Extending the Project (Ideas for your portfolio)

- [ ] Add **JWT Authentication** with ASP.NET Core Identity
- [ ] Add **pagination** to list endpoints
- [ ] Add **SignalR** for real-time task updates
- [ ] Swap SQLite for **PostgreSQL** via Npgsql
- [ ] Add **Caching** with Redis or memory cache
- [ ] Add **Docker** support (`Dockerfile` + `docker-compose.yml`)
- [ ] Add **CI/CD** with GitHub Actions
- [ ] Add **integration tests** using `WebApplicationFactory`

---

## 👤 Author

Built as a portfolio project demonstrating **.NET Clean Architecture** skills.

