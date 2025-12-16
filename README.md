\# Workout Management



\## Project .NET Framework



\* Naam: Yusuf

\* Studentennummer: 0174551-48

\* Academiejaar: 2025 – 2026

\* Klasgroep: INF204

\* Onderwerp: Exercise \*–\* Workout (met volgorde) en Workout 1–\* Trainer



---



\## Sprint 1



In sprint 1 werd een consoleapplicatie ontwikkeld met een domeinmodel

bestaande uit meerdere entiteiten en relaties.



\### Entiteiten

\- Workout

\- Exercise

\- Trainer



\### Relaties

\- Veel-op-veel relatie tussen Workout en Exercise

\- Eén-op-veel relatie tussen Trainer en Workout



Elke entiteit bevat meerdere properties van verschillende types

(string, int, double, enum en nullable property) en een ToString()-methode.

De gebruiker kan gegevens raadplegen via een consolemenu.



---



\## Sprint 3 – Entity Framework Core (deel 1)



In sprint 3 werd Entity Framework Core geïntroduceerd met SQLite als databank.



\### Functionaliteit

\- Gebruik van DbContext en DbSet

\- Database creatie via EnsureCreated

\- Data seeding via DataSeeder

\- EF Repository als vervanging van de InMemoryRepository

\- Filtering gebeurt in de databank via LINQ



\### Voorbeeld SQL-statements (Debug Output)



Beide zoekcriteria ingevuld:

SELECT "w"."Id", "w"."Name", "w"."Description", "w"."Duration", "w"."WorkoutType"

FROM "Workouts" AS "w"

WHERE instr("w"."Name", @\_\_name\_0) > 0

&nbsp; AND "w"."Duration" = @\_\_duration\_1



Enkel zoeken op naam:

SELECT "w"."Id", "w"."Name", "w"."Description", "w"."Duration", "w"."WorkoutType"

FROM "Workouts" AS "w"

WHERE instr("w"."Name", @\_\_name\_0) > 0



Enkel zoeken op duur:

SELECT "w"."Id", "w"."Name", "w"."Description", "w"."Duration", "w"."WorkoutType"

FROM "Workouts" AS "w"

WHERE "w"."Duration" = @\_\_duration\_0



Beide zoekcriteria leeg:

SELECT "w"."Id", "w"."Name", "w"."Description", "w"."Duration", "w"."WorkoutType"

FROM "Workouts" AS "w"



---



\## Sprint 4 – Entity Framework Core (deel 2)



In sprint 4 werd de veel-op-veel relatie verder uitgewerkt volgens scenario 2

via een tussenentiteit zonder eigen Id.



Veel-op-veel relatie tussen Workout en Exercise

Tussenentiteit: WorkoutExercise

Extra attribuut: Order

Composite key: WorkoutId, ExerciseId



---



\## Sprint 5 – ASP.NET Core MVC



In sprint 5 werd een ASP.NET Core MVC webapplicatie ontwikkeld

met Workout als hoofdentiteit.



Functionaliteit:

\- Overzicht van alle workouts (Index)

\- Detailpagina per workout met bijhorende oefeningen

\- Detailpagina per oefening

\- Toevoegen van nieuwe workouts via formulier

\- Server-side validatie



Technisch:

\- ASP.NET Core MVC

\- Strongly typed views

\- ViewModels voor formulieren

\- Dependency Injection

\- Entity Framework Core met SQLite

\- Eager loading van gerelateerde data



