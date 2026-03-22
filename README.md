# Workout Management

## Project .NET Framework

* Naam: Yusuf  
* Studentennummer: 0174551-48  
* Academiejaar: 2025 – 2026  
* Klasgroep: INF204  
* Onderwerp: Exercise *–* Workout (met volgorde) en Workout 1–* Trainer  

---

## Sprint 1

In sprint 1 werd een consoleapplicatie ontwikkeld met een domeinmodel
bestaande uit meerdere entiteiten en relaties.

### Entiteiten
- Workout
- Exercise
- Trainer

### Relaties
- Veel-op-veel relatie tussen Workout en Exercise
- Eén-op-veel relatie tussen Trainer en Workout

Elke entiteit bevat meerdere properties van verschillende types
(string, int, double, enum en nullable property) en een `ToString()`-methode.
De gebruiker kan gegevens raadplegen via een consolemenu.
De consoleapplicatie bevat seed data met meerdere workouts, exercises en trainers.
Via het menu kan de gebruiker:
- Alle workouts opvragen
- Workouts filteren op naam (verplicht) en duur (optioneel)
- Alle exercises opvragen
- Exercises filteren op meerdere criteria


### UML-diagram

```mermaid
classDiagram
    class Workout {
        +string Name
        +string Description
        +double Duration
        +WorkoutType WorkoutType
    }

    class Exercise {
        +string Name
        +int Sets
        +int Repetitions
        +int? DifficultyLevel
        +WorkoutType WorkoutType
    }

    class Trainer {
        +string Name
        +string Email
        +DateTime BirthDate
        +int ExperienceYears
        +double Rating
    }

    Workout "*" -- "*" Exercise : consists of
    Trainer "1" -- "*" Workout : guides

```

---

## Sprint 2 – N-Layer Architectuur & Validatie

In sprint 2 werd de consoleapplicatie herwerkt volgens de N-layer architectuur.

### Architectuur

De solution werd opgesplitst in volgende lagen:
- **UI-CA**: Console applicatie (presentation layer)
- **BL**: Business logic via Manager-klasse
- **DAL**: Data access via Repository
- **Domain**: Domeinmodel en validatie

### Repositories & Managers

- `IRepository` en `InMemoryRepository` geïmplementeerd
- `IManager` en `Manager` klasse toegevoegd
- UI-CA communiceert enkel met de Manager (geen directe data access)

### Validatie

- Validatie via DataAnnotations
- Minstens 5 validatie-attributen gebruikt
- Custom validatie geïmplementeerd via `IValidatableObject`
- Validatie gebeurt in de Manager vóór data wordt toegevoegd

### Console-uitbreiding

- Toevoegen van nieuwe workouts
- Toevoegen van nieuwe exercises
- Validatiefouten worden opgevangen en opnieuw bevraagd


## Sprint 3 – Entity Framework Core (deel 1)

In sprint 3 werd Entity Framework Core geïntroduceerd met SQLite als databank.

### Functionaliteit
- Gebruik van `DbContext` en `DbSet`
- Database creatie via `EnsureCreated`
- Data seeding via `DataSeeder`
- EF Repository als vervanging van de InMemoryRepository
- Filtering gebeurt in de databank via LINQ

### Voorbeeld SQL-statements (Debug Output)

#### Beide zoekcriteria ingevuld
```sql
SELECT "w"."Id", "w"."Name", "w"."Description", "w"."Duration", "w"."WorkoutType"
FROM "Workouts" AS "w"
WHERE instr("w"."Name", @__name_0) > 0
  AND "w"."Duration" = @__duration_1
````

#### Enkel zoeken op naam

```sql
SELECT "w"."Id", "w"."Name", "w"."Description", "w"."Duration", "w"."WorkoutType"
FROM "Workouts" AS "w"
WHERE instr("w"."Name", @__name_0) > 0
```

#### Enkel zoeken op duur

```sql
SELECT "w"."Id", "w"."Name", "w"."Description", "w"."Duration", "w"."WorkoutType"
FROM "Workouts" AS "w"
WHERE "w"."Duration" = @__duration_0
```

#### Beide zoekcriteria leeg

```sql
SELECT "w"."Id", "w"."Name", "w"."Description", "w"."Duration", "w"."WorkoutType"
FROM "Workouts" AS "w"
```

---

## Sprint 4 – Entity Framework Core (deel 2)

In sprint 4 werd de veel-op-veel relatie verder uitgewerkt volgens scenario 2
via een tussenentiteit zonder eigen Id.
De relaties tussen entiteiten werden expliciet gedefinieerd via de Fluent API
in `OnModelCreating`. Eager loading wordt gebruikt om gerelateerde data
op te halen via Entity Framework Core.

### Veel-op-veel relatie

* Tussen Workout en Exercise
* Tussenentiteit: `WorkoutExercise`
* Extra attribuut: `Order`
* Composite key: (`WorkoutId`, `ExerciseId`)

### UML-diagram

```mermaid
classDiagram
    class Workout {
        +string Name
        +string Description
        +double Duration
        +WorkoutType WorkoutType
        +int Id
    }

    class Exercise {
        +string Name
        +int Sets
        +int Repetitions
        +int? DifficultyLevel
        +WorkoutType WorkoutType
        +int Id
    }

    class WorkoutExercise {
        +int Order
        +WorkoutId
        +ExerciseId
    }

    class Trainer {
        +string Name
        +string Email
        +DateTime BirthDate
        +int ExperienceYears
        +double Rating
        +int Id
    }

    Workout "1" -- "*" WorkoutExercise
    Exercise "1" -- "*" WorkoutExercise
    Trainer "1" -- "*" Workout
