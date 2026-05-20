using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using QuizApp.Dtos;

namespace QuizApp.Services.Game;

public class GameService
{
    private readonly Dictionary<int, Game> games = [];

    public Game? GetGame(int code)
    {
        return games.GetValueOrDefault(code);
    }

    public async Task<int> CreateGameAsync(ClaimsPrincipal user, QuizWithEverythingDto quiz)
    {
        string? userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (user.Identity is null || !user.Identity.IsAuthenticated || userId is null)
        {
            throw new Exception("User is not auhtenticated. I think this cannot happen.");
        }


        if (games.Count >= 500_000)
            throw new Exception("Too many games"); // temporary

        int code;
        do
        {
            code = Random.Shared.Next(1, 1_000_000);
        } while (games.ContainsKey(code));
        Game game = new(userId, quiz, () => DestroyGame(code));
        games.Add(code, game);
        return code;
    }

    private void DestroyGame(int code)
    {
        games.Remove(code);
    }
}