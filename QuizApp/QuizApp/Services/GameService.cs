using Microsoft.AspNetCore.Components.Authorization;

namespace QuizApp.Services;

public class GameService
{
    private readonly Dictionary<int, Game> games = [];

    public Game? GetGame(int code)
    {
        return games.GetValueOrDefault(code);
    }

    public async Task<int> CreateGameAsync(AuthenticationStateProvider authStateProvider)
    {
        var authState = await authStateProvider.GetAuthenticationStateAsync();
        var user = authState.User;

        string? userId = user.FindFirst(u => u.Type.Contains("nameidentifier"))?.Value;

        if (user.Identity is null || !user.Identity.IsAuthenticated || userId is null)
        {
            throw new Exception("User is not auhtenticated. I think this cannot happen.");
        }


        if (games.Count >= 1000)
            throw new Exception("Too many games"); // temporary

        int code;
        do
        {
            code = Random.Shared.Next(1, 1_000_000);
        } while (games.ContainsKey(code));
        Game game = new(userId);
        games.Add(code, game);
        return code;
    }
}