```

---

## Sprint 5 – ASP.NET Core MVC

In sprint 5 werd een ASP.NET Core MVC webapplicatie ontwikkeld
met **Workout als hoofdentiteit**.

### Functionaliteit

* Overzicht van alle workouts (Index)
* Detailpagina per workout met bijhorende oefeningen
* Detailpagina per oefening
* Toevoegen van nieuwe workouts via formulier
* Server-side validatie

### Technisch

### UI-vereisten

- Aangepaste titelbalk: *Workout Management*
- Navigatiemenu verwijst naar Workout Index
- Details-links op Index-pagina
- Enum-waarden worden als tekst weergegeven
- Nullable velden tonen een vervangtekst
- Footer bevat de naam van de student

* ASP.NET Core MVC
* Strongly typed views
* ViewModels voor formulieren
* Dependency Injection
* Entity Framework Core met SQLite
* Eager loading van gerelateerde data


---

## Sprint 6 – Web API, JavaScript & Live Monitoring

In sprint 6 werd de webapplicatie uitgebreid met een Web API en
client-side JavaScript. Hierbij werd de focus gelegd op het ophalen
en aanpassen van data zonder volledige page reload.

---

### Derde entiteit: Trainer

De entiteit **Trainer** werd gebruikt als derde entiteit voor deze sprint.
Trainers worden opgehaald via een Web API en weergegeven in de UI
aan de hand van JavaScript.

* MVC-pagina zonder businesslogica
* Data-ophaling via REST API
* Dynamische rendering via JavaScript
* Geen page refresh bij laden van data

---

### Web API

Voor sprint 6 werden meerdere API-controllers toegevoegd:

* `/api/trainers`
* `/api/workouts`
* `/api/workoutexercises`

JavaScript wordt gebruikt om trainers dynamisch op te halen en om
de veel-op-veel relatie tussen workouts en exercises te beheren via
de REST API.

#### Voorbeeld API request

```http
POST /api/trainers
Content-Type: application/json

{
  "name": "Jay Cutler",
  "email": "jay@bodybuilding.com",
  "birthDate": "1973-08-03",
  "experienceYears": 30,
  "rating": 4.7
}

### Response

