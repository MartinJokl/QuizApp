using System.Diagnostics;
using System.Security.Claims;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using QuizApp.Client.Dtos;
using QuizApp.Components.Pages.Game;
using QuizApp.Dtos;
using QuizApp.Models;

namespace QuizApp.Services.Game;

public delegate void PlayerListChangedEventHandler(object source, PlayerListChangedEventArgs e);
public class PlayerListChangedEventArgs(string[] playerNames) : EventArgs
{
    public string[] PlayerNames { get; } = playerNames;
}

public delegate void QuestionStartEventHandler(object source, QuestionStartEventArgs e);
public class QuestionStartEventArgs : EventArgs;

public delegate void QuestionEndEventHandler(object source, QuestionEndEventArgs e);
public class QuestionEndEventArgs : EventArgs;

public class Game : IDisposable
{
    private readonly Dictionary<string, Player> players = [];
    private readonly string _hostId;
    private readonly QuizWithEverythingDto _quiz;
    public int CurrentQuestionIndex { get; private set; } = -1;
    public QuestionDto? CurrentQuestion { get; private set; }
    public int QuestionCount { get; }
    public GameState CurrentGameState { get; private set; }
    public Player[]? PlayerRankings { get; private set; }
    public event PlayerListChangedEventHandler? PlayerListChanged;
    public event QuestionStartEventHandler? QuestionStart;
    public event QuestionEndEventHandler? QuestionEnd;
    private readonly System.Timers.Timer questionTimer = new() { AutoReset = false };

    // remove the game from the games dictionary if there is no action for a long time
    const int timeToDestroy = 10 * 60 * 1000;
    private readonly System.Timers.Timer destroyTimer = new(timeToDestroy) 
    { 
        AutoReset = false,
        Enabled = true
    };
    public readonly Stopwatch questionStopwatch = new();

    public Game(string hostId, QuizWithEverythingDto quiz, Action DestroyGame)
    {
        _hostId = hostId;
        _quiz = quiz;
        QuestionCount = quiz.QuestionCount;

        questionTimer.Elapsed += (_, _) => EndQuestion();
        destroyTimer.Elapsed +=(_, _) =>
        {
            Dispose();
            DestroyGame();
        };
    }

    private void ResetDestroyTimer()
    {
        destroyTimer.Stop();
        destroyTimer.Start();
    }

    public string? Join(string username)
    {
        if (players.Values.FirstOrDefault(p => p.Name == username) is not null)
            return null;

        ResetDestroyTimer();

        string token = Guid.CreateVersion7().ToString();
        players.Add(token, new Player(username));

        if (PlayerListChanged is not null)
            PlayerListChanged(this, new PlayerListChangedEventArgs(GetPlayerNames()));
        

        return token;
    }

    public string[] GetPlayerNames() => [.. players.Values.Select(p => p.Name)];

    public bool VerifyToken(string token)
    {
        return players.ContainsKey(token);
    }

    public void StartGame(ClaimsPrincipal user)
    {
        string? userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (user.Identity is null || !user.Identity.IsAuthenticated || userId is null)
            throw new Exception("User is not auhtenticated. I think this cannot happen.");
        if (userId != _hostId)
            return;

        NextQuestion();
    }

    public void EndQuestion(ClaimsPrincipal user)
    {
        string? userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (user.Identity is null || !user.Identity.IsAuthenticated || userId is null)
            throw new Exception("User is not auhtenticated. I think this cannot happen.");
        if (userId != _hostId)
            return;

        EndQuestion();
    }
    public void NextQuestion(ClaimsPrincipal user)
    {
        string? userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (user.Identity is null || !user.Identity.IsAuthenticated || userId is null)
            throw new Exception("User is not auhtenticated. I think this cannot happen.");
        if (userId != _hostId)
            return;

        NextQuestion();
    }

    public bool Answered(string token)
    {
        return players[token].lastQuestionAnswered == CurrentQuestionIndex;
    }

    public bool AnsweredCorrect(string token)
    {
        if (!Answered(token))
            return false;
        if (CurrentQuestion is null || !players[token].lastAnswer.HasValue)
            return false;
        return CurrentQuestion.Answers[players[token].lastAnswer!.Value].Correct;
    }

    private void NextQuestion()
    {
        ResetDestroyTimer();

        CurrentGameState = GameState.PlayingQuestion;
        CurrentQuestionIndex++;
        CurrentQuestion = _quiz.Questions[CurrentQuestionIndex];
        questionTimer.Interval = CurrentQuestion.TimeSeconds * 1000;
        questionTimer.Start();
        questionStopwatch.Restart();

        if (QuestionStart is not null)
            QuestionStart(this, new QuestionStartEventArgs());
    }

    private void EndQuestion()
    {
        if (CurrentGameState != GameState.PlayingQuestion)
            return;

        ResetDestroyTimer();

        CurrentGameState = GameState.PlayingPause;
        questionTimer.Stop();
        questionStopwatch.Stop();
        foreach (Player player in players.Values)
        {
            if (player.lastQuestionAnswered != CurrentQuestionIndex || player.lastAnswer is null)
                continue;
            if (!CurrentQuestion!.Answers[player.lastAnswer.Value].Correct)
                continue;
            
            const int maxPoints = 1000;
            const float minTimeFractionForPoints = 0.5f;
            player.Points += (int)((1 - player.answerTime * minTimeFractionForPoints / (_quiz.Questions[CurrentQuestionIndex].TimeSeconds * 1000)) * maxPoints);
        }
        PlayerRankings = [..players.Values.OrderByDescending(player => player.Points)];
        if (QuestionEnd is not null)
            QuestionEnd(this, new QuestionEndEventArgs());
    }

    public bool SubmitAnswer(string token, int questionIndex, int answerIndex)
    {
        if (!players.TryGetValue(token, out Player? player))
            return false;
        
        if (player.lastQuestionAnswered == questionIndex)
            return false;
        if (CurrentGameState != GameState.PlayingQuestion)
            return false;

        ResetDestroyTimer();

        player.lastQuestionAnswered = questionIndex;
        player.lastAnswer = answerIndex;
        player.answerTime = (int)questionStopwatch.ElapsedMilliseconds;

        CheckQuestionEnd();
        return true;
    }

    private void CheckQuestionEnd()
    {
        if (players.Values.All(player => player.lastQuestionAnswered == CurrentQuestionIndex))
            EndQuestion();
    }

    public void Dispose()
    {
        questionTimer.Dispose();
        destroyTimer.Dispose();
    }
}

public enum GameState
{
    WaitingForPlayers,
    PlayingQuestion,
    PlayingPause
}