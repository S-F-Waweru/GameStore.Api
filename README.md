# GameStore.Api

A small REST API for managing a catalog of video games, built with ASP.NET Core Minimal APIs, Entity Framework Core, and SQLite. It's a learning project for .NET backend development.

## Tech stack

- .NET 11 / ASP.NET Core Minimal APIs
- Entity Framework Core 11 with SQLite
- Built-in request validation (`AddValidation`) using data annotations

## Getting started

### Prerequisites

- [.NET 11 SDK](https://dotnet.microsoft.com/download)

### Run the API

```bash
git clone https://github.com/S-F-Waweru/GameStore.Api.git
cd GameStore.Api
dotnet run
```

The API listens on `http://localhost:5216`. When it starts, it applies any pending EF Core migrations and creates `GameStore.db`. On the first run it also adds these genres: Fighting, RPG, Platformer, Racing, Sports, Open World.

To change where the database is stored, edit the `GameStore` connection string in `appsettings.json`.

## Endpoints

### Games

| Method | Route         | Description              | Success response |
|--------|---------------|--------------------------|------------------|
| GET    | `/games`      | List all games           | `200 OK`         |
| GET    | `/games/{id}` | Get a single game        | `200 OK` / `404` |
| POST   | `/games`      | Create a game            | `201 Created`    |
| PUT    | `/games/{id}` | Update an existing game  | `204 No Content` / `404` |
| DELETE | `/games/{id}` | Delete a game            | `204 No Content` / `404` |

### Genres

| Method | Route     | Description     | Success response |
|--------|-----------|-----------------|------------------|
| GET    | `/genres` | List all genres | `200 OK`         |

### Example: create a game

```http
POST http://localhost:5216/games
Content-Type: application/json

{
  "name": "GTA 6",
  "genreId": 6,
  "price": 79.99,
  "releaseDate": "2026-11-19"
}
```

Validation rules:

- `name` is required, with at most 50 characters.
- `genreId` must be between 1 and 50.
- `price` must be between 1 and 180 when creating a game, and between 1 and 100 when updating one.

The repo includes [`games.http`](games.http), which has sample requests for every endpoint. You can run them from Rider, Visual Studio, or VS Code (with the REST Client extension).

## Project structure

```
Data/        EF Core DbContext, migrations, and DB setup/seeding extensions
Dtos/        Request and response records
Endpoints/   Minimal API route groups for games and genres
Models/      EF Core entities (Game, Genre)
Program.cs   App startup
```

## Database migrations

To add a migration after changing the models:

```bash
dotnet tool install --global dotnet-ef   # once
dotnet ef migrations add <MigrationName> --output-dir Data/Migrations
```

You don't need to apply it by hand. The app applies migrations when it starts.
