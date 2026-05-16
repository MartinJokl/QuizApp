namespace QuizApp.Services;

public delegate void PlayerListChangedEventHandler(object source, PlayerListChangedEventArgs e);
public class PlayerListChangedEventArgs(string[] playerNames) : EventArgs
{
    public string[] PlayerNames { get; } = playerNames;
}

public class Game(string hostId)
{
    private readonly Dictionary<string, Player> players = [];
    private readonly string _hostId = hostId;

    public event PlayerListChangedEventHandler? PlayerListChanged;

    public string? Join(string username)
    {
        if (players.Values.FirstOrDefault(p => p.Name == username) != null)
            return null;

        string token = Guid.CreateVersion7().ToString();
        players.Add(token, new Player(username));

        if (PlayerListChanged is not null)
        {
            PlayerListChanged(this, new PlayerListChangedEventArgs([.. players.Values.Select(p => p.Name)]));
        }

        return token;
    }

    public bool VerifyToken(string token)
    {
        return players.ContainsKey(token);
    }
}

public class Player(string name)
{
    public int Points { get; set; }
    public string Name { get; set; } = name;

}