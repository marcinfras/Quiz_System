# QuizSystem

Minimalny projekt zaliczeniowy (na 3.0) — system quizów w C#.

## Projekty
- **QuizSystem.ConsoleApp** – CRUD + LINQ (admin)
- **QuizSystem.WpfApp** – desktopowy podgląd quizów
- **QuizSystem.WebApp** – rozwiązywanie quizów (Razor Pages) + komponent Blazor tylko do wyświetlania pytania
- **QuizSystem.Data** – EF Core (SQLite) + DbContext
- **QuizSystem.Core** – encje + interfejsy

## Baza danych
SQLite: plik `quiz.db` tworzy się lokalnie (nie commituj do git).

## Migracje (opcjonalnie)
W Package Manager Console ustaw:
- Default project: `QuizSystem.Data`
- Startup project: `QuizSystem.WebApp` (albo ConsoleApp)

Potem:
- `Add-Migration Init`
- `Update-Database`
