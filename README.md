# CleanArchDemo

A demo for an implementation of Clean Architecture using .NET 10.

---

## What Is This?

CleanArchDemo is a REST API that demonstrates **Clean Architecture** patterns in a real, runnable application—not just code snippets.
It has a very simple model of a Presentation persisted in memory.

---

## Quick Start

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)


---

## Project Structure

```
CleanArchDemo/
├── src/
│   ├── CleanArchDemo.Domain/           # Entities, Business Rules
│   ├── CleanArchDemo.Application/      # Interfaces, Services
│   ├── CleanArchDemo.Infrastructure/   # EF Core, Repositories
│   └── CleanArchDemo.API/              # MinimalAPI, Middleware, Startup
└── CleanArchDemo.sln
```

### Layer Responsibilities

| Layer | Depends On | Contains |
|-------|------------|----------|
| **Domain** | Nothing | Entities, Business Rules |
| **Application** | Domain | Interfaces, Services |
| **Infrastructure** | Domain, Application | EF Core, Repository implementations |
| **API** | Application, Infrastructure | MinimalAPI, DI setup, Middleware |

---

## API Endpoints

### Prompts

| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET` | `/api/presentations` | List presentations |
| `POST` | `/api/presentations` | Create a presentation |

---

## License

MIT License. See [LICENSE](LICENSE) for details.

---

## Acknowledgments

- [Clean Architecture](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html) by Robert C. Martin
