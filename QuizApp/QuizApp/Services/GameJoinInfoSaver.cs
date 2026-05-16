using System.Security.Cryptography;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace QuizApp.Services;

public class GameJoinInfoSaver
{
    private const string key = "gameJoinInfo";
    public const char Separator = '.';

    public async Task<bool> SaveAsync(ProtectedLocalStorage storage, GameJoinInfo info)
    {
        string data = string.Join(Separator, info.Code, info.Name, info.Token);
        if (data.Count(c => c == Separator) != 2)
            return false;

        await storage.SetAsync(key, data);
        return true;
    }

    public async Task<GameJoinInfo?> GetAsync(ProtectedLocalStorage storage)
    {
        try
        {
            ProtectedBrowserStorageResult<string> result = await storage.GetAsync<string>(key);
            if (!result.Success || result.Value is null)
                return null;

            string[] data = result.Value.Split(Separator);
            if (data.Length != 3)
                return null;

            if (!int.TryParse(data[0], out int code))
                return null;

            return new GameJoinInfo(code, data[1], data[2]);
        }
        catch (CryptographicException)
        {
            return null;
        }
    }
}

public record GameJoinInfo(int Code, string Name, string Token);