using GameStore.Api.Data;
using GameStore.Api.Dtos;
using GameStore.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Api.Endpoints;

public static class GamesEndpoints
{
    private const string GetGameEndpointName = "GetGame";

    private static readonly List<GameSummaryDto> games =
    [
        new(1,
            "GTA 6",
            "Open Word",
            100.00M,
            new DateOnly(2027,
                11,
                19)),
        new(2,
            "Final Fantasy VII Rebirth",
            "RPG",
            69.99M,
            new DateOnly(2024,
                2,
                29)),
        new(3,
            "Red Dead Redemtion 2",
            "Open Word",
            69.99M,
            new DateOnly(2018,
                6,
                13))
    ];


    public static void MapGamesEndpoints(this WebApplication app)
    {
        
        var group = app.MapGroup("/games");
        // GET  /games
        group.MapGet("/",
                async (GameStoreContext dbContext) =>
                {
                 return   await dbContext.Games
                        .Include(game => game.Genre)
                        .Select(game => new GameSummaryDto(
                            game.Id,
                            game.Name,
                            game.Genre!.Name,
                            game.Price,
                            game.ReleaseDate))
                        .AsNoTracking()
                        .ToListAsync();
                })
            .WithName("GetGames");

        // GET /games/id
        group.MapGet("/{id}",
               async (int id, GameStoreContext dbContext) =>
                {
                    var game = await dbContext.Games.FindAsync(id);
                    if (game == null) return Results.NotFound();
                    return Results.Ok( new GameDetailsDto(
                        game.Id,
                        game.Name,
                        game.GenreId,
                        game.Price,
                        game.ReleaseDate
                        ));
                })
            .WithName(GetGameEndpointName);

// POST /games
        group.MapPost("/",
            async (CreateGameDto newGame, GameStoreContext dbContext) =>
            {
                Game game = new()
                {
                    Name = newGame.Name,
                    GenreId = newGame.GenreId,
                    Price = newGame.Price,
                    ReleaseDate = newGame.ReleaseDate
                };
            
                    dbContext.Games.Add(game);
                    await dbContext.SaveChangesAsync();

                    GameDetailsDto gameDto = new GameDetailsDto(
                        game.Id,
                        game.Name,
                        game.GenreId,
                        game.Price,
                        game.ReleaseDate
                    );

                return Results.CreatedAtRoute(GetGameEndpointName,
                    new
                    {
                        id = gameDto.Id
                    },
                    gameDto);
            });

// PUT /games/1
        group.MapPut("/{id}",
            async (int id, UpdateGameDto updatedGame, GameStoreContext dbContext) =>
            {
                var game = await dbContext.Games.FindAsync(id);
                if (game == null) return Results.NotFound();

                game.Name = updatedGame.Name;
                game.GenreId = updatedGame.GenreId;
                game.Price = updatedGame.Price;
                game.ReleaseDate = updatedGame.ReleaseDate;

                await dbContext.SaveChangesAsync();

                return Results.NoContent();

            });
            // {
            //     var index = games.FindIndex(game => game.Id == id);
            //     if (index == -1) return Results.NotFound();
            //     games[index] = new GameDto(
            //         id,
            //         updatedGame.Name,
            //         updatedGame.Genre,
            //         updatedGame.Price,
            //         updatedGame.ReleaseDate
            //     );
            //     return Results.NoContent();
            // });

//DELETE /games/1
        group.MapDelete("/{id}",
            async (int id, GameStoreContext dbContext) =>
            {
                var game =await dbContext.Games.FindAsync(id);
                if (game == null) return Results.NotFound();
                
                dbContext.Games.Remove(game);
                await dbContext.SaveChangesAsync();
                
                // altenative soln
                // await dbContext.Games.Where(game => game.Id == id).ExecuteDeleteAsync();
                return Results.NoContent();
                
            });
    }
}