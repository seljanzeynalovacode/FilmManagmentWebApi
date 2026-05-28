# 🎬 Film System API

A professional, high-performance, and lightweight ASP.NET Core Web API built using modern software design principles. This project manages a database of movies, directors, actors, and reviews, showcasing clean architecture patterns, explicit Dependency Injection (DI), custom object-to-object mapping, and efficient data handling.

---

## 🚀 Key Architectural Highlights

* **Custom Mapping Engine:** Bypassed traditional reflection-heavy mapping libraries (like AutoMapper) in favor of **statically-typed manual mappers**. This provides compile-time safety, easier debugging, and optimal memory allocation.
* **Optimal Memory Streaming (`IEnumerable`):** Leverages `IEnumerable<T>` for data retrieval streams across the Service and Controller layers, minimizing unnecessary RAM utilization and avoiding ahead-of-time allocations typical of large concrete lists.
* **Loose Coupling:** Strict adherence to the Dependency Inversion Principle using an interface-driven design pattern (`Repository -> Service -> Controller`).

---

## 🛠️ Tech Stack & Dependencies

* **.NET 8.0 / 9.0** (C#)
* **ASP.NET Core Web API**
* **Entity Framework Core**
* **SQL Server** (Relational Database)
* **Swagger / OpenAPI** (API Documentation & Testing)

---

## 📂 Project Structure

```text
FilmRejissorProject/
│
├── 📁 Controllers/          # API endpoints exposing resources via JSON
├── 📁 Services/             # Core business logic processing
│   └── 📁 Interfaces/       # Loose-coupling abstractions for Services
├── 📁 Repositories/         # Database communication layer (Entity Framework)
│   └── 📁 Interfaces/       # Loose-coupling abstractions for Repositories
├── 📁 Mappers/              # Custom compiled object-to-object mapping engine
│   └── 📁 Interfaces/       # Abstractions for explicit mapper registrations
├── 📁 Dtos/                 # Data Transfer Objects for decoupled requests/responses
├── 📁 Models/               # Concrete database entities
└── 📁 Data/                 # DbContext and database migration configurations

```
## Repository Pattern
Abstracts all database access through interfaces, keeping the data layer completely swappable and testable without touching business logic.
## Service Layer
Encapsulates business rules and orchestrates calls between repositories and mappers, shielding controllers from implementation details.
## DTO Pattern
All data crossing the API boundary travels as lightweight Data Transfer Objects — request DTOs for incoming data and response DTOs for outgoing data — preventing over-posting and over-fetching.
## Custom Mapper
Each entity has a dedicated mapper class implementing a shared IMapper<TSource, TDestination> interface. Mapping is explicit, traceable, and zero-overhead at runtime.
## Dependency Injection Configuration
All services, repositories, and mappers are registered in Program.cs using ASP.NET Core's built-in DI container:
```csharp
// Repositories
builder.Services.AddScoped<IFilmRepository,     FilmRepository>();
builder.Services.AddScoped<IDirectorRepository, DirectorRepository>();
builder.Services.AddScoped<IActorRepository,    ActorRepository>();
builder.Services.AddScoped<IReviewRepository,   ReviewRepository>();

// Services
builder.Services.AddScoped<IFilmService,     FilmService>();
builder.Services.AddScoped<IDirectorService, DirectorService>();
builder.Services.AddScoped<IActorService,    ActorService>();
builder.Services.AddScoped<IReviewService,   ReviewService>();

// Mappers
builder.Services.AddSingleton<IMapper<Film,     FilmResponseDto>, FilmMapper>();
builder.Services.AddSingleton<IMapper<Director, DirectorResponseDto>, DirectorMapper>();
...
```
---
git clone: https://github.com/seljanzeynalovacode/FilmManagmentWebApi.git
