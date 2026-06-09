<div align="center">

# Workout Management

**A full-stack .NET workout tracker built sprint-by-sprint — from console app to secured Web API**

[![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-9.0-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![EF Core](https://img.shields.io/badge/Entity%20Framework%20Core-9.0-512BD4?logo=dotnet&logoColor=white)](https://docs.microsoft.com/en-us/ef/core/)
[![SQLite](https://img.shields.io/badge/SQLite-3-003B57?logo=sqlite&logoColor=white)](https://www.sqlite.org/)
[![xUnit](https://img.shields.io/badge/xUnit-tested-green?logo=xunit&logoColor=white)](https://xunit.net/)
[![GitLab CI](https://img.shields.io/badge/GitLab%20CI-passing-FC6D26?logo=gitlab&logoColor=white)](https://gitlab.com/)

*School project — Karel de Grote Hogeschool, Programmeren 2 .NET, ISB204 (2025–2026)*

</div>

---

## What is this project?

Workout Management is a **full-stack fitness tracker** built incrementally over 8 sprints as part of the .NET Fundamentals course. Each sprint adds a new architectural layer or feature — starting with a simple C# console app and ending with a secured REST API backed by a tested, CI-driven codebase.

Trainers manage workouts, workouts consist of ordered exercises, and users are authenticated with role-based access control.

---

## Features

- **Workout CRUD** — create, view, and filter workouts and exercises via MVC views
- **Ordered exercises** — many-to-many relationship between workouts and exercises with an `Order` field
- **REST API** — endpoints for trainers, workouts, and workout-exercise relationships
- **JavaScript UI** — trainer list loaded dynamically without page refresh
- **Live monitoring** — real-time HTTP request and EF Core query inspector at `/live-monitoring`
- **Authentication** — ASP.NET Core Identity with `user` and `admin` roles
- **Authorization** — only the workout owner or an admin can modify a workout
- **Unit tests** — business logic tested with Moq
- **Integration tests** — MVC and API endpoints tested end-to-end with auth flows
- **CI pipeline** — automated build, test, and code coverage reporting on every push

---

## Tech Stack

| Layer | Technology |
|-------|-----------|
| **Frontend** | ASP.NET Core MVC, Razor Views, Bootstrap, JavaScript |
| **Backend** | ASP.NET Core 9, C# |
| **Database** | SQLite |
| **ORM** | Entity Framework Core 9 |
| **Auth** | ASP.NET Core Identity |
| **Testing** | xUnit, Moq, coverlet |
| **CI** | GitLab CI (build + test + coverage report) |

---

## Architecture

The solution follows a strict **N-layer architecture**:

```
WorkoutManagement.sln
├── Domain/               # Entities: Workout, Exercise, Trainer, WorkoutExercise
├── DAL/                  # IRepository, EF DbContext, EfRepository, DataSeeder
├── BL/                   # IManager, Manager (validation + business rules)
├── UI-CA/                # Console app (Sprint 1–2 presentation layer)
├── UI-MVC/               # ASP.NET Core MVC app
│   ├── Controllers/      # WorkoutController, ExerciseController, TrainerController
│   ├── Controllers/Api/  # TrainersController, WorkoutsController, WorkoutExercisesController
│   ├── Models/           # ViewModels for forms
│   ├── Views/            # Strongly typed Razor views
│   └── wwwroot/          # Static assets + JavaScript
└── WorkoutManagement.Tests/
    ├── UnitTests/        # ManagerTests, WorkoutControllerTests (Moq)
    └── IntegrationTests/ # ApiIntegrationTests, MvcIntegrationTests (with auth)
```

### Domain Model

```mermaid
classDiagram
    class Workout {
        +int Id
        +string Name
        +string Description
        +double Duration
        +WorkoutType WorkoutType
    }
    class Exercise {
        +int Id
        +string Name
        +int Sets
        +int Repetitions
        +int? DifficultyLevel
        +WorkoutType WorkoutType
    }
    class WorkoutExercise {
        +int WorkoutId
        +int ExerciseId
        +int Order
    }
    class Trainer {
        +int Id
        +string Name
        +string Email
        +DateTime BirthDate
        +int ExperienceYears
        +double Rating
    }

    Workout "1" -- "*" WorkoutExercise
    Exercise "1" -- "*" WorkoutExercise
    Trainer "1" -- "*" Workout
```

---

## API Endpoints

| Method | Endpoint | Auth required | Description |
|--------|----------|---------------|-------------|
| `GET` | `/api/trainers` | No | List all trainers |
| `POST` | `/api/trainers` | Yes (logged in) | Create a trainer |
| `GET` | `/api/workouts` | No | List all workouts |
| `POST` | `/api/workoutexercises` | Yes (owner/admin) | Add exercise to workout |

### Example: POST /api/trainers

```http
POST /api/trainers
Content-Type: application/json
Cookie: .AspNetCore.Identity.Application=...

{
  "name": "Jay Cutler",
  "email": "jay@bodybuilding.com",
  "birthDate": "1973-08-03",
  "experienceYears": 30,
  "rating": 4.7
}
```

```http
HTTP/1.1 201 Created
```

---

## Authentication

The app seeds the following test accounts automatically:

| Email | Password | Role |
|-------|----------|------|
| `user1@demo.com` | `User123!` | user |
| `user2@demo.com` | `User123!` | user |
| `user3@demo.com` | `User123!` | user |
| `admin1@demo.com` | `Admin123!` | admin |
| `admin2@demo.com` | `Admin123!` | admin |

New registrations get the `user` role automatically.

---

## Running Locally

**Prerequisites:** .NET 9 SDK

```bash
# 1. Clone the repo
git clone https://github.com/AltunbayYusuf/WorkoutManagement.git
cd WorkoutManagement

# 2. Run the MVC app
cd UI-MVC
dotnet run
```

The app runs at `https://localhost:5259` (or whatever port is configured in `launchSettings.json`).

The SQLite database is created automatically on first run and seeded with sample data.

---

## Tests & Coverage

```bash
dotnet test
```

Test classes:

| Class | Type | Description |
|-------|------|-------------|
| `ManagerTests` | Unit | Business logic verified with Moq |
| `WorkoutControllerTests` | Unit | MVC controller behavior |
| `ApiIntegrationTests` | Integration | REST API with full auth flows (anonymous → 401, logged in → 201) |
| `MvcIntegrationTests` | Integration | MVC views and form submissions |
| `ManagerIntegrationTests` | Integration | Manager against real EF Core + SQLite |

![Code coverage](coverage_screenshot.png)

---

## Sprint Overview

| Sprint | Topic |
|--------|-------|
| 1 | Console app — domain model, entities, seed data, console menu |
| 2 | N-layer architecture — Manager, Repository, DataAnnotations validation |
| 3 | EF Core + SQLite — DbContext, EnsureCreated, LINQ filtering in DB |
| 4 | Many-to-many — `WorkoutExercise` junction table, Fluent API, eager loading |
| 5 | ASP.NET Core MVC — CRUD views, ViewModels, server-side validation |
| 6 | Web API + JavaScript — REST endpoints, dynamic rendering, live monitoring |
| 7 | Identity + Authorization — roles, cookie auth, owner/admin guard |
| 8 | Tests + CI — unit tests, integration tests, GitLab pipeline, code coverage |

---

## School Context

This project was built as the **Programmeren 2 .NET** course project at [Karel de Grote Hogeschool](https://www.kdg.be/) (Antwerp, Belgium).

**Student:** Yusuf Altunbay · 0174551-48 · INF204 · 2025–2026

---

<div align="center">

Made with ASP.NET Core 9 · SQLite · Entity Framework Core

</div>