HTTP/1.1 201 Created
```

### Veel-op-veel relatie

De veel-op-veel relatie tussen Workout en Exercise wordt beheerd via een REST API.
De relatie wordt server-side verwerkt met Entity Framework Core.

Functionaliteit:

Overzicht van workouts waarin een exercise voorkomt

Toevoegen van een exercise aan een workout

Gebruik van tussentabel WorkoutExercise

Dynamische update zonder page reload

### Enum-weergave

Enum-waarden (zoals WorkoutType) worden via de API als integers
doorgestuurd en client-side in JavaScript correct omgezet naar
leesbare tekst (bv. Push, Pull, Legs, Shoulders).

### Live Monitoring

Voor het monitoren van HTTP-verkeer en database-communicatie werd
het NuGet package KdGTI.AspNetCore.LiveMonitoring toegevoegd.

Live monitoring via /live-monitoring

Overzicht van HTTP-requests

Inzicht in Entity Framework Core database queries

Dit maakt het mogelijk om de communicatie tussen webapplicatie
en databank live te volgen tijdens het gebruik van de applicatie.

## Sprint 6 – Web API & JavaScript

### GET all trainers
Request:
GET /api/trainers

Response:
```json
[
  {
    "id": 1,
    "name": "John Doe",
    "email": "john@fit.com",
    "birthDate": "1985-03-12T00:00:00",
    "experienceYears": 10,
    "rating": 4.5,
    "phoneNumber": null,
    "workouts": []
  },
  {
    "id": 2,
    "name": "Sarah Fit",
    "email": "sarah@fit.com",
    "birthDate": "1990-07-05T00:00:00",
    "experienceYears": 7,
    "rating": 4.2,
    "phoneNumber": null,
    "workouts": []
  },
  {
    "id": 3,
    "name": "Mike Strong",
    "email": "mike@fit.com",
    "birthDate": "1982-11-20T00:00:00",
    "experienceYears": 15,
    "rating": 4.8,
    "phoneNumber": null,
    "workouts": []
  },
  {
    "id": 4,
    "name": "Emma Power",
    "email": "emma@fit.com",
    "birthDate": "1995-01-08T00:00:00",
    "experienceYears": 4,
    "rating": 3.9,
    "phoneNumber": null,
    "workouts": []
  },
  {
    "id": 5,
    "name": "Liam Coach",
    "email": "liam@fit.com",
    "birthDate": "1988-06-30T00:00:00",
    "experienceYears": 9,
    "rating": 4.1,
    "phoneNumber": null,
    "workouts": []
  }
]
```

### POST new trainer

Request:
POST /api/trainers
Content-Type: application/json

{
  "name": "Test Trainer",
  "email": "test.trainer@mail.com",
  "birthDate": "1992-05-10",
  "experienceYears": 5,
  "rating": 4.3
}

Response:
```json
{
  "id": 6,
  "name": "Test Trainer",
  "email": "test.trainer@mail.com",
  "birthDate": "1992-05-10T00:00:00",
  "experienceYears": 5,
  "rating": 4.3,
  "phoneNumber": null,
  "workouts": []
}
```

---

## Sprint 7 – Authentication & API Security

In sprint 7 werd **ASP.NET Core Identity** toegevoegd aan de applicatie.
Gebruikers kunnen inloggen en krijgen een rol (*user* of *admin*).
Bepaalde acties zijn enkel toegestaan voor ingelogde gebruikers of admins.

### Gebruikers

De applicatie seedt automatisch volgende testgebruikers:

| Email | Wachtwoord | Rol |
|---|---|---|
| user1@demo.com | User123! | user |
| user2@demo.com | User123! | user |
| user3@demo.com | User123! | user |
| admin1@demo.com | Admin123! | admin |
| admin2@demo.com | Admin123! | admin |

Nieuwe registraties krijgen automatisch de rol **user**.

### API Request 1 – Anoniem (niet aangemeld) → moet falen
```http
POST http://localhost:5259/api/trainers
Content-Type: application/json

{
  "name": "Test Trainer",
  "email": "test.trainer@mail.com",
  "birthDate": "1992-05-10",
  "experienceYears": 5,
  "rating": 4.3,
  "phoneNumber": "0471 23 45 67"
}
```

Response:
```
HTTP/1.1 401 Unauthorized
```

### API Request 2 – Aangemeld (cookie) → moet lukken
```http
POST http://localhost:5259/api/trainers
Content-Type: application/json
Cookie: .AspNetCore.Identity.Application=...

{
  "name": "Test Trainer",
  "email": "test.trainer@mail.com",
  "birthDate": "1992-05-10",
  "experienceYears": 5,
  "rating": 4.3,
  "phoneNumber": "0471 23 45 67"
}
```

Response:
```
HTTP/1.1 201 Created
Content-Type: application/json

{
  "id": 6,
  "name": "Test Trainer",
  "email": "test.trainer@mail.com",
  "birthDate": "1992-05-10T00:00:00",
  "experienceYears": 5,
  "rating": 4.3,
  "phoneNumber": "0471 23 45 67"
}
```

---
## Sprint 8 — Unit Tests, Integration Tests & CI Pipeline

### Testcommando
```shell
dotnet test
```

### Code coverage

![Code coverage](coverage_screenshot.png)

### Testklassen

**Unit tests met verificatie (Moq):**
`WorkoutManagement.Tests.UnitTests.ManagerTests`

**Integratietests met autorisatie:**
`WorkoutManagement.Tests.IntegrationTests.ApiIntegrationTests`

### GitLab pipeline

* [Bekijk hier het 'Tests' tabblad van de geslaagde pipeline](https://gitlab.com/kdg-ti/programmeren-2-dotnet/25-26/isb204/projects/yusuf.altunbay/-/pipelines/2384844313/test_report)
* [Download hier het Code Coverage HTML rapport](https://gitlab.com/kdg-ti/programmeren-2-dotnet/25-26/isb204/projects/yusuf.altunbay/-/jobs/13493434070/artifacts/browse/TestResults/CoverageReport